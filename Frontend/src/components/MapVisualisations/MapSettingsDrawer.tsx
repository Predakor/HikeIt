import { IconClose } from "@/Icons/Icons";
import { Box, Drawer, Flex, Heading, IconButton, Stack } from "@chakra-ui/react";
import "maplibre-gl/dist/maplibre-gl.css";
import { RMapContextProvider } from "maplibre-react-components";
import type { ReactNode } from "react";
import { MapSettingsProvider } from "./MapSettings/MapSettingsProvider";

interface MapSettingsDrawerProps {
  children: ReactNode;
  controls?: ReactNode;
}

export function MapSettingsDrawer({ children, controls }: MapSettingsDrawerProps) {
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
                    <Flex justify={"space-between"} align={"center"}>
                      <Heading size={"xl"}>Map settings</Heading>
                      <Drawer.CloseTrigger asChild position="static">
                        <IconButton size={"lg"} variant={"subtle"} aria-label="Close settings">
                          <IconClose />
                        </IconButton>
                      </Drawer.CloseTrigger>
                    </Flex>
                    {controls}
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
