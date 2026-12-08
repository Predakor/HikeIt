using Domain.Common.Geography.ValueObjects;

namespace Domain.GeoFeatures.Sync;

// Name/ElevationM stay nullable: that's how a row missing required OSM tags surfaces to ApplyMissingDataPolicyFilter.
public sealed record ImportedGeoFeature(
    GeoFeatureKind Kind,
    string ExternalId,
    double Lat,
    double Lon,
    string? Name,
    double? ElevationM
) : IGeoPoint
{
    public double Ele => ElevationM ?? double.NaN;
}
