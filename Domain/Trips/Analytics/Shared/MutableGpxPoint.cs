using Domain.Common.Geography.ValueObjects;

namespace Domain.Trips.Analytics.Shared;

public sealed class MutableGpxPoint(double lat, double lon, double ele, DateTime? time = null) : IGeoPoint
{
    public double Lat { get; set; } = lat;
    public double Lon { get; set; } = lon;
    public double Ele { get; set; } = ele;
    public DateTime? Time { get; set; } = time;

    /// <summary>Pinned points (e.g. local maxima) must survive point-removing filters such as SimplifyFilter.</summary>
    public bool Pinned { get; set; }
}
