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
    private const string BlobSuffix = "/latest.json";
    private const string BoundaryBlobSuffix = "/boundaries.json";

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

    public async Task<Result<List<string>>> ListCountriesAsync(CancellationToken cancellationToken)
    {
        // Listing (unlike a single blob's ExistsAsync) throws if the container itself doesn't exist
        // yet, which is the expected state before the first sync run.
        if (!await _container.ExistsAsync(cancellationToken))
        {
            return new List<string>();
        }

        var countries = new List<string>();

        await foreach (var blob in _container.GetBlobsAsync(cancellationToken: cancellationToken))
        {
            if (blob.Name.EndsWith(BlobSuffix, StringComparison.Ordinal))
            {
                countries.Add(blob.Name[..^BlobSuffix.Length]);
            }
        }

        return countries;
    }

    public async Task<Result<List<ImportedGeoFeature>>> ReadAsync(string country, CancellationToken cancellationToken)
    {
        var blob = _container.GetBlobClient($"{country}{BlobSuffix}");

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

    public async Task<Result<List<ImportedGeoBoundary>>> ReadBoundariesAsync(
        string country,
        CancellationToken cancellationToken
    )
    {
        var blob = _container.GetBlobClient($"{country}{BoundaryBlobSuffix}");

        if (!await blob.ExistsAsync(cancellationToken))
        {
            return Errors.NotFound("geo-feature boundary sync blob", country);
        }

        var download = await blob.DownloadContentAsync(cancellationToken);
        var content = download.Value.Content.ToString();

        var boundaries = content.FromJson<List<ImportedGeoBoundary>>();

        if (boundaries is null)
        {
            return Errors.ParsingError<List<ImportedGeoBoundary>>($"geo-feature boundary sync blob for {country}");
        }

        return boundaries;
    }
}
