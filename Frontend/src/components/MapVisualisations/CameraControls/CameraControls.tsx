import { applyCameraLimits } from "@/Utils/Maps/cameraLimits";
import RenderInputs from "@/components/Utils/RenderInputs/RenderInputs";
import { Stack } from "@chakra-ui/react";
import { memo, useEffect } from "react";
import { useCameraSettings, useCurrentMap } from "../MapSettings/hooks";
import { cameraConfig } from "./useCameraControls";

function CameraControls() {
  const { form, options } = useCameraSettings();
  const map = useCurrentMap();

  useEffect(() => {
    if (!map) {
      return;
    }
    applyCameraLimits(map, options);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [map, options.minZoom, options.maxZoom, options.minPitch, options.maxPitch]);

  return (
    <Stack gap={4}>
      <RenderInputs config={cameraConfig} formHook={form} />
    </Stack>
  );
}

export default memo(CameraControls);
