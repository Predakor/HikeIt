import type { RouteGroup } from "../route.types";
import AdminPages from "@/pages/Admin";
export const adminRoutes: RouteGroup = {
  type: "group",
  path: "admin",
  label: "",
  pages: [
    {
      type: "item",
      path: "",
      label: "Admin",
      Page: AdminPages.AdminCenter,
    },
    {
      type: "item",
      path: "peaks",
      label: "manage peaks",
      Page: AdminPages.ManagePeaks,
    },
    {
      type: "item",
      path: "regions",
      label: "manage regions",
      Page: AdminPages.ManageRegions,
    },
    {
      type: "item",
      path: "regions/:regionId",
      label: "manage regions",
      Page: AdminPages.UpdateRegion,
    },
    {
      type: "item",
      path: "appSettings",
      label: "Manage App settings",
      Page: AdminPages.AppSettings,
    },
    {
      type: "item",
      path: "pipeline",
      label: "Pipeline config",
      Page: AdminPages.PipelineBench,
    },
    {
      type: "item",
      path: "geo-feature-sync",
      label: "GeoFeature sync",
      Page: AdminPages.GeoFeatureSync,
    },
  ],
};
