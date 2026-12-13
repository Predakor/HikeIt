import type { SyncStatus } from "../types/geoFeatureSync.types";

export const statusBadge: Record<SyncStatus, { label: string; colorPalette: string }> = {
  new: { label: "New", colorPalette: "green" },
  changed: { label: "Changed", colorPalette: "orange" },
  unchanged: { label: "Unchanged", colorPalette: "gray" },
};
