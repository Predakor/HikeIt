using Domain.Common.Geography.ValueObjects;

namespace Domain.Trips.Analytics.Shared;

public static class GpxPointConversions
{
    public static GpxPoint ToGpxPoint(this MutableGpxPoint p) => new(p.Lat, p.Lon, p.Ele, p.Time);

    public static MutableGpxPoint ToMutable(this GpxPoint p) => new(p.Lat, p.Lon, p.Ele, p.Time);
}
