import { Badge, For, Show, Table, Text } from "@chakra-ui/react";
import { statusBadge } from "../shared/statusBadge";
import type { GeoFeatureSyncCandidate } from "../types/geoFeatureSync.types";

interface Props {
  candidates: GeoFeatureSyncCandidate[];
}

const columns = ["Kind", "Name", "External id", "Elevation (m)", "Status", "Matched id", "Flags"];

export function PreviewTable({ candidates }: Props) {
  return (
    <Table.Root variant={"outline"} size={"sm"}>
      <Table.Header>
        <Table.Row>
          <For each={columns}>
            {(column) => <Table.ColumnHeader key={column}>{column}</Table.ColumnHeader>}
          </For>
        </Table.Row>
      </Table.Header>
      <Table.Body>
        <For each={candidates}>
          {(candidate) => <CandidateRow key={candidate.externalId} candidate={candidate} />}
        </For>
      </Table.Body>
    </Table.Root>
  );
}

function CandidateRow({ candidate }: { candidate: GeoFeatureSyncCandidate }) {
  const badge = candidate.status ? statusBadge[candidate.status] : undefined;

  return (
    <Table.Row>
      <Table.Cell>{candidate.kind}</Table.Cell>
      <Table.Cell>{candidate.name ?? <Text color={"fg.muted"}>—</Text>}</Table.Cell>
      <Table.Cell>{candidate.externalId}</Table.Cell>
      <Table.Cell>{candidate.elevationM ?? "—"}</Table.Cell>
      <Table.Cell>
        <Show when={badge}>
          <Badge colorPalette={badge?.colorPalette} variant={"subtle"}>
            {badge?.label}
          </Badge>
        </Show>
      </Table.Cell>
      <Table.Cell>{candidate.matchedFeatureId ?? "—"}</Table.Cell>
      <Table.Cell>
        <Show when={candidate.hasMissingDataWarning}>
          <Badge colorPalette={"yellow"} variant={"subtle"} mr={1}>
            Missing data
          </Badge>
        </Show>
        <Show when={candidate.isUnassignedRegionFlagged}>
          <Badge colorPalette={"purple"} variant={"subtle"}>
            Unassigned region
          </Badge>
        </Show>
      </Table.Cell>
    </Table.Row>
  );
}
