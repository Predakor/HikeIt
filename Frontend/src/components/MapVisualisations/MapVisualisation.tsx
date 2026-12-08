import { IconSettings } from "@/Icons/Icons";
import { Drawer, For, IconButton, Show } from "@chakra-ui/react";
import type { ExpressionSpecification } from "maplibre-gl";
import { RLayer, RMap, RSource, RTerrain } from "maplibre-react-components";
import { memo, useEffect, useRef, useState } from "react";
import { DEFAULT_CAMERA_OPTIONS } from "./CameraControls/useCameraControls";
import { useHasHover, useIsHovered, useMapGlobals, useMapRoutes } from "./MapData/hooks";
import { MaxRouteWidth, type RouteData } from "./MapData/mapData.types";
import "./mapLibreWorker";
import { useLayerOptions, useMapId } from "./MapSettings/hooks";
import PeakMarkers from "./Peaks/PeakMarkers";
import { rasterDemTiles } from "./rasterDemTiles";

interface Props {
  height?: string;
  showSettingsTrigger?: boolean;
}

export default function MapVisualisation({ height = "700px", showSettingsTrigger = true }: Props) {
  const routes = useMapRoutes();
  const globals = useMapGlobals();
  const layerOptions = useLayerOptions();
  const mapId = useMapId();

  return (
    <RMap
      id={mapId}
      initialPitch={DEFAULT_CAMERA_OPTIONS.maxPitch - DEFAULT_CAMERA_OPTIONS.minZoom}
      initialZoom={DEFAULT_CAMERA_OPTIONS.minZoom}
      initialBearing={-15}
      initialCenter={globals.center}
      style={{ width: "100%", height }}
      mapStyle="https://tiles.openfreemap.org/styles/bright"
    >
      <Show when={showSettingsTrigger}>
        <Drawer.Trigger position={"absolute"} margin={"2"} right={0} asChild>
          <IconButton size={"lg"} variant={"subtle"} aria-label="Map settings">
            <IconSettings />
          </IconButton>
        </Drawer.Trigger>
      </Show>

      <For each={routes}>{(route) => <RouteLayers key={route.index} route={route} />}</For>

      <PeakMarkers />

      <RSource
        type="raster-dem"
        id="hillshade-data"
        tiles={rasterDemTiles}
        tileSize={512}
        maxzoom={14}
      />
      <RLayer
        id="hillshade"
        type="hillshade"
        source="hillshade-data"
        layout={{ visibility: layerOptions.hillshade ? "visible" : "none" }}
      />
      <RSource
        type="raster-dem"
        id="terrain-mesh-data"
        tiles={rasterDemTiles}
        tileSize={512}
        maxzoom={14}
      />
      {layerOptions.terrain && (
        <RTerrain source="terrain-mesh-data" exaggeration={layerOptions.exaggeration} />
      )}
    </RMap>
  );
}

const NoTransition = { duration: 0, delay: 0 };
const EaseDurationMs = 250;

// same curve maplibre uses for its paint transitions
function easeCubicInOut(t: number): number {
  return t < 0.5 ? 4 * t * t * t : 1 - (-2 * t + 2) ** 3 / 2;
}

/** Eases towards the target over a few frames, restarting from the current value when the target changes. */
function useEasedValue(target: number): number {
  const [value, setValue] = useState(target);
  const currentRef = useRef(target);

  useEffect(() => {
    const from = currentRef.current;
    if (from === target) {
      return;
    }

    let frame = 0;
    const start = performance.now();
    const step = (time: number): void => {
      // rAF timestamps are the frame start, which can precede the performance.now() taken above
      const progress = Math.min(Math.max((time - start) / EaseDurationMs, 0), 1);
      const isDone = progress === 1;
      const next = isDone ? target : from + (target - from) * easeCubicInOut(progress);

      currentRef.current = next;
      setValue(next);
      if (!isDone) {
        frame = requestAnimationFrame(step);
      }
    };
    frame = requestAnimationFrame(step);

    return () => cancelAnimationFrame(frame);
  }, [target]);

  return value;
}

// subscribes to hover itself, so hover changes re-render only the layers involved
const RouteLayers = memo(function RouteLayers({ route }: { route: RouteData }) {
  const { index } = route;
  const isHovered = useIsHovered("route", index);
  const hasHover = useHasHover("route");
  const routes = useMapRoutes();

  // selecting a route (clicking its row) pins the hover look until clicked again
  const anySelected = routes.some((r) => r.selected);
  const isActive = isHovered || route.selected;
  const hasActive = hasHover || anySelected;

  let opacity = route.opacity ?? 1;
  let width = route.width;
  if (hasActive) {
    // capped at MaxRouteWidth rather than multiplied, so a click-widened route doesn't stack with the hover widen
    width = isActive ? Math.max(width, MaxRouteWidth) : width * 0.5;
  }

  if (!route.visible) {
    opacity = 0;
  }

  const animatedWidth = useEasedValue(width);
  const animatedOpacity = useEasedValue(opacity);

  const paint = {
    // a constant color works at runtime, but the maplibre types only allow expressions here
    "line-gradient":
      route.gradientEnabled ? route.gradient : (route.color as unknown as ExpressionSpecification),
    "line-width": animatedWidth,
    "line-opacity": animatedOpacity,
    // with terrain on, lines are drawn into cached tile textures that only refresh when the style changes,
    // so maplibre's own transition freezes on its first frame; we ease ourselves and set every frame instead
    "line-width-transition": NoTransition,
    "line-opacity-transition": NoTransition,
  };

  return (
    <>
      <RSource id={`hike-path-${index}`} type="geojson" data={route.data} lineMetrics />
      <RLayer type="line" source={`hike-path-${index}`} id={`hike-line-${index}`} paint={paint} />
      <Show when={isActive && route.visible}>
        <RLayer
          type="line"
          source={`hike-path-${index}`}
          id={`hike-line-top-${index}`}
          paint={paint}
        />
      </Show>
    </>
  );
});
