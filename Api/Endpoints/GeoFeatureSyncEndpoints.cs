using Api.Commons.Extentions;
using Application.Commons.Options;
using Application.GeoFeatures.Sync;
using Application.Locations.Regions.Sync;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Api.Endpoints;

public static class GeoFeatureSyncEndpoints
{
    public static RouteGroupBuilder MapGeoFeatureSyncEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("api/geo-features/sync");

        group
            .MapPost("/webhook", Webhook)
            .RequireSecretHeader(
                "X-Webhook-Secret",
                services => services.GetRequiredService<IOptions<GeoFeatureSyncOptions>>().Value.WebhookSecret
            )
            .Produces<GeoFeatureSyncWebhookDto.Response>();

        group
            .MapGet("/countries", ListCountries)
            .RequireAdmin()
            .Produces<List<string>>();

        group
            .MapGet("/locations/preview", PreviewLocationChanges)
            .RequireAdmin()
            .Produces<GeoFeatureSyncPreviewDto.Response>();

        // Needs a real point-in-polygon AssignRegionFilter plus GeoFeature/Peak persistence first.
        group
            .MapPost("/locations/apply", ApplyLocationChanges)
            .RequireAdmin()
            .Produces(StatusCodes.Status501NotImplemented);

        group
            .MapGet("/regions/preview", PreviewRegionChanges)
            .RequireAdmin()
            .Produces<RegionSyncPreviewDto.Response>();

        group
            .MapPost("/regions/apply", ApplyRegionChanges)
            .RequireAdmin()
            .Produces<int>();

        return group;
    }

    private static Task<IResult> PreviewLocationChanges(
        [FromQuery] string country,
        IGeoFeatureSyncPreviewService preview,
        CancellationToken cancellationToken
    )
    {
        return preview
            .PreviewAsync(country, cancellationToken)
            .ToApiResultAsync();
    }

    private static Task<IResult> ApplyLocationChanges() =>
        Task.FromResult<IResult>(Results.StatusCode(StatusCodes.Status501NotImplemented));

    private static Task<IResult> ListCountries(IGeoFeatureSyncStorage storage, CancellationToken cancellationToken)
    {
        return storage
            .ListCountriesAsync(cancellationToken)
            .ToApiResultAsync();
    }

    private static Task<IResult> PreviewRegionChanges(
        IRegionSyncService regionService,
        [FromQuery] string country,
        CancellationToken cancellationToken
    )
    {
        return regionService
            .PreviewAsync(country, cancellationToken)
            .ToApiResultAsync();
    }

    // Returns the applied count, not the full Region rows - their Boundary geometry can be large.
    private static Task<IResult> ApplyRegionChanges(
        IRegionSyncService regionService,
        [FromQuery] string country,
        CancellationToken cancellationToken
    )
    {
        return regionService
            .ApplyAsync(country, cancellationToken)
            .MapAsync(regions => regions.Count)
            .ToApiResultAsync();
    }

    private static Task<IResult> Webhook(
        GeoFeatureSyncWebhookDto.Request request,
        IGeoFeatureSyncStorage storage,
        CancellationToken cancellationToken
    )
    {
        return storage
            .ReadAsync(request.Country, cancellationToken)
            .MapAsync(features => new GeoFeatureSyncWebhookDto.Response(request.Country, features.Count))
            .ToApiResultAsync();
    }
}
