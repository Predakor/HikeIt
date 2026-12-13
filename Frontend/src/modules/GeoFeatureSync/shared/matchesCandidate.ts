import type { FlagKey, GeoFeatureSyncCandidate, SyncStatus } from "../types/geoFeatureSync.types";

export function matchesStatus(
  candidate: GeoFeatureSyncCandidate,
  visibleStatuses: Set<SyncStatus>,
): boolean {
  return (
    visibleStatuses.size === 0 || candidate.status === null || visibleStatuses.has(candidate.status)
  );
}

export function matchesFlags(
  candidate: GeoFeatureSyncCandidate,
  activeFlags: Set<FlagKey>,
): boolean {
  if (activeFlags.size === 0) {
    return true;
  }
  return (
    (activeFlags.has("missingData") && candidate.hasMissingDataWarning) ||
    (activeFlags.has("unassignedRegion") && candidate.isUnassignedRegionFlagged)
  );
}

export function matchesSearch(candidate: GeoFeatureSyncCandidate, search: string): boolean {
  if (!search) {
    return true;
  }
  const needle = search.toLowerCase();
  return (
    !!candidate.name?.toLowerCase().includes(needle) ||
    candidate.externalId.toLowerCase().includes(needle)
  );
}
