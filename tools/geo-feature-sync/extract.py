#!/usr/bin/env python3
import json
import os
import subprocess
import sys
import urllib.request

from azure.storage.blob import BlobServiceClient

# (env flag, GeoFeatureKind JSON value, [(OSM tag key, value), ...])
# Kind values are lowercase to match GeoFeatureKind's camelCase JSON converter on the API side.
# Hut covers both the Alps convention (alpine_hut) and the unstaffed/basic
# convention (wilderness_hut) that most Polish schroniska actually use.
KINDS = [
    ("INCLUDE_PEAK", "peak", [("natural", "peak")]),
    ("INCLUDE_HUT", "hut", [("tourism", "alpine_hut"), ("tourism", "wilderness_hut")]),
]

# Protected-area/national-park relations have real polygons, but their names don't map 1:1 to
# HikeIt's informal mountain-range Regions - that reconciliation happens downstream, not here.
# boundary=protected_area alone pulls in hundreds of ponds/meadows/bird reserves (protect_class
# covers IUCN categories 1-6); national parks and class 5 "protected landscape" are the only
# ones that correspond to hiking-relevant mountain regions.
BOUNDARY_TAGS = ["boundary=national_park", "protect_class=5"]

# Defaults for the PEAK_ELEVATION_MIN_M/ANTHROPIC_MODEL env vars (overridable per workflow run).
# 600m separates real Sudetes sub-ranges (717m+ peaks) from valley/lowland landscape parks that
# otherwise pass BOUNDARY_TAGS (495m max in test data) - empirically wide margin, not tight.
DEFAULT_PEAK_ELEVATION_MIN_M = 600.0
DEFAULT_ANTHROPIC_MODEL = "claude-haiku-4-5-20251001"


def require_env(name: str, hint: str = "") -> str:
    value = os.environ.get(name)
    if not value:
        sys.exit(f"{name} is required{hint}")
    return value


def run(*args: str) -> None:
    subprocess.run(args, check=True)


def kind_of(properties: dict, active_kinds: dict) -> str | None:
    for (key, value), label in active_kinds.items():
        if properties.get(key) == value:
            return label
    return None


def elevation_of(properties: dict) -> float | None:
    ele = properties.get("ele")
    try:
        return float(ele) if ele is not None else None
    except ValueError:
        return None


# One flat object per feature, matching Domain.GeoFeatures.Sync.ImportedGeoFeature exactly.
def normalize_features(raw: dict, active_kinds: dict) -> list[dict]:
    result = []
    for feature in raw["features"]:
        properties = feature.get("properties", {})
        kind = kind_of(properties, active_kinds)
        if kind is None:
            continue
        lon, lat = feature["geometry"]["coordinates"]
        result.append(
            {
                "kind": kind,
                "externalId": feature.get("id"),
                "lat": lat,
                "lon": lon,
                "name": properties.get("name"),
                "elevationM": elevation_of(properties),
            }
        )
    return result


# Walks a GeoJSON Polygon/MultiPolygon coordinate tree and yields each (lon, lat) leaf.
def iter_coordinates(geometry: dict):
    def walk(node):
        if isinstance(node[0], (int, float)):
            yield node
        else:
            for child in node:
                yield from walk(child)

    yield from walk(geometry["coordinates"])


def bbox_of(geometry: dict) -> tuple[float, float, float, float]:
    lons, lats = [], []
    for lon, lat in iter_coordinates(geometry):
        lons.append(lon)
        lats.append(lat)
    return min(lons), min(lats), max(lons), max(lats)


def bbox_contains(bbox: tuple[float, float, float, float], lon: float, lat: float) -> bool:
    min_lon, min_lat, max_lon, max_lat = bbox
    return min_lon <= lon <= max_lon and min_lat <= lat <= max_lat


# Standard ray-casting point-in-ring test; ring is a closed [lon, lat] list.
def point_in_ring(lon: float, lat: float, ring: list[list[float]]) -> bool:
    inside = False
    previous_lon, previous_lat = ring[-1]
    for current_lon, current_lat in ring:
        crosses = (current_lat > lat) != (previous_lat > lat)
        if crosses:
            intersect_lon = current_lon + (lat - current_lat) * (previous_lon - current_lon) / (
                previous_lat - current_lat
            )
            if lon < intersect_lon:
                inside = not inside
        previous_lon, previous_lat = current_lon, current_lat
    return inside


# A ring list is [exterior, hole, hole, ...]; Polygon has one ring list, MultiPolygon has several.
def point_in_polygon(lon: float, lat: float, geometry: dict) -> bool:
    ring_lists = geometry["coordinates"] if geometry["type"] == "MultiPolygon" else [geometry["coordinates"]]
    for exterior, *holes in ring_lists:
        if point_in_ring(lon, lat, exterior) and not any(point_in_ring(lon, lat, hole) for hole in holes):
            return True
    return False


def any_peak_inside(geometry: dict, peaks: list[tuple[float, float]]) -> bool:
    bbox = bbox_of(geometry)
    return any(bbox_contains(bbox, lon, lat) and point_in_polygon(lon, lat, geometry) for lon, lat in peaks)


