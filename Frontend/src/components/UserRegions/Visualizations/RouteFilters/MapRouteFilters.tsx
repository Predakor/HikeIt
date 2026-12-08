import {
  useMapActions,
  useMapGlobals,
  useMapRoutes,
} from "@/components/MapVisualisations/MapData/hooks";
import { PrimaryButton } from "@/components/ui/Buttons";
import { Flex, For, GridItem, SimpleGrid, Stack } from "@chakra-ui/react";
import { type ReactElement } from "react";
import RouteFilter from "./RouteFilter";

interface Props {
  controlButton?: ReactElement;
}

export default function MapRouteFilters({ controlButton }: Props) {
  const routes = useMapRoutes();
  const globals = useMapGlobals();
  const actions = useMapActions();

  return (
    <Stack
      direction={{
        lg: "row",
      }}
    >
      <SimpleGrid columns={2} gap={"4"} alignContent={"start"}>
        <GridItem colSpan={2}>
          <Flex justify={"space-between"}>
            <PrimaryButton onClick={() => actions.toogleGlobalGradient()} size={"sm"}>
              {globals.isGradientEnabled ? "Slope coloring: On" : "Slope coloring: Off"}
            </PrimaryButton>
            {controlButton}
          </Flex>
        </GridItem>

        <GridItem colSpan={2} asChild>
          <Stack>
            <For each={routes}>{(route) => <RouteFilter route={route} key={route.index} />}</For>
          </Stack>
        </GridItem>
      </SimpleGrid>
    </Stack>
  );
}
