using Application.Trips.Analytics.Pipeline.Runners;
using Domain.Common.Abstractions;
using Domain.GeoFeatures.Sync;
using Domain.GeoFeatures.Sync.Filters;

namespace Application.GeoFeatures.Sync;

public interface IGeoFeatureSyncPreviewService : IService
{
    Task<Result<GeoFeatureSyncPreviewDto.Response>> PreviewAsync(string country, CancellationToken cancellationToken);
}

// Live diff only: nothing is written to the database, mirroring the #43 pipeline-bench pattern.
public sealed class GeoFeatureSyncPreviewService(IGeoFeatureSyncStorage storage, IGeoFeatureMatchSource matchSource)
    : IGeoFeatureSyncPreviewService
{
    // FlagUnassigned (not Skip) because AssignRegionFilter is still a stub; ImportWithWarning so
    // incomplete rows stay visible to the admin instead of silently disappearing from the diff.
    private static readonly IReadOnlyList<ISyncFilterConfig> DefaultFilters =
    [
        new AssignRegionFilter.Config(),
        new MatchExistingFilter.Config(GeoFeatureSyncDefaults.MatchRadiusM),
        new ClassifyFilter.Config(GeoFeatureSyncDefaults.ElevationToleranceM),
        new ApplyMissingDataPolicyFilter.Config(MissingFieldPolicy.ImportWithWarning),
        new ApplyUnassignedRegionPolicyFilter.Config(UnassignedRegionPolicy.FlagUnassigned),
    ];

    public Task<Result<GeoFeatureSyncPreviewDto.Response>> PreviewAsync(
        string country,
        CancellationToken cancellationToken
    )
    {
        return storage
            .ReadAsync(country, cancellationToken)
            .BindAsync(imported => RunAsync(country, imported));
    }

    private async Task<Result<GeoFeatureSyncPreviewDto.Response>> RunAsync(
        string country,
        List<ImportedGeoFeature> imported
    )
    {
        var candidates = imported
            .Select(feature => new GeoFeatureSyncCandidate(feature))
            .ToList();
        var chain = new GeoFeatureSyncChain(candidates, matchSource);

        var result = await FilterChain.RunAsync(chain, DefaultFilters, steps: null);

        return result.Map(finished => GeoFeatureSyncPreviewDto.ToResponse(country, finished.Candidates));
    }
}
