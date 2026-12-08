import { IconClose } from "@/Icons/Icons";
import { SecondaryButton } from "@/components/ui/Buttons";
import { Box, Drawer, Stack } from "@chakra-ui/react";
import "maplibre-gl/dist/maplibre-gl.css";
import { RMapContextProvider } from "maplibre-react-components";
import type { ReactNode } from "react";
import CameraControls from "./CameraControls/CameraControls";
import LayerControls from "./LayerControls/LayerControls";
import { MapSettingsProvider } from "./MapSettings/MapSettingsProvider";

interface MapSettingsDrawerProps {
  children: ReactNode;
  extraControls?: ReactNode;
}

export function MapSettingsDrawer({ children, extraControls }: MapSettingsDrawerProps) {
  return (
    <MapSettingsProvider>
      <RMapContextProvider>
        <Drawer.Root
          modal={false}
          trapFocus={false}
          preventScroll={false}
          closeOnInteractOutside={false}
          placement="end"
        >
          <Box position="relative" overflow="hidden">
            {children}
            <Drawer.Positioner
              pos={"absolute"}
              inset="0"
              width="full"
              height="full"
              pointerEvents="none"
            >
              <Drawer.Content
                padding={2}
                bg="blackAlpha.700"
                backdropFilter="blur(4px) saturate(160%)"
                boxShadow="lg"
              >
                <Drawer.Body padding={0}>
                  <Stack gap={4}>
                    <Drawer.CloseTrigger asChild position="static">
                      <SecondaryButton size={"sm"} variant={"subtle"}>
                        <IconClose />
                      </SecondaryButton>
                    </Drawer.CloseTrigger>
                    {extraControls}
                    <CameraControls />
                    <LayerControls />
                  </Stack>
                </Drawer.Body>
              </Drawer.Content>
            </Drawer.Positioner>
          </Box>
        </Drawer.Root>
      </RMapContextProvider>
    </MapSettingsProvider>
  );
}
