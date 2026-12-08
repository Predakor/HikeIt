namespace Domain.GeoFeatures.Sync;

/// <summary>One imported row as it moves through the sync filter chain.</summary>
public sealed class GeoFeatureSyncCandidate(ImportedGeoFeature imported)
{
    public ImportedGeoFeature Imported { get; } = imported;

    public int? RegionId { get; set; }

    public GeoFeature? MatchedFeature { get; set; }

    public SyncStatus? Status { get; set; }

    public bool HasMissingDataWarning { get; set; }

    public bool IsUnassignedRegionFlagged { get; set; }
}
