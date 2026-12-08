import {
  useMapActions,
  useMapGlobals,
  useMapRoutes,
} from "@/components/MapVisualisations/MapData/hooks";
import { Flex, For, GridItem, SimpleGrid, Stack, Switch } from "@chakra-ui/react";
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
      width={"full"}
    >
      <SimpleGrid columns={2} gap={"4"} alignContent={"start"} width={"full"}>
        <GridItem colSpan={2} asChild>
          <Stack>
            <For each={routes}>{(route) => <RouteFilter route={route} key={route.index} />}</For>
          </Stack>
        </GridItem>

        <GridItem colSpan={2}>
          <Flex justify={"space-between"}>
            <Switch.Root
              checked={globals.isGradientEnabled}
              onCheckedChange={({ checked }) => actions.toogleGlobalGradient(checked)}
            >
              <Switch.HiddenInput />
              <Switch.Control />
              <Switch.Label>Slope coloring</Switch.Label>
            </Switch.Root>
            {controlButton}
          </Flex>
        </GridItem>
      </SimpleGrid>
    </Stack>
  );
}
