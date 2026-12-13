using Application.Trips.Analytics.Pipeline.Runners;
using Domain.Common.Abstractions;
using Domain.GeoFeatures.Sync;
using Domain.GeoFeatures.Sync.Filters;

namespace Application.GeoFeatures.Sync;

public static class GeoFeatureSyncDefaults
{
    public const double MatchRadiusM = 100;
    public const double ElevationToleranceM = 25;

    // FlagUnassigned (not Skip): an unassigned-region candidate is still worth seeing in a preview
    // and still gets its GeoFeature applied - GeoFeatureSyncApplyService just skips Peak promotion
    // for it, since Peak.RegionID is non-nullable.
    private static readonly IReadOnlyList<ISyncFilterConfig> DefaultFilters =
    [
        new AssignRegionFilter.Config(),
        new MatchExistingFilter.Config(MatchRadiusM),
        new ClassifyFilter.Config(ElevationToleranceM),
        new ApplyMissingDataPolicyFilter.Config(MissingFieldPolicy.ImportWithWarning),
        new ApplyUnassignedRegionPolicyFilter.Config(UnassignedRegionPolicy.FlagUnassigned),
    ];

    public static Task<Result<GeoFeatureSyncChain>> RunChainAsync(
        List<ImportedGeoFeature> imported,
        IGeoFeatureMatchSource matchSource,
        IRegionMatchSource regionSource
    )
    {
        var candidates = imported
            .Select(feature => new GeoFeatureSyncCandidate(feature))
            .ToList();
        var chain = new GeoFeatureSyncChain(candidates, matchSource, regionSource);

        return FilterChain.RunAsync(chain, DefaultFilters, steps: null);
    }
}
