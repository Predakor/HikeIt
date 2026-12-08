import { createContext, useContext } from "react";

export const TripNameContext = createContext<string | undefined>(undefined);

// undefined outside a trip page (e.g. region routes), where there's no single route to name
export function useTripName(): string | undefined {
  return useContext(TripNameContext);
}
