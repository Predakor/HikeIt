import { useId, useMemo, type ReactNode } from "react";
import useCameraControls from "../CameraControls/useCameraControls";
import useLayerControls from "../LayerControls/useLayerControls";
import {
  CameraSettingsContext,
  LayerFormContext,
  LayerOptionsContext,
  MapIdContext,
} from "./hooks";

interface MapSettingsProviderProps {
  children: ReactNode;
  mapId?: string;
}

export function MapSettingsProvider({ children, mapId }: MapSettingsProviderProps) {
  const generatedMapId = useId();
  const { form: cameraForm, options: cameraOptions } = useCameraControls();
  const { form: layerForm, options: layerOptions } = useLayerControls();

  const camera = useMemo(
    () => ({ form: cameraForm, options: cameraOptions }),
    [cameraForm, cameraOptions],
  );

  return (
    <MapIdContext value={mapId ?? generatedMapId}>
      <CameraSettingsContext value={camera}>
        <LayerFormContext value={layerForm}>
          <LayerOptionsContext value={layerOptions}>{children}</LayerOptionsContext>
        </LayerFormContext>
      </CameraSettingsContext>
    </MapIdContext>
  );
}
