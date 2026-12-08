using Domain.GeoFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.GeoFeatures;

internal class GeoFeatureConfiguration : IEntityTypeConfiguration<GeoFeature>
{
    public void Configure(EntityTypeBuilder<GeoFeature> builder)
    {
        builder
            .Property(e => e.Location)
            .HasColumnType("geography (Point, 4326)");
        builder
            .HasIndex(e => e.Location)
            .HasMethod("gist");

        // Stored by name, so renumbering or reordering the enum can never repoint existing rows.
        builder
            .Property(e => e.Kind)
            .HasConversion<string>()
            .HasMaxLength(64);

        builder
            .Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder
            .HasIndex(e => e.ExternalId)
            .IsUnique();

        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}