# Raw GeoJSON geometry passed through as-is for future reuse (e.g. map overlays); reconciling
# names to Regions happens downstream. Boundaries with no sufficiently tall peak actually inside
# them are dropped as noise (ponds, meadows, bird sanctuaries tagged protect_class=5 but
# irrelevant to hiking - see PEAK_ELEVATION_MIN_M). `peaks` is expected to already be filtered.
def normalize_boundaries(raw: dict, peaks: list[tuple[float, float]]) -> list[dict]:
    result = []
    for feature in raw["features"]:
        name = feature.get("properties", {}).get("name")
        if not name:
            continue
        if not any_peak_inside(feature["geometry"], peaks):
            continue
        result.append(
            {
                "externalId": feature.get("id"),
                "name": name,
                "geometry": feature["geometry"],
            }
        )
    return result


# Asks Claude whether each surviving boundary name is a real mountain range/massif, since
# neither tags nor elevation can tell a range apart from e.g. a dark-sky zone that happens to
# overlap one (see Izerski Park Ciemnego Nieba). Best-effort: any failure just skips suggestions.
def classify_regions(boundaries: list[dict], api_key: str | None, model: str) -> list[dict]:
    if not api_key or not boundaries:
        return boundaries

    names = [boundary["name"] for boundary in boundaries]
    prompt = (
        "Here is a JSON array of protected-area/national-park names. For each one, decide "
        "whether the name itself refers to a real mountain range or massif, as opposed to a "
        "river valley, forest, wetland, dark-sky zone or other non-mountainous designation that "
        "merely overlaps one. Respond with ONLY a JSON array of booleans, same order, no other "
        f"text.\n\n{json.dumps(names, ensure_ascii=False)}"
    )
    request = urllib.request.Request(
        "https://api.anthropic.com/v1/messages",
        data=json.dumps(
            {
                "model": model,
                "max_tokens": 1024,
                "messages": [{"role": "user", "content": prompt}],
            }
        ).encode(),
        headers={
            "Content-Type": "application/json",
            "x-api-key": api_key,
            "anthropic-version": "2023-06-01",
        },
        method="POST",
    )
    try:
        with urllib.request.urlopen(request) as response:
            reply = json.load(response)
        suggestions = json.loads(reply["content"][0]["text"])
        if len(suggestions) != len(boundaries):
            raise ValueError("Claude returned a different number of suggestions than boundaries sent")
    except Exception as error:
        print(f"Region classification failed, leaving suggestions unset: {error}")
        return boundaries

    return [
        {**boundary, "isLikelyMountainRegion": suggestion}
        for boundary, suggestion in zip(boundaries, suggestions)
    ]


def download_extract(country: str) -> str:
    extract_url = f"https://download.geofabrik.de/europe/{country}-latest.osm.pbf"
    cache_dir = os.environ.get("PBF_CACHE_DIR")
    pbf_path = os.path.join(cache_dir, f"{country}.osm.pbf") if cache_dir else "extract.osm.pbf"
    if cache_dir:
        os.makedirs(cache_dir, exist_ok=True)

    if os.path.exists(pbf_path):
        print(f"Using cached extract at {pbf_path}")
    else:
        print(f"Downloading {extract_url}")
        run("curl", "-fsSL", extract_url, "-o", pbf_path)

    return pbf_path


def upload_and_notify(
    output_path: str,
    blob_name: str,
    country: str,
    connection_string: str | None,
    container: str,
    webhook_url: str | None,
    webhook_secret: str | None,
) -> str:
    if not connection_string:
        print("LOCAL_ONLY set, skipping upload")
        return ""

    print(f"Uploading to {container}/{blob_name}")
    container_client = BlobServiceClient.from_connection_string(connection_string).get_container_client(
        container
    )
    with open(output_path, "rb") as file:
        container_client.upload_blob(name=blob_name, data=file, overwrite=True)
    blob_url = container_client.get_blob_client(blob_name).url

    # Notification channel is undecided; only fires once there's a real blob to point at.
    if webhook_url:
        print(f"Notifying {webhook_url}")
        payload = json.dumps({"country": country, "blobUrl": blob_url}).encode()
        headers = {"Content-Type": "application/json"}
        if webhook_secret:
            headers["X-Webhook-Secret"] = webhook_secret
        request = urllib.request.Request(webhook_url, data=payload, headers=headers, method="POST")
        urllib.request.urlopen(request)

    return blob_url


def extract_features(pbf_path: str, active_kinds: dict, output_dir: str, country: str) -> str:
    tags = [f"{key}={value}" for key, value in active_kinds]
    print(f"Filtering tags: {' '.join(tags)}")
    run("osmium", "tags-filter", pbf_path, *tags, "-o", "features.osm.pbf", "--overwrite")

    print("Exporting features to GeoJSON")
    run(
        "osmium", "export", "features.osm.pbf",
        "-u", "type_id",
        "--geometry-types", "point",
        "-o", "features.geojson", "--overwrite",
    )

    with open("features.geojson", encoding="utf-8") as file:
        normalized = normalize_features(json.load(file), active_kinds)

    output_path = os.path.join(output_dir, f"{country}.features.json")
    with open(output_path, "w", encoding="utf-8") as file:
        json.dump(normalized, file, ensure_ascii=False)
    print(f"Wrote {output_path}")
    return output_path


