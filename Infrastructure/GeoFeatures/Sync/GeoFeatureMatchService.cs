using Domain.Common.Geography.Factories;
using Domain.Common.Geography.ValueObjects;
using Domain.GeoFeatures;
using Domain.GeoFeatures.Sync;
using Infrastructure.Commons.Databases;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.GeoFeatures.Sync;

internal sealed class GeoFeatureMatchService(TripDbContext context) : IGeoFeatureMatchSource, IService
{
    public async Task<GeoFeature?> FindNearest(IGeoPoint point, double radiusM)
    {
        var location = GeoFactory.CreatePoint(point.Lon, point.Lat);

        return await context
            .GeoFeatures.AsNoTracking()
            .Where(feature => feature.Location.IsWithinDistance(location, radiusM))
            .OrderBy(feature => feature.Location.Distance(location))
            .FirstOrDefaultAsync();
    }
}
