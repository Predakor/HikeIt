using Api.Commons.Extentions;
using Application.Commons.Options;
using Application.GeoFeatures.Sync;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Api.Endpoints;

public static class GeoFeatureSyncEndpoints
{
    public static RouteGroupBuilder MapGeoFeatureSyncEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("api/admin/geo-features/sync");

        group
            .MapPost("/webhook", Webhook)
            .Produces<GeoFeatureSyncWebhookDto.Response>();

        return group;
    }

    // Called by the extraction job (GitHub Actions), not a logged-in admin, so this checks a shared
    // secret header instead of the usual Admin role policy.
    private static Task<IResult> Webhook(
        GeoFeatureSyncWebhookDto.Request request,
        [FromHeader(Name = "X-Webhook-Secret")] string? secret,
        IGeoFeatureSyncStorage storage,
        IOptions<GeoFeatureSyncOptions> options,
        CancellationToken cancellationToken
    )
    {
        if (!secret.MatchesSecret(options.Value.WebhookSecret))
        {
            return Task.FromResult(
                Result<GeoFeatureSyncWebhookDto.Response>
                    .Failure(Errors.NotAuthorized())
                    .ToApiResult()
            );
        }

        return storage
            .ReadAsync(request.Country, cancellationToken)
            .MapAsync(features => new GeoFeatureSyncWebhookDto.Response(request.Country, features.Count))
            .ToApiResultAsync();
    }
}
