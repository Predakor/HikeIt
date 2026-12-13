import { Button, Flex, For, Text } from "@chakra-ui/react";
import { statusBadge } from "../shared/statusBadge";
import type { SyncStatus } from "../types/geoFeatureSync.types";

const allStatuses: SyncStatus[] = ["new", "changed", "unchanged"];

interface Props {
  selected: Set<SyncStatus>;
  onToggle: (status: SyncStatus) => void;
}

export function StatusFilter({ selected, onToggle }: Props) {
  return (
    <Flex align={"center"} gap={2} wrap={"wrap"}>
      <Text fontSize={"sm"} color={"fg.muted"}>
        Status:
      </Text>
      <For each={allStatuses}>
        {(status) => {
          const badge = statusBadge[status];
          const isActive = selected.has(status);
          return (
            <Button
              key={status}
              size={"sm"}
              variant={isActive ? "solid" : "outline"}
              colorPalette={isActive ? badge.colorPalette : "gray"}
              onClick={() => onToggle(status)}
            >
              {badge.label}
            </Button>
          );
        }}
      </For>
    </Flex>
  );
}
