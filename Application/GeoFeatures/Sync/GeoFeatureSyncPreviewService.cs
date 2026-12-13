using Application.GeoFeatures.Sync.Dtos;
using Domain.GeoFeatures.Sync;

namespace Application.GeoFeatures.Sync;

public interface IGeoFeatureSyncPreviewService : IService
{
    Task<Result<GeoFeatureSyncPreviewDto.Response>> PreviewAsync(string country, CancellationToken cancellationToken);
}

/// <summary>Live diff only: nothing is written to the database, mirroring the #43 pipeline-bench pattern.</summary>
public sealed class GeoFeatureSyncPreviewService(
    IGeoFeatureSyncStorage storage,
    IGeoFeatureMatchSource matchSource,
    IRegionMatchSource regionSource
) : IGeoFeatureSyncPreviewService
{
    public Task<Result<GeoFeatureSyncPreviewDto.Response>> PreviewAsync(
        string country,
        CancellationToken cancellationToken
    )
    {
        return storage
            .ReadAsync(country, cancellationToken)
            .BindAsync(imported => RunAsync(country, imported));
    }

    private Task<Result<GeoFeatureSyncPreviewDto.Response>> RunAsync(string country, List<ImportedGeoFeature> imported)
    {
        return GeoFeatureSyncDefaults
            .RunChainAsync(imported, matchSource, regionSource)
            .MapAsync(finished => GeoFeatureSyncPreviewDto.ToResponse(country, finished.Candidates));
    }
}
