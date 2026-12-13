using System.Text.Json.Serialization;
using Core.Serialization;
using Domain.Common.AggregateRoot;
using Domain.Common.Geography.Factories;
using Domain.Common.Geography.ValueObjects;
using NetTopologySuite.Geometries;

namespace Domain.GeoFeatures;

[JsonConverter(typeof(CamelCaseEnumConverter<GeoFeatureKind>))]
public enum GeoFeatureKind
{
    Peak,
    Hut,
}

public sealed class GeoFeature : AggregateRoot<int, GeoFeature>, IGeoPoint
{
    public GeoFeatureKind Kind { get; private set; }
    public string Name { get; private set; }
    public Point Location { get; private set; }
    public int ElevationM { get; private set; }
    public string? ExternalId { get; private set; }

    public double Lat => Location.Y;
    public double Lon => Location.X;
    public double Ele => ElevationM;

    protected GeoFeature() { } // ef only

    public static GeoFeature Create(GeoFeatureKind kind, string name, IGeoPoint point, string? externalId = null)
    {
        return new GeoFeature
        {
            Id = default,
            Kind = kind,
            Name = name,
            Location = GeoFactory.CreatePoint(point.Lon, point.Lat),
            ElevationM = (int)point.Ele,
            ExternalId = externalId,
        };
    }

    public static GeoFeature CreatePeak(string name, IGeoPoint point, string? externalId = null)
    {
        return Create(GeoFeatureKind.Peak, name, point, externalId);
    }

    public static GeoFeature CreateHut(string name, IGeoPoint point, string? externalId = null)
    {
        return Create(GeoFeatureKind.Hut, name, point, externalId);
    }

    public GeoFeature Rename(string name)
    {
        Name = name;
        return this;
    }

    public GeoFeature Relocate(IGeoPoint point)
    {
        Location = GeoFactory.CreatePoint(point.Lon, point.Lat);
        return this;
    }

    public GeoFeature UpdateElevation(int elevationM)
    {
        ElevationM = elevationM;
        return this;
    }

    public GeoFeature AttachExternalId(string externalId)
    {
        ExternalId = externalId;
        return this;
    }
}
