using Domain.Common.Abstractions;

namespace Domain.GeoFeatures.Sync.Filters;

/// <summary>Assigns each candidate's RegionId by testing its point against synced Region boundaries.</summary>
public sealed class AssignRegionFilter : IFilter<GeoFeatureSyncChain>
{
    public sealed record Config : ISyncFilterConfig
    {
        public IFilter<GeoFeatureSyncChain> CreateFilter() => new AssignRegionFilter();
    }

    public async ValueTask<GeoFeatureSyncChain> ApplyAsync(GeoFeatureSyncChain chain)
    {
        foreach (var candidate in chain.Candidates)
        {
            var region = await chain.Regions.FindContaining(candidate.Imported);
            candidate.RegionId = region?.Id;
        }

        return chain;
    }
}
