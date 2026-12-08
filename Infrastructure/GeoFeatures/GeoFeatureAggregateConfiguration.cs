using Microsoft.EntityFrameworkCore;

namespace Infrastructure.GeoFeatures;

internal static class GeoFeatureAggregateConfiguration
{
    public static ModelBuilder Apply(ModelBuilder builder)
    {
        return builder.ApplyConfiguration(new GeoFeatureConfiguration());
    }
}
