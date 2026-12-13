using Domain.GeoFeatures;
using Domain.GeoFeatures.Sync;

namespace Application.GeoFeatures.Sync.Dtos;

public static class GeoFeatureSyncPreviewDto
{
    public sealed record Candidate(
        GeoFeatureKind Kind,
        string ExternalId,
        double Lat,
        double Lon,
        string? Name,
        double? ElevationM,
        SyncStatus? Status,
        bool HasMissingDataWarning,
        bool IsUnassignedRegionFlagged,
        int? MatchedFeatureId
    );

    public sealed record Response(string Country, IReadOnlyList<Candidate> Candidates);

    public static Response ToResponse(string country, IEnumerable<GeoFeatureSyncCandidate> candidates)
    {
        return new Response(
            country,
            candidates
                .Select(ToCandidate)
                .ToList()
        );
    }

    private static Candidate ToCandidate(GeoFeatureSyncCandidate candidate)
    {
        var imported = candidate.Imported;

        return new Candidate(
            imported.Kind,
            imported.ExternalId,
            imported.Lat,
            imported.Lon,
            imported.Name,
            imported.ElevationM,
            candidate.Status,
            candidate.HasMissingDataWarning,
            candidate.IsUnassignedRegionFlagged,
            candidate.MatchedFeature?.Id
        );
    }
}