# Peak coordinates used only to correlate against boundaries, independent of INCLUDE_PEAK -
# boundary filtering needs real peaks regardless of whether peaks are also being output. Only
# peaks at or above elevation_min count, so a stray low hill can't qualify a lowland
# park as a "region" (ele-less peaks are excluded too, since they can't clear the floor).
def extract_tall_peak_points(pbf_path: str, elevation_min: float) -> list[tuple[float, float]]:
    run("osmium", "tags-filter", pbf_path, "natural=peak", "-o", "peaks_for_filter.osm.pbf", "--overwrite")
    run(
        "osmium", "export", "peaks_for_filter.osm.pbf",
        "--geometry-types", "point",
        "-o", "peaks_for_filter.geojson", "--overwrite",
    )
    with open("peaks_for_filter.geojson", encoding="utf-8") as file:
        raw = json.load(file)

    result = []
    for feature in raw["features"]:
        elevation = elevation_of(feature["properties"])
        if elevation is not None and elevation >= elevation_min:
            result.append(tuple(feature["geometry"]["coordinates"]))
    return result


def extract_boundaries(
    pbf_path: str,
    output_dir: str,
    country: str,
    anthropic_api_key: str | None,
    elevation_min: float,
    anthropic_model: str,
) -> str:
    print(f"Filtering tags: {' '.join(BOUNDARY_TAGS)}")
    run("osmium", "tags-filter", pbf_path, *BOUNDARY_TAGS, "-o", "boundaries.osm.pbf", "--overwrite")

    print("Exporting boundaries to GeoJSON")
    run(
        "osmium", "export", "boundaries.osm.pbf",
        "-u", "type_id",
        "--geometry-types", "polygon",
        "-o", "boundaries.geojson", "--overwrite",
    )

    peaks = extract_tall_peak_points(pbf_path, elevation_min)
    with open("boundaries.geojson", encoding="utf-8") as file:
        normalized = normalize_boundaries(json.load(file), peaks)
    normalized = classify_regions(normalized, anthropic_api_key, anthropic_model)

    output_path = os.path.join(output_dir, f"{country}.boundaries.json")
    with open(output_path, "w", encoding="utf-8") as file:
        json.dump(normalized, file, ensure_ascii=False)
    print(f"Wrote {output_path}")
    return output_path


def main() -> None:
    country = require_env("COUNTRY", ", e.g. poland")
    local_only = os.environ.get("LOCAL_ONLY", "false") == "true"
    connection_string = os.environ.get("AZURE_STORAGE_CONNECTION_STRING")
    if not local_only and not connection_string:
        sys.exit("AZURE_STORAGE_CONNECTION_STRING is required unless LOCAL_ONLY=true")

    container = os.environ.get("AZURE_STORAGE_CONTAINER", "geo-features")
    output_dir = os.environ.get("OUTPUT_DIR", "/work/output")
    webhook_url = os.environ.get("WEBHOOK_URL")
    webhook_secret = os.environ.get("WEBHOOK_SECRET")
    anthropic_api_key = os.environ.get("ANTHROPIC_API_KEY")
    anthropic_model = os.environ.get("ANTHROPIC_MODEL", DEFAULT_ANTHROPIC_MODEL)
    peak_elevation_min = float(os.environ.get("PEAK_ELEVATION_MIN_M", DEFAULT_PEAK_ELEVATION_MIN_M))

    active_kinds = {
        (key, value): label
        for env_var, label, kind_tags in KINDS
        if os.environ.get(env_var, "true") == "true"
        for key, value in kind_tags
    }
    include_boundaries = os.environ.get("INCLUDE_BOUNDARIES", "false") == "true"
    if not active_kinds and not include_boundaries:
        sys.exit("At least one of INCLUDE_PEAK/INCLUDE_HUT/INCLUDE_BOUNDARIES must be true")

    os.makedirs(output_dir, exist_ok=True)
    pbf_path = download_extract(country)

    if active_kinds:
        output_path = extract_features(pbf_path, active_kinds, output_dir, country)
        blob_url = upload_and_notify(
            output_path,
            f"{country}/latest.json",
            country,
            connection_string,
            container,
            webhook_url,
            webhook_secret,
        )
        print(f"Done: {blob_url or output_path}")

    if include_boundaries:
        output_path = extract_boundaries(
            pbf_path, output_dir, country, anthropic_api_key, peak_elevation_min, anthropic_model
        )
        blob_url = upload_and_notify(
            output_path,
            f"{country}/boundaries.json",
            country,
            connection_string,
            container,
            webhook_url,
            webhook_secret,
        )
        print(f"Done: {blob_url or output_path}")


if __name__ == "__main__":
    main()
