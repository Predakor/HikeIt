using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using Domain.Common.Abstractions;
using Domain.Peaks;
using NetTopologySuite.Geometries;

namespace Domain.Locations.Regions;

public class Region : IEntity<int>
{
    public int Id { get; set; }

    [Required]
    [MinLength(3, ErrorMessage = "region name to short")]
    [MaxLength(255, ErrorMessage = "region name to long")]
    public required string Name { get; set; }

    // From a synced OSM boundary (national park / protected landscape); null for Regions without one.
    public Geometry? Boundary { get; set; }

    public Collection<Peak> Peaks { get; init; } = [];

    public Region AssignBoundary(Geometry boundary)
    {
        Boundary = boundary;
        return this;
    }
}
