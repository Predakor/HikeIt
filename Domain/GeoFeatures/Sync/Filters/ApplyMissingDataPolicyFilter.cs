using Domain.Common.Abstractions;

namespace Domain.GeoFeatures.Sync.Filters;

public enum MissingFieldPolicy
{
    Skip,
    ImportWithWarning,
    Reject,
}

/// <summary>Enforces MissingFieldPolicy for candidates missing a required OSM field (Name or ElevationM).</summary>
public sealed class ApplyMissingDataPolicyFilter(ApplyMissingDataPolicyFilter.Config config)
    : SyncFilter<GeoFeatureSyncChain>
{
    private static bool HasMissingData(GeoFeatureSyncCandidate candidate)
    {
        return candidate.Imported.Name is null || candidate.Imported.ElevationM is null;
    }

    public sealed record Config(MissingFieldPolicy Policy) : ISyncFilterConfig
    {
        public IFilter<GeoFeatureSyncChain> CreateFilter() => new ApplyMissingDataPolicyFilter(this);
    }

    public override GeoFeatureSyncChain Apply(GeoFeatureSyncChain chain)
    {
        if (config.Policy == MissingFieldPolicy.ImportWithWarning)
        {
            foreach (var candidate in chain.Candidates.Where(HasMissingData))
            {
                candidate.HasMissingDataWarning = true;
            }

            return chain;
        }

        // Skip and Reject both drop the row for now; distinguishing "silently skipped" from
        // "rejected with a reason" belongs to the admin diff endpoint, which doesn't exist yet.
        chain.Candidates = chain
            .Candidates.Where(candidate => !HasMissingData(candidate))
            .ToList();

        return chain;
    }
}
