using System.Text.Json.Serialization;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO.Converters;

namespace Domain.GeoFeatures.Sync;

// IsLikelyMountainRegion is the Claude suggestion from extract.py; null means no AI check ran.
public sealed record ImportedGeoBoundary(
    string ExternalId,
    string Name,
    [property: JsonConverter(typeof(GeoJsonConverterFactory))] Geometry Geometry,
    bool? IsLikelyMountainRegion
);
