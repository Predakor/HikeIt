import { IconColor, IconHidden, IconVisible } from "@/Icons/Icons";
import { getRouteBoundsAndCenter } from "@/Utils/Maps/routeBounds";
import { debounce } from "@/Utils/debounce";
import { useMapActions, useSetHovered } from "@/components/MapVisualisations/MapData/hooks";
import { DefaultWidth, type RouteData } from "@/components/MapVisualisations/MapData/mapData.types";
import { useCurrentMap } from "@/components/MapVisualisations/MapSettings/hooks";
import { Flex, IconButton, Input, Stack, Text } from "@chakra-ui/react";
import { memo, useMemo, type MouseEvent } from "react";

interface Props {
  route: RouteData;
}

function RouteFilter({ route }: Props) {
  const mapHook = useCurrentMap();
  const actions = useMapActions();
  const setHovered = useSetHovered();

  const setColorDebounced = useMemo(
    () => debounce((index: number, color: string) => actions.setColor(index, color), 50),
    [actions],
  );

  const locateHandler = () => {
    const { bounds } = getRouteBoundsAndCenter([route]);
    if (!mapHook) {
      return;
    }

    mapHook.fitBounds(bounds, {
      bearing: mapHook.getBearing(),
      pitch: mapHook.getPitch(),
      linear: true,
      duration: 700,
    });
  };

  const setRouteVisibility = () => {
    actions.setVisibility(route.index, !route.visible);
  };

  // anything but the icon buttons (eye/color) counts as clicking the row itself, including the name text
  const isActionButtonClick = (e: MouseEvent<HTMLElement>) => {
    return (e.target as HTMLElement).closest("button") !== null;
  };

  const handleRowClick = (e: MouseEvent<HTMLElement>) => {
    if (isActionButtonClick(e)) {
      return;
    }

    // pins the hover look (widened route, full-width gradient) until clicked again, and centers the map on it
    if (route.selected) {
      actions.setSelected(null);
      return;
    }
    actions.setSelected(route.index);
    locateHandler();
  };

  const handleRowDoubleClick = (e: MouseEvent<HTMLElement>) => {
    if (isActionButtonClick(e)) {
      return;
    }

    locateHandler();
  };

  return (
    <Stack
      direction={"row"}
      width={"full"}
      justify={"space-between"}
      align={"center"}
      padding={1}
      rounded={"md"}
      cursor={"pointer"}
      bgImage={`linear-gradient(to right, ${route.color}, transparent)`}
      bgRepeat={"no-repeat"}
      css={{
        // selected keeps the hover-sized gradient even at rest, since selecting pins the hover look
        backgroundSize:
          route.selected ? "85% 100%"
          : route.width > DefaultWidth ? "70% 100%"
          : "55% 100%",
        transition: "background-size 0.3s ease",
        "&:hover": { backgroundSize: "85% 100%" },
      }}
      onClick={handleRowClick}
      onDoubleClick={handleRowDoubleClick}
      onPointerEnter={() => setHovered({ kind: "route", id: route.index })}
      onPointerLeave={() => setHovered(undefined)}
    >
      {route.name && (
        <Text
          fontSize={"sm"}
          fontWeight={"medium"}
          color={"white"}
          textShadow={"0 1px 2px rgba(0, 0, 0, 0.4)"}
          userSelect={"none"}
          overflow={"hidden"}
          textOverflow={"ellipsis"}
          whiteSpace={"nowrap"}
        >
          {route.name}
        </Text>
      )}

      <Flex gap={1}>
        <IconButton
          size={"sm"}
          variant={"subtle"}
          colorPalette={"gray"}
          aria-label="Show/Hide route"
          onClick={setRouteVisibility}
        >
          {route.visible ?
            <IconVisible />
          : <IconHidden />}
        </IconButton>

        <IconButton
          size={"sm"}
          variant={"subtle"}
          colorPalette={"gray"}
          aria-label="Change route color"
          position={"relative"}
        >
          <IconColor />
          {/* invisible native picker stretched over the button, so a click opens it in place */}
          <Input
            type="color"
            position={"absolute"}
            inset={0}
            width={"full"}
            height={"full"}
            minWidth={0}
            padding={0}
            border={0}
            opacity={0}
            cursor={"pointer"}
            // disabled={slopeColoringEnabled}
            defaultValue={route.color}
            onChange={(e) => setColorDebounced(route.index, e.target.value)}
          />
        </IconButton>
      </Flex>
    </Stack>
  );
}
export default memo(RouteFilter);
