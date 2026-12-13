using Application.Locations.Regions.Sync.Dtos;
using Domain.Locations.Regions;

namespace Application.Locations.Regions.Sync;

/// <summary>Applies synced OSM boundary candidates to Regions: links an existing Region by name or creates a new one.</summary>
public interface IRegionSyncService : IService
{
    // Live diff only: nothing is written to the database, mirroring GeoFeatureSyncPreviewService.
    Task<Result<RegionSyncPreviewDto.Response>> PreviewAsync(string country, CancellationToken cancellationToken);

    Task<Result<List<Region>>> ApplyAsync(string country, CancellationToken cancellationToken);
}
