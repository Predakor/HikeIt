import * as maplibregl from "maplibre-gl";
// maplibre-gl resolves its worker relative to its own runtime URL, which Vite can't
// statically detect, so the file never lands in the build output without this.
import workerUrl from "maplibre-gl/dist/maplibre-gl-worker.mjs?url";

maplibregl.setWorkerUrl(workerUrl);
