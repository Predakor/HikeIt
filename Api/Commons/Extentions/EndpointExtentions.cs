namespace Api.Commons.Extentions;

internal static class EndpointExtentions
{
    public static TBuilder RequireAdmin<TBuilder>(this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder
    {
        builder.RequireAuthorization(policy => policy.RequireRole("Admin"));
        return builder;
    }

    // For caller-to-caller auth (CI jobs, webhooks) that isn't a logged-in user, so RequireAdmin doesn't fit.
    public static RouteHandlerBuilder RequireSecretHeader(
        this RouteHandlerBuilder builder,
        string headerName,
        Func<IServiceProvider, string?> getExpectedSecret
    )
    {
        return builder.AddEndpointFilter(
            async (context, next) =>
            {
                var expected = getExpectedSecret(context.HttpContext.RequestServices);
                var provided = context.HttpContext.Request.Headers[headerName].FirstOrDefault();

                return provided.MatchesSecret(expected)
                    ? await next(context)
                    : Results.Unauthorized();
            }
        );
    }
}
