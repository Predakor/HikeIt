using Domain.Common.Abstractions;

namespace Domain.GeoFeatures.Sync.Filters;

/// <summary>Attaches the nearest existing GeoFeature within MatchRadiusM to each candidate; drops none.</summary>
public sealed class MatchExistingFilter(MatchExistingFilter.Config config) : IFilter<GeoFeatureSyncChain>
{
    public sealed record Config(double MatchRadiusM) : ISyncFilterConfig
    {
        public IFilter<GeoFeatureSyncChain> CreateFilter() => new MatchExistingFilter(this);
    }

    public async ValueTask<GeoFeatureSyncChain> ApplyAsync(GeoFeatureSyncChain chain)
    {
        foreach (var candidate in chain.Candidates)
        {
            candidate.MatchedFeature = await chain.ExistingFeatures.FindNearest(
                candidate.Imported,
                config.MatchRadiusM
            );
        }

        return chain;
    }
}
