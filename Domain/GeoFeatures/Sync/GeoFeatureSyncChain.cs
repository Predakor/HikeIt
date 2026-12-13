namespace Domain.GeoFeatures.Sync;

// The state the sync filters refine. ExistingFeatures is how MatchExistingFilter reaches already-imported
// rows; Regions is how AssignRegionFilter reaches Regions with a synced Boundary.
public sealed class GeoFeatureSyncChain(
    IList<GeoFeatureSyncCandidate> candidates,
    IGeoFeatureMatchSource existingFeatures,
    IRegionMatchSource regions
)
{
    public IList<GeoFeatureSyncCandidate> Candidates { get; set; } = candidates;
    public IGeoFeatureMatchSource ExistingFeatures { get; } = existingFeatures;
    public IRegionMatchSource Regions { get; } = regions;
}
