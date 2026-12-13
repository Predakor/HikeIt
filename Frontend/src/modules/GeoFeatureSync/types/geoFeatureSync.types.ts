export type GeoFeatureKind = "peak" | "hut";
export type SyncStatus = "new" | "changed" | "unchanged";
export type FlagKey = "missingData" | "unassignedRegion";

export interface GeoFeatureSyncCandidate {
  kind: GeoFeatureKind;
  externalId: string;
  lat: number;
  lon: number;
  name: string | null;
  elevationM: number | null;
  status: SyncStatus | null;
  hasMissingDataWarning: boolean;
  isUnassignedRegionFlagged: boolean;
  matchedFeatureId: number | null;
}

export interface GeoFeatureSyncPreviewResponse {
  country: string;
  candidates: GeoFeatureSyncCandidate[];
}
