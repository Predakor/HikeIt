import api from "@/Utils/Api/apiRequest";
import { cacheTimes } from "@/Utils/Api/staleTimes";
import { useQuery } from "@tanstack/react-query";
import type { GeoFeatureSyncPreviewResponse } from "../types/geoFeatureSync.types";

export function useGeoFeatureSyncPreview(country?: string) {
  return useQuery({
    queryKey: ["geo-feature-sync-preview", country],
    queryFn: () => api.get<GeoFeatureSyncPreviewResponse>("geo-features/sync/preview", { country }),
    enabled: !!country,
    staleTime: cacheTimes.none,
  });
}
