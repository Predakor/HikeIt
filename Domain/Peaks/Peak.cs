using Domain.Common.AggregateRoot;
using Domain.Common.Geography.ValueObjects;
using Domain.GeoFeatures;
using Domain.Locations.Regions;

namespace Domain.Peaks;

public class Peak : AggregateRoot<int, Peak>, IGeoPoint
{
    public int RegionID { get; set; }

    //navigation prop
    public Region Region { get; set; } = default!;

    public int GeoFeatureId { get; set; }

    public GeoFeature GeoFeature { get; set; } = default!;

    public double Lat => GeoFeature.Lat;
    public double Lon => GeoFeature.Lon;
    public double Ele => GeoFeature.Ele;

    protected Peak() { }

    public static Peak Create(GeoFeature geoFeature, int regionId)
    {
        return new Peak()
        {
            Id = default,
            GeoFeature = geoFeature,
            RegionID = regionId,
        };
    }

    public Peak UpdateRegion(int regionID)
    {
        if (regionID != RegionID)
        {
            RegionID = regionID;
            //emit region change event so region progression can update
        }

        return this;
    }
}
