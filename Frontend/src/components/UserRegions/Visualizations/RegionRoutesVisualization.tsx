import { MapDataProvider } from "@/components/MapVisualisations/MapData/MapDataProvider";
import { MapSettingsDrawer } from "@/components/MapVisualisations/MapSettingsDrawer";
import MapVisualisation from "@/components/MapVisualisations/MapVisualisation";
import FetchWrapper from "@/components/Utils/Fetching/FetchWrapper";
import useResourceLink from "@/hooks/Api/useResourceLink";
import type { RoutePath } from "@/types/Api/gpx.types";
import type { ResourceUrl } from "@/types/Api/types";
import MapRouteFilters from "./RouteFilters/MapRouteFilters";

export default function RegionRoutesVisualization({ data }: { data: ResourceUrl }) {
  const request = useResourceLink<RoutePath[]>(data);
  return (
    <FetchWrapper request={request}>
      {(routes) => (
        <MapDataProvider routes={routes}>
          <MapSettingsDrawer extraControls={<MapRouteFilters />}>
            <MapVisualisation />
          </MapSettingsDrawer>
        </MapDataProvider>
      )}
    </FetchWrapper>
  );
}
