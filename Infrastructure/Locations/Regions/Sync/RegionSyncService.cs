using Application.GeoFeatures.Sync;
using Application.Locations.Regions.Sync;
using Application.Locations.Regions.Sync.Dtos;
using Domain.GeoFeatures.Sync;
using Domain.Locations.Regions;
using Infrastructure.Commons.Databases;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Locations.Regions.Sync;

internal sealed class RegionSyncService(TripDbContext context, IGeoFeatureSyncStorage storage) : IRegionSyncService
{
    private static IEnumerable<ImportedGeoBoundary> MountainRegionCandidates(List<ImportedGeoBoundary> boundaries)
    {
        return boundaries.Where(boundary => boundary.IsLikelyMountainRegion is true);
    }

    public Task<Result<RegionSyncPreviewDto.Response>> PreviewAsync(string country, CancellationToken cancellationToken)
    {
        return storage
            .ReadBoundariesAsync(country, cancellationToken)
            .MapAsync(boundaries => BuildPreviewAsync(country, boundaries, cancellationToken));
    }

    public Task<Result<List<Region>>> ApplyAsync(string country, CancellationToken cancellationToken)
    {
        return storage
            .ReadBoundariesAsync(country, cancellationToken)
            .BindAsync(boundaries => ApplyBoundariesAsync(boundaries, cancellationToken));
    }

    private async Task<RegionSyncPreviewDto.Response> BuildPreviewAsync(
        string country,
        List<ImportedGeoBoundary> boundaries,
        CancellationToken cancellationToken
    )
    {
        var candidates = new List<RegionSyncPreviewDto.Candidate>();

        foreach (var boundary in MountainRegionCandidates(boundaries))
        {
            var existing = await context
                .Regions.AsNoTracking()
                .FirstOrDefaultAsync(r => r.Name == boundary.Name, cancellationToken);

            candidates.Add(
                new RegionSyncPreviewDto.Candidate(
                    boundary.Name,
                    existing?.Id,
                    existing is null,
                    boundary.IsLikelyMountainRegion
                )
            );
        }

        return new RegionSyncPreviewDto.Response(country, candidates);
    }

    // Links by exact Name match; a boundary whose name doesn't already match a Region creates one.
    private async Task<Result<List<Region>>> ApplyBoundariesAsync(
        List<ImportedGeoBoundary> boundaries,
        CancellationToken cancellationToken
    )
    {
        var applied = new List<Region>();

        foreach (var boundary in MountainRegionCandidates(boundaries))
        {
            var region = await context
                .Regions.Where(r => r.Name == boundary.Name)
                .FirstOrDefaultAsync(cancellationToken);

            if (region is null)
            {
                region = new Region { Name = boundary.Name };
                context.Regions.Add(region);
            }

            region.AssignBoundary(boundary.Geometry);
            applied.Add(region);
        }

        await context.SaveChangesAsync(CancellationToken.None);

        return applied;
    }
}
