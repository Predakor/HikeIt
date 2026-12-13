using Domain.Common.Geography.Factories;
using Domain.Common.Geography.ValueObjects;
using Domain.GeoFeatures.Sync;
using Domain.Locations.Regions;
using Infrastructure.Commons.Databases;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Locations.Regions.Sync;

internal sealed class RegionMatchService(TripDbContext context) : IRegionMatchSource, IService
{
    public async Task<Region?> FindContaining(IGeoPoint point)
    {
        var location = GeoFactory.CreatePoint(point.Lon, point.Lat);

        return await context
            .Regions.AsNoTracking()
            .Where(region => region.Boundary != null)
            .Where(region => region.Boundary!.Contains(location))
            .FirstOrDefaultAsync();
    }
}
