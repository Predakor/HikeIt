import AdminLayout from "@/Layout/AdminLayout";
import FetchWrapper from "@/components/Utils/Fetching/FetchWrapper";
import { CountryPicker } from "@/modules/GeoFeatureSync/CountryPicker/CountryPicker";
import { FlagFilter } from "@/modules/GeoFeatureSync/FlagFilter/FlagFilter";
import { PreviewResults } from "@/modules/GeoFeatureSync/PreviewResults/PreviewResults";
import { StatusFilter } from "@/modules/GeoFeatureSync/StatusFilter/StatusFilter";
import { useGeoFeatureSyncCountries } from "@/modules/GeoFeatureSync/api/useGeoFeatureSyncCountries";
import { useGeoFeatureSyncPreview } from "@/modules/GeoFeatureSync/api/useGeoFeatureSyncPreview";
import { useGeoFeatureSyncFilters } from "@/modules/GeoFeatureSync/hooks/useGeoFeatureSyncFilters";
import { Flex, Show, Spinner, Stack, Text } from "@chakra-ui/react";

const LoadingPreview = () => (
  <Flex justify={"center"} align={"center"} minH={"40"} gap={3}>
    <Spinner />
    <Text color={"fg.muted"}>Loading preview…</Text>
  </Flex>
);

export default function GeoFeatureSyncAdminPage() {
  const {
    country,
    setCountry,
    visibleStatuses,
    toggleStatus,
    activeFlags,
    toggleFlag,
    search,
    searchInput,
    setSearchInput,
    page,
    setPage,
  } = useGeoFeatureSyncFilters();

  const getCountries = useGeoFeatureSyncCountries();
  const getPreview = useGeoFeatureSyncPreview(country);

  return (
    <AdminLayout title="GeoFeature sync">
      <Stack gap={4}>
        <Flex gap={6} align={"center"} wrap={"wrap"}>
          <FetchWrapper request={getCountries}>
            {(countries) => (
              <CountryPicker countries={countries} selected={country} onSelect={setCountry} />
            )}
          </FetchWrapper>
          <Show when={getCountries.isFetching && !getCountries.isLoading}>
            <Spinner size={"sm"} />
          </Show>
          <Show when={!!country}>
            <StatusFilter selected={visibleStatuses} onToggle={toggleStatus} />
            <FlagFilter selected={activeFlags} onToggle={toggleFlag} />
          </Show>
        </Flex>
        <Show when={!!country}>
          <FetchWrapper request={getPreview} LoadingComponent={LoadingPreview}>
            {(preview) => (
              <PreviewResults
                candidates={preview.candidates}
                visibleStatuses={visibleStatuses}
                activeFlags={activeFlags}
                search={search}
                searchInput={searchInput}
                onSearchInputChange={setSearchInput}
                page={page}
                onPageChange={setPage}
                isFetching={getPreview.isFetching}
              />
            )}
          </FetchWrapper>
        </Show>
      </Stack>
    </AdminLayout>
  );
}
