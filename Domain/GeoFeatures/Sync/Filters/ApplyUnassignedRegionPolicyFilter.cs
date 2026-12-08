using Domain.Common.Abstractions;

namespace Domain.GeoFeatures.Sync.Filters;

public enum UnassignedRegionPolicy
{
    Skip,
    FlagUnassigned,
}

/// <summary>
/// Enforces UnassignedRegionPolicy for candidates with no RegionId. Pairing Skip with the
/// current AssignRegionFilter stub (always null) would drop every candidate; use FlagUnassigned
/// until Region boundaries exist.
/// </summary>
public sealed class ApplyUnassignedRegionPolicyFilter(ApplyUnassignedRegionPolicyFilter.Config config)
    : SyncFilter<GeoFeatureSyncChain>
{
    public sealed record Config(UnassignedRegionPolicy Policy) : ISyncFilterConfig
    {
        public IFilter<GeoFeatureSyncChain> CreateFilter() => new ApplyUnassignedRegionPolicyFilter(this);
    }

    public override GeoFeatureSyncChain Apply(GeoFeatureSyncChain chain)
    {
        if (config.Policy == UnassignedRegionPolicy.FlagUnassigned)
        {
            foreach (var candidate in chain.Candidates.Where(candidate => candidate.RegionId is null))
            {
                candidate.IsUnassignedRegionFlagged = true;
            }

            return chain;
        }

        chain.Candidates = chain
            .Candidates.Where(candidate => candidate.RegionId is not null)
            .ToList();

        return chain;
    }
}
