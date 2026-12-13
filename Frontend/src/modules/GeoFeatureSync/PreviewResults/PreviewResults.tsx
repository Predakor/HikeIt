import { PreviewTable } from "@/modules/GeoFeatureSync/PreviewTable/PreviewTable";
import {
  matchesFlags,
  matchesSearch,
  matchesStatus,
} from "@/modules/GeoFeatureSync/shared/matchesCandidate";
import type {
  FlagKey,
  GeoFeatureSyncCandidate,
  SyncStatus,
} from "@/modules/GeoFeatureSync/types/geoFeatureSync.types";
import {
  ButtonGroup,
  Flex,
  IconButton,
  Input,
  Pagination,
  Show,
  Spinner,
  Stack,
  Text,
} from "@chakra-ui/react";
import { LuChevronLeft, LuChevronRight } from "react-icons/lu";

const pageSize = 50;

interface Props {
  candidates: GeoFeatureSyncCandidate[];
  visibleStatuses: Set<SyncStatus>;
  activeFlags: Set<FlagKey>;
  search: string;
  searchInput: string;
  onSearchInputChange: (value: string) => void;
  page: number;
  onPageChange: (page: number) => void;
  isFetching: boolean;
}

export function PreviewResults({
  candidates,
  visibleStatuses,
  activeFlags,
  search,
  searchInput,
  onSearchInputChange,
  page,
  onPageChange,
  isFetching,
}: Props) {
  const filtered = candidates.filter(
    (candidate) =>
      matchesStatus(candidate, visibleStatuses) &&
      matchesFlags(candidate, activeFlags) &&
      matchesSearch(candidate, search),
  );
  const pageItems = filtered.slice((page - 1) * pageSize, page * pageSize);

  return (
    <Stack gap={4}>
      <Flex align={"center"} justify={"space-between"} wrap={"wrap"} gap={3}>
        <Flex align={"center"} gap={3}>
          <Input
            placeholder={"Search by name or external id…"}
            value={searchInput}
            onChange={(event) => onSearchInputChange(event.target.value)}
            size={"sm"}
            width={"64"}
          />
          <Text fontSize={"sm"} color={"fg.muted"}>
            Showing {filtered.length} of {candidates.length}
          </Text>
          <Show when={isFetching}>
            <Spinner size={"xs"} />
          </Show>
        </Flex>
        <Pagination.Root
          count={filtered.length}
          pageSize={pageSize}
          page={page}
          onPageChange={(details) => onPageChange(details.page)}
        >
          <ButtonGroup size={"sm"} variant={"ghost"}>
            <Pagination.PrevTrigger asChild>
              <IconButton aria-label={"Previous page"}>
                <LuChevronLeft />
              </IconButton>
            </Pagination.PrevTrigger>
            <Pagination.Items
              render={(item) => (
                <IconButton
                  variant={{ base: "ghost", _selected: "outline" }}
                  aria-label={`Page ${item.value}`}
                >
                  {item.value}
                </IconButton>
              )}
            />
            <Pagination.NextTrigger asChild>
              <IconButton aria-label={"Next page"}>
                <LuChevronRight />
              </IconButton>
            </Pagination.NextTrigger>
          </ButtonGroup>
        </Pagination.Root>
      </Flex>
      <PreviewTable candidates={pageItems} />
    </Stack>
  );
}
