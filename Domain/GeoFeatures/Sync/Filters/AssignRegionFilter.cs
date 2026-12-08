using Domain.Common.Abstractions;

namespace Domain.GeoFeatures.Sync.Filters;

/// <summary>Stub until Region boundary polygons exist (#53 follow-up): leaves every candidate's RegionId null.</summary>
public sealed class AssignRegionFilter : SyncFilter<GeoFeatureSyncChain>
{
    public sealed record Config : ISyncFilterConfig
    {
        public IFilter<GeoFeatureSyncChain> CreateFilter() => new AssignRegionFilter();
    }

    public override GeoFeatureSyncChain Apply(GeoFeatureSyncChain chain) => chain;
}
