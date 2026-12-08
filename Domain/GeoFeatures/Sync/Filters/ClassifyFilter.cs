using Domain.Common.Abstractions;

namespace Domain.GeoFeatures.Sync.Filters;

/// <summary>Derives each candidate's SyncStatus from whether/how it matched; drops none.</summary>
public sealed class ClassifyFilter(ClassifyFilter.Config config) : SyncFilter<GeoFeatureSyncChain>
{
    public sealed record Config(double ElevationToleranceM) : ISyncFilterConfig
    {
        public IFilter<GeoFeatureSyncChain> CreateFilter() => new ClassifyFilter(this);
    }

    public override GeoFeatureSyncChain Apply(GeoFeatureSyncChain chain)
    {
        foreach (var candidate in chain.Candidates)
        {
            candidate.Status = Classify(candidate);
        }

        return chain;
    }

    private SyncStatus Classify(GeoFeatureSyncCandidate candidate)
    {
        if (candidate.MatchedFeature is null)
        {
            return SyncStatus.New;
        }

        if (candidate.Imported.ElevationM is not double importedElevation)
        {
            return SyncStatus.Unchanged;
        }

        var elevationDelta = Math.Abs(candidate.MatchedFeature.ElevationM - importedElevation);

        return elevationDelta > config.ElevationToleranceM
            ? SyncStatus.Changed
            : SyncStatus.Unchanged;
    }
}
