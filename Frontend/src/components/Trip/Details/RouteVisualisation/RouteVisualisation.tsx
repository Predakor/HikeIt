import { useTripName } from "@/components/Trip/Data/TripNameContext";
import CameraControls from "@/components/MapVisualisations/CameraControls/CameraControls";
import LayerControls from "@/components/MapVisualisations/LayerControls/LayerControls";
import { MapDataProvider } from "@/components/MapVisualisations/MapData/MapDataProvider";
import { MapSettingsDrawer } from "@/components/MapVisualisations/MapSettingsDrawer";
import MapVisualisation from "@/components/MapVisualisations/MapVisualisation";
import MapRouteFilters from "@/components/UserRegions/Visualizations/RouteFilters/MapRouteFilters";
import FetchWrapper from "@/components/Utils/Fetching/FetchWrapper";
import useResourceLink from "@/hooks/Api/useResourceLink";
import useUser from "@/hooks/Auth/useUser";
import type { RoutePath } from "@/types/Api/gpx.types";
import type { ResourceUrl } from "@/types/Api/types";
import { Show, Stack } from "@chakra-ui/react";

export default function RouteVisualisation({ data }: { data: ResourceUrl }) {
  const getElevationData = useResourceLink<RoutePath>(data);
  const { isAdmin } = useUser();
  const tripName = useTripName();

  return (
    <Stack>
      <FetchWrapper request={getElevationData}>
        {({ points }) => (
          <MapDataProvider routes={[{ points, name: tripName }]}>
            <MapSettingsDrawer
              controls={
                <>
                  <MapRouteFilters />
                  <Show when={isAdmin}>
                    <CameraControls />
                    <LayerControls />
                  </Show>
                </>
              }
            >
              <MapVisualisation />
            </MapSettingsDrawer>
          </MapDataProvider>
        )}
      </FetchWrapper>
    </Stack>
  );
}
