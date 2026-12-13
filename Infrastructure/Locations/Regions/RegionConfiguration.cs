using Domain.Locations.Regions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Locations.Regions;

internal class RegionConfiguration : IEntityTypeConfiguration<Region>
{
    public void Configure(EntityTypeBuilder<Region> builder)
    {
        builder
            .Property(e => e.Boundary)
            .HasColumnType("geometry (Geometry, 4326)");
        builder
            .HasIndex(e => e.Boundary)
            .HasMethod("gist");
    }
}
