import type { InputsLayout } from "@/components/Utils/RenderInputs/inputTypes";
import { useForm, useWatch } from "react-hook-form";

export interface LayerOptions {
  hillshade: boolean;
  terrain: boolean;
  exaggeration: number;
  peaks: boolean;
  allPeaks: boolean;
}

// exaggeration matches TerrainMap's own hardcoded fallback, so admin/non-admin render identically on mount
const DEFAULT_LAYER_OPTIONS: LayerOptions = {
  hillshade: true,
  terrain: true,
  exaggeration: 1.3,
  peaks: true,
  allPeaks: false,
};

export const layerConfig: InputsLayout = [
  {
    type: "group",
    key: "toggles",
    direction: "row",
    items: [
      { key: "hillshade", label: "Hillshade", type: "checkbox" },
      { key: "terrain", label: "3D terrain", type: "checkbox" },
      { key: "peaks", label: "Peaks", type: "checkbox" },
      { key: "allPeaks", label: "All region peaks", type: "checkbox" },
    ],
  },
  {
    key: "exaggeration",
    label: "Terrain exaggeration",
    type: "range",
    min: 0.5,
    max: 5,
    step: 0.1,
  },
];

export default function useLayerControls(defaults: LayerOptions = DEFAULT_LAYER_OPTIONS) {
  const form = useForm<LayerOptions>({ defaultValues: defaults });
  const watched = useWatch({ control: form.control });

  return { form, options: { ...defaults, ...watched } as LayerOptions };
}
