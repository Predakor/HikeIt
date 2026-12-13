namespace Application.Locations.Regions.Sync.Dtos;

public static class RegionSyncPreviewDto
{
    public sealed record Candidate(string Name, int? ExistingRegionId, bool WillCreate, bool? IsLikelyMountainRegion);

    public sealed record Response(string Country, List<Candidate> Candidates);
}
