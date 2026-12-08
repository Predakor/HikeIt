namespace Domain.GeoFeatures.Sync;

// The state the sync filters refine. ExistingFeatures is how MatchExistingFilter reaches already-imported rows.
public sealed class GeoFeatureSyncChain(
    IList<GeoFeatureSyncCandidate> candidates,
    IGeoFeatureMatchSource existingFeatures
)
{
    public IList<GeoFeatureSyncCandidate> Candidates { get; set; } = candidates;
    public IGeoFeatureMatchSource ExistingFeatures { get; } = existingFeatures;
}
