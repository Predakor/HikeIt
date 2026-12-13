using Application.GeoFeatures.Sync.Dtos;

namespace Application.GeoFeatures.Sync;

/// <summary>Persists New/Changed sync candidates: always a GeoFeature, plus a Peak when a Region was resolved.</summary>
public interface IGeoFeatureSyncApplyService : IService
{
    Task<Result<GeoFeatureSyncApplyDto.Response>> ApplyAsync(string country, CancellationToken cancellationToken);
}
