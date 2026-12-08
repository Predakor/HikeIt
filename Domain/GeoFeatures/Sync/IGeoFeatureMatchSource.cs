using Domain.Common.Geography.ValueObjects;

namespace Domain.GeoFeatures.Sync;

public interface IGeoFeatureMatchSource
{
    Task<GeoFeature?> FindNearest(IGeoPoint point, double radiusM);
}
