using Domain.GeoFeatures.Sync;

namespace Application.GeoFeatures.Sync;

/// <summary>Reads the sync blob a run uploaded for a given country.</summary>
public interface IGeoFeatureSyncStorage : IScopedStorage
{
    Task<Result<List<ImportedGeoFeature>>> ReadAsync(string country, CancellationToken cancellationToken);

    Task<Result<List<ImportedGeoBoundary>>> ReadBoundariesAsync(string country, CancellationToken cancellationToken);

    Task<Result<List<string>>> ListCountriesAsync(CancellationToken cancellationToken);
}
