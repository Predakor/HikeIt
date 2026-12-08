import CameraControls from "@/components/MapVisualisations/CameraControls/CameraControls";
import LayerControls from "@/components/MapVisualisations/LayerControls/LayerControls";
import { MapDataProvider } from "@/components/MapVisualisations/MapData/MapDataProvider";
import { MapSettingsDrawer } from "@/components/MapVisualisations/MapSettingsDrawer";
import MapVisualisation from "@/components/MapVisualisations/MapVisualisation";
import FetchWrapper from "@/components/Utils/Fetching/FetchWrapper";
import useResourceLink from "@/hooks/Api/useResourceLink";
import type { RegionRoutePath } from "@/types/Api/gpx.types";
import type { ResourceUrl } from "@/types/Api/types";
import MapRouteFilters from "./RouteFilters/MapRouteFilters";

export default function RegionRoutesVisualization({ data }: { data: ResourceUrl }) {
  const request = useResourceLink<RegionRoutePath[]>(data);
  return (
    <FetchWrapper request={request}>
      {(routes) => (
        <MapDataProvider routes={routes.map(({ name, route }) => ({ name, points: route.points }))}>
          <MapSettingsDrawer
            controls={
              <>
                <MapRouteFilters />
                <CameraControls />
                <LayerControls />
              </>
            }
          >
            <MapVisualisation />
          </MapSettingsDrawer>
        </MapDataProvider>
      )}
    </FetchWrapper>
  );
}
