using Domain.Peaks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Locations.Peaks;

internal class PeakConfiguration : IEntityTypeConfiguration<Peak>
{
    public void Configure(EntityTypeBuilder<Peak> builder)
    {
        builder
            .HasOne(p => p.Region)
            .WithMany(r => r.Peaks)
            .HasForeignKey(p => p.RegionID);
        builder
            .HasOne(p => p.GeoFeature)
            .WithMany()
            .HasForeignKey(p => p.GeoFeatureId);
        builder
            .Navigation(p => p.GeoFeature)
            .AutoInclude();
        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}
