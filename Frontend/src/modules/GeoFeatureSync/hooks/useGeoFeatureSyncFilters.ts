import { useEffect, useState } from "react";
import { useSearchParams } from "react-router";
import type { FlagKey, SyncStatus } from "../types/geoFeatureSync.types";

const countryParamName = "country";
const statusParamName = "status";
const flagParamName = "flags";
const searchParamName = "search";
const pageParamName = "page";

const searchDebounceMs = 300;

// The one place page gets reset - every filter/search/country change should land back on page 1.
function withResetPage(params: URLSearchParams): URLSearchParams {
  const next = new URLSearchParams(params);
  next.delete(pageParamName);
  return next;
}

// URLSearchParams has no "replace this key's values" method, only append/delete - so rebuilding
// a multi-value param means clearing it, then appending the toggled list back one at a time.
function withToggledValue(params: URLSearchParams, key: string, value: string): URLSearchParams {
  const next = new URLSearchParams(params);
  const current = next.getAll(key);
  next.delete(key);
  const values = current.includes(value) ? current.filter((v) => v !== value) : [...current, value];
  values.forEach((v) => next.append(key, v));
  return withResetPage(next);
}

export function useGeoFeatureSyncFilters() {
  const [searchParams, setSearchParams] = useSearchParams();

  const country = searchParams.get(countryParamName) ?? undefined;
  const visibleStatuses = new Set(searchParams.getAll(statusParamName) as SyncStatus[]);
  const activeFlags = new Set(searchParams.getAll(flagParamName) as FlagKey[]);
  const search = searchParams.get(searchParamName) ?? "";
  const page = Number(searchParams.get(pageParamName) ?? "1");

  const [searchInput, setSearchInput] = useState(search);

  // Typing updates local state instantly; the URL (and therefore the actual filter) catches up after a pause.
  useEffect(() => {
    const timer = setTimeout(() => {
      if (searchInput === search) {
        return;
      }
      const nextSearchParams = new URLSearchParams(searchParams);
      if (searchInput) {
        nextSearchParams.set(searchParamName, searchInput);
      } else {
        nextSearchParams.delete(searchParamName);
      }
      setSearchParams(withResetPage(nextSearchParams), { replace: true });
    }, searchDebounceMs);

    return () => clearTimeout(timer);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [searchInput]);

  const setCountry = (next: string) => {
    const nextSearchParams = new URLSearchParams(searchParams);
    nextSearchParams.set(countryParamName, next);
    setSearchParams(withResetPage(nextSearchParams));
  };

  const toggleStatus = (status: SyncStatus) => {
    setSearchParams(withToggledValue(searchParams, statusParamName, status));
  };

  const toggleFlag = (flag: FlagKey) => {
    setSearchParams(withToggledValue(searchParams, flagParamName, flag));
  };

  const setPage = (next: number) => {
    const nextSearchParams = new URLSearchParams(searchParams);
    nextSearchParams.set(pageParamName, String(next));
    setSearchParams(nextSearchParams);
  };

  return {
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
  };
}
