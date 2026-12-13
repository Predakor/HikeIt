namespace Application.GeoFeatures.Sync.Dtos;

public static class GeoFeatureSyncApplyDto
{
    public sealed record Response(
        string Country,
        int FeaturesCreated,
        int FeaturesUpdated,
        int PeaksPromoted,
        List<string> SkippedExternalIds
    );
}
