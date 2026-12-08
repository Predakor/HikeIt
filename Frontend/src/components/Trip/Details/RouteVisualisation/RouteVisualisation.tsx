import { IconSettings } from "@/Icons/Icons";
import toLineStringFeature from "@/Utils/Maps/toLineString";
import { arrayUtils } from "@/Utils/arrayUtils";
import { useLayerOptions, useMapId } from "@/components/MapVisualisations/MapSettings/hooks";
import { MapSettingsDrawer } from "@/components/MapVisualisations/MapSettingsDrawer";
import { TerrainMap } from "@/components/MapVisualisations/TerrainMap";
import FetchWrapper from "@/components/Utils/Fetching/FetchWrapper";
import { SecondaryButton } from "@/components/ui/Buttons";
import useResourceLink from "@/hooks/Api/useResourceLink";
import useUser from "@/hooks/Auth/useUser";
import type { GpxEntry, RoutePath } from "@/types/Api/gpx.types";
import type { ResourceUrl } from "@/types/Api/types";
import { Drawer, Show, Stack } from "@chakra-ui/react";
import { RLayer, RSource } from "maplibre-react-components";

export default function RouteVisualisation({ data }: { data: ResourceUrl }) {
  const getElevationData = useResourceLink<RoutePath>(data);

  return (
    <Stack>
      <FetchWrapper request={getElevationData}>
        {({ points }) => (
          <MapSettingsDrawer>
            <RouteMap points={points} />
          </MapSettingsDrawer>
        )}
      </FetchWrapper>
    </Stack>
  );
}

// One map for everyone; admin only gets the trigger to open the settings drawer.
function RouteMap({ points }: { points: GpxEntry[] }) {
  const { isAdmin } = useUser();
  const layerOptions = useLayerOptions();
  const mapId = useMapId();

  const center: [lon: number, lat: number] = [
    arrayUtils.average(points, (p) => p.lon),
    arrayUtils.average(points, (p) => p.lat),
  ];

  return (
    <TerrainMap id={mapId} center={center} height={"700px"} layerOptions={layerOptions}>
      <Show when={isAdmin}>
        <Drawer.Trigger position={"absolute"} margin={"2"} right={0} asChild>
          <SecondaryButton variant={"subtle"}>
            <IconSettings />
          </SecondaryButton>
        </Drawer.Trigger>
      </Show>
      <RSource key="hike-path" id="hike-path" type="geojson" data={toLineStringFeature(points)} />
      <RLayer
        type="line"
        source="hike-path"
        id="hike-line"
        paint={{
          "line-color": "#FF0000",
          "line-width": 1,
          "line-opacity": 0.2,
        }}
      />
    </TerrainMap>
  );
}
