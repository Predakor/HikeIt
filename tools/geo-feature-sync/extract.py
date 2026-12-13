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
def normalize(raw: dict, active_kinds: dict) -> list[dict]:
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


def main() -> None:
    country = require_env("COUNTRY", ", e.g. poland")
    local_only = os.environ.get("LOCAL_ONLY", "false") == "true"
    connection_string = os.environ.get("AZURE_STORAGE_CONNECTION_STRING")
    if not local_only and not connection_string:
        sys.exit("AZURE_STORAGE_CONNECTION_STRING is required unless LOCAL_ONLY=true")

    container = os.environ.get("AZURE_STORAGE_CONTAINER", "geo-features")
    output_dir = os.environ.get("OUTPUT_DIR", "/work/output")

    active_kinds = {
        (key, value): label
        for env_var, label, kind_tags in KINDS
        if os.environ.get(env_var, "true") == "true"
        for key, value in kind_tags
    }
    if not active_kinds:
        sys.exit("At least one of INCLUDE_PEAK/INCLUDE_HUT must be true")
    tags = [f"{key}={value}" for key, value in active_kinds]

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

    print(f"Filtering tags: {' '.join(tags)}")
    run("osmium", "tags-filter", pbf_path, *tags, "-o", "features.osm.pbf", "--overwrite")

    print("Exporting to GeoJSON")
    run(
        "osmium", "export", "features.osm.pbf",
        "-u", "type_id",
        "--geometry-types", "point",
        "-o", "features.geojson", "--overwrite",
    )

    with open("features.geojson", encoding="utf-8") as file:
        normalized = normalize(json.load(file), active_kinds)

    os.makedirs(output_dir, exist_ok=True)
    output_path = os.path.join(output_dir, f"{country}.json")
    with open(output_path, "w", encoding="utf-8") as file:
        json.dump(normalized, file, ensure_ascii=False)
    print(f"Wrote {output_path}")

    blob_url = ""
    if connection_string:
        blob_name = f"{country}/latest.json"
        print(f"Uploading to {container}/{blob_name}")
        container_client = BlobServiceClient.from_connection_string(connection_string).get_container_client(
            container
        )
        with open(output_path, "rb") as file:
            container_client.upload_blob(name=blob_name, data=file, overwrite=True)
        blob_url = container_client.get_blob_client(blob_name).url
    else:
        print("LOCAL_ONLY set, skipping upload")

    webhook_url = os.environ.get("WEBHOOK_URL")
    # Notification channel is undecided; only fires once there's a real blob to point at.
    if blob_url and webhook_url:
        print(f"Notifying {webhook_url}")
        payload = json.dumps({"country": country, "blobUrl": blob_url}).encode()
        headers = {"Content-Type": "application/json"}
        secret = os.environ.get("WEBHOOK_SECRET")
        if secret:
            headers["X-Webhook-Secret"] = secret
        request = urllib.request.Request(webhook_url, data=payload, headers=headers, method="POST")
        urllib.request.urlopen(request)

    print(f"Done: {blob_url or output_path}")


if __name__ == "__main__":
    main()
