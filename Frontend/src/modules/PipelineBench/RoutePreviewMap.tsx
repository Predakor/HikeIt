import { MapDataProvider } from "@/components/MapVisualisations/MapData/MapDataProvider";
import MapVisualisation from "@/components/MapVisualisations/MapVisualisation";
import { MapSettingsProvider } from "@/components/MapVisualisations/MapSettings/MapSettingsProvider";
import { Box, Text } from "@chakra-ui/react";
import { RMapContextProvider } from "maplibre-react-components";
import { memo } from "react";
import type { RoutePreviewMapProps } from "./shared/model/bench.types";
import { SeriesLegend } from "./shared/components/SeriesLegend/SeriesLegend";

const baselineColor = "dimgray";
const previewColor = "blue";

function RoutePreviewMap({ baseline, preview, isExpanded = false }: RoutePreviewMapProps) {
  const baselinePoints = baseline?.points ?? [];
  const previewPoints = preview?.points ?? [];
  const hasBaseline = baselinePoints.length > 0;
  const hasPreview = previewPoints.length > 0;

  if (!hasBaseline && !hasPreview) {
    return <Text color={"fg.muted"}>No data</Text>;
  }

  const legendItems = [
    ...(hasBaseline ? [{ label: "Baseline", color: baselineColor }] : []),
    ...(hasPreview ? [{ label: "Preview", color: previewColor }] : []),
  ];

  // stable 2-slot array (empty points when missing) so the baseline/preview sources never shift index while editing
  const routes = [
    { points: baselinePoints, color: baselineColor, width: 7, opacity: 0.55 },
    { points: previewPoints, color: previewColor, width: 2, opacity: 0.9 },
  ];

  return (
    <Box position={"relative"}>
      <MapDataProvider routes={routes}>
        <MapSettingsProvider>
          <RMapContextProvider>
            <MapVisualisation height={isExpanded ? "75vh" : "28rem"} showSettingsTrigger={false} />
          </RMapContextProvider>
        </MapSettingsProvider>
      </MapDataProvider>

      <Box
        position={"absolute"}
        top={3}
        left={3}
        bg={"bg.panel"}
        borderRadius={"md"}
        px={3}
        py={2}
        boxShadow={"sm"}
      >
        <SeriesLegend items={legendItems} />
      </Box>
    </Box>
  );
}

// Memoised so editing a config (which re-renders the bench) does not re-render the map until its data changes.
export default memo(RoutePreviewMap);
