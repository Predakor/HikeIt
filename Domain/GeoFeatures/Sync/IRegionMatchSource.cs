using Domain.Common.Geography.ValueObjects;
using Domain.Locations.Regions;

namespace Domain.GeoFeatures.Sync;

public interface IRegionMatchSource
{
    Task<Region?> FindContaining(IGeoPoint point);
}
