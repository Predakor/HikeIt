namespace Application.Commons.Options;

public class GeoFeatureSyncOptions
{
    public const string Path = "GeoFeatureSync";

    public string WebhookSecret { get; set; } = string.Empty;
}
