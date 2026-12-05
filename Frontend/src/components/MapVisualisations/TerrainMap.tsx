import { Show } from "@chakra-ui/react";
import "maplibre-gl/dist/maplibre-gl.css";
import { RLayer, RMap, RSource, RTerrain } from "maplibre-react-components";
import type { ReactNode } from "react";
import type { LayerOptions } from "./LayerControls/useLayerControls";
import "./mapLibreWorker";
import { rasterDemTiles } from "./rasterDemTiles";

export type TerrainLayerOptions = Pick<LayerOptions, "hillshade" | "terrain" | "exaggeration">;

interface TerrainMapProps {
  id?: string;
  center: [lon: number, lat: number];
  height: string;
  layerOptions?: TerrainLayerOptions;
  children?: ReactNode;
}

export function TerrainMap({ id, center, height, layerOptions, children }: TerrainMapProps) {
  layerOptions ??= {
    hillshade: true,
    terrain: true,
    exaggeration: 1.3,
  };
  return (
    <RMap
      id={id}
      minZoom={12}
      initialPitch={60}
      initialBearing={-20}
      initialCenter={center}
      style={{ width: "100%", height }}
      mapStyle="https://tiles.openfreemap.org/styles/bright"
    >
      {children}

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
        maxzoom={12}
      />

      <Show when={layerOptions.terrain}>
        <RTerrain source="terrain-mesh-data" exaggeration={layerOptions.exaggeration} />
      </Show>
    </RMap>
  );
}
