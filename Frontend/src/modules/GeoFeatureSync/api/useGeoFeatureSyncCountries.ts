import api from "@/Utils/Api/apiRequest";
import { cacheTimes } from "@/Utils/Api/staleTimes";
import { useQuery } from "@tanstack/react-query";

export function useGeoFeatureSyncCountries() {
  return useQuery({
    queryKey: ["geo-feature-sync-countries"],
    queryFn: () => api.get<string[]>("geo-features/sync/countries"),
    staleTime: cacheTimes.none,
  });
}
