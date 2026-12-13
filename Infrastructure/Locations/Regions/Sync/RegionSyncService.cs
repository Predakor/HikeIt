using Application.GeoFeatures.Sync;
using Application.Locations.Regions.Sync;
using Domain.GeoFeatures.Sync;
using Domain.Locations.Regions;
using Infrastructure.Commons.Databases;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Locations.Regions.Sync;

internal sealed class RegionSyncService(TripDbContext context, IGeoFeatureSyncStorage storage) : IRegionSyncService
{
    public Task<Result<List<Region>>> ApplyAsync(string country, CancellationToken cancellationToken)
    {
        return storage
            .ReadBoundariesAsync(country, cancellationToken)
            .BindAsync(ApplyBoundariesAsync);
    }

    // Links by exact Name match; a boundary whose name doesn't already match a Region creates one.
    private async Task<Result<List<Region>>> ApplyBoundariesAsync(List<ImportedGeoBoundary> boundaries)
    {
        var applied = new List<Region>();
        var mountainRegionList = boundaries.Where(boundary => boundary.IsLikelyMountainRegion is true);

        foreach (var boundary in mountainRegionList)
        {
            var region = await context.Regions.FirstOrDefaultAsync(r => r.Name == boundary.Name);

            if (region is null)
            {
                region = new Region { Name = boundary.Name };
                context.Regions.Add(region);
            }

            region.AssignBoundary(boundary.Geometry);
            applied.Add(region);
        }

        await context.SaveChangesAsync();

        return applied;
    }
}
