namespace Application.GeoFeatures.Sync.Dtos;

public static class GeoFeatureSyncWebhookDto
{
    // BlobUrl is carried for context/logging; the reader locates the blob by country convention, not this URL.
    public sealed record Request(string Country, string? BlobUrl);

    public sealed record Response(string Country, int FeatureCount);
}
