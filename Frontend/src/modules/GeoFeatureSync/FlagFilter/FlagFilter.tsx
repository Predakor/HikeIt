import { Button, Flex, For, Text } from "@chakra-ui/react";
import type { FlagKey } from "../types/geoFeatureSync.types";

const allFlags: FlagKey[] = ["missingData", "unassignedRegion"];

const flagMeta: Record<FlagKey, { label: string; colorPalette: string }> = {
  missingData: { label: "Missing data", colorPalette: "yellow" },
  unassignedRegion: { label: "Unassigned region", colorPalette: "purple" },
};

interface Props {
  selected: Set<FlagKey>;
  onToggle: (flag: FlagKey) => void;
}

export function FlagFilter({ selected, onToggle }: Props) {
  return (
    <Flex align={"center"} gap={2} wrap={"wrap"}>
      <Text fontSize={"sm"} color={"fg.muted"}>
        Flags:
      </Text>
      <For each={allFlags}>
        {(flag) => {
          const meta = flagMeta[flag];
          const isActive = selected.has(flag);
          return (
            <Button
              key={flag}
              size={"sm"}
              variant={isActive ? "solid" : "outline"}
              colorPalette={isActive ? meta.colorPalette : "gray"}
              onClick={() => onToggle(flag)}
            >
              {meta.label}
            </Button>
          );
        }}
      </For>
    </Flex>
  );
}
