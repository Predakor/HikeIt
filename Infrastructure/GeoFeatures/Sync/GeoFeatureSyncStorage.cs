using Application.Commons.Options;
using Application.GeoFeatures.Sync;
using Azure.Storage;
using Azure.Storage.Blobs;
using Core.Serialization;
using Domain.GeoFeatures.Sync;
using Microsoft.Extensions.Options;

namespace Infrastructure.GeoFeatures.Sync;

internal sealed class GeoFeatureSyncStorage : IGeoFeatureSyncStorage
{
    private const string ContainerName = "geo-features";

    private readonly BlobContainerClient _container;

    public GeoFeatureSyncStorage(IOptions<StorageOptions> storageOptions)
    {
        var options = storageOptions.Value;
        var credentials = new StorageSharedKeyCredential(options.Account, options.Key);
        var blobClient = new BlobServiceClient(
            new Uri($"https://{options.Account}.blob.core.windows.net"),
            credentials
        );

        _container = blobClient.GetBlobContainerClient(ContainerName);
    }

    public async Task<Result<List<ImportedGeoFeature>>> ReadAsync(string country, CancellationToken cancellationToken)
    {
        var blob = _container.GetBlobClient($"{country}/latest.json");

        if (!await blob.ExistsAsync(cancellationToken))
        {
            return Errors.NotFound("geo-feature sync blob", country);
        }

        var download = await blob.DownloadContentAsync(cancellationToken);
        var content = download.Value.Content.ToString();

        var features = content.FromJson<List<ImportedGeoFeature>>();

        if (features is null)
        {
            return Errors.ParsingError<List<ImportedGeoFeature>>($"geo-feature sync blob for {country}");
        }

        return features;
    }
}
