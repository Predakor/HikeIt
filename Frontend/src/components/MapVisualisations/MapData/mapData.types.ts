import type { GpxEntry } from "@/types/Api/gpx.types";
import type { FlatPosition } from "@/Utils/Maps/routeBounds";
import type { Feature, LineString } from "geojson";
import type { ExpressionSpecification } from "maplibre-gl";

export interface RouteData {
  data: Feature<LineString>;
  points: GpxEntry[];
  name?: string;
  gradient: ExpressionSpecification;
  gradientEnabled: boolean;
  color: string;
  width: number;
  opacity?: number;
  visible: boolean;
  selected: boolean;
  index: number;
}

export interface MapDataGlobals {
  center: FlatPosition;
  isGradientEnabled: boolean;
}

export type MapDataActions = {
  setVisibility: (index: number, visible: boolean) => void;
  setColor: (index: number, color: string) => void;
  setGradient: (index: number, enabled: boolean) => void;
  setWidth: (index: number, width: number) => void;
  // selection is exclusive: passing a route's index selects it and clears any other selection
  setSelected: (index: number | null) => void;
  toogleGlobalGradient: (overrideState?: boolean) => void;
};

export type HoverTarget = { kind: "route" | "peak" | "photo"; id: number };

export const DefaultWidth = 4;
export const DefaultVisibility = true;
// shared cap for the click-to-widen toggle and the hover widen, so they can't stack past one another
export const MaxRouteWidth = DefaultWidth * 1.5;
