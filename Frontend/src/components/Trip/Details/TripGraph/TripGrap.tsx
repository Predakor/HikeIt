import FetchWrapper from "@/components/Utils/Fetching/FetchWrapper";
import useResourceLink from "@/hooks/Api/useResourceLink";
import type { ResourceUrl } from "@/types/Api/types";
import ElevationGraph from "./ElevationGraph";
import type { ChartData } from "./grap.types";

function TripGrap({ data }: { data: ResourceUrl }) {
  const getElevationData = useResourceLink<ChartData>(data);

  return (
    <FetchWrapper request={getElevationData}>{(d) => <ElevationGraph data={d} />}</FetchWrapper>
  );
}

export default TripGrap;
