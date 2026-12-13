using System.Diagnostics;
using Application.GeoFeatures.Sync;
using Application.GeoFeatures.Sync.Dtos;
using Domain.Common.Sync;
using Domain.GeoFeatures;
using Domain.GeoFeatures.Sync;
using Domain.Peaks;
using Infrastructure.Commons.Databases;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.GeoFeatures.Sync;

internal sealed class GeoFeatureSyncApplyService(
    TripDbContext context,
    IGeoFeatureSyncStorage storage,
    IGeoFeatureMatchSource matchSource,
    IRegionMatchSource regionSource
) : IGeoFeatureSyncApplyService
{
    public Task<Result<GeoFeatureSyncApplyDto.Response>> ApplyAsync(string country, CancellationToken cancellationToken)
    {
        return storage
            .ReadAsync(country, cancellationToken)
            .BindAsync(imported => RunAsync(country, imported, cancellationToken));
    }

    private async Task<Result<GeoFeatureSyncApplyDto.Response>> RunAsync(
        string country,
        List<ImportedGeoFeature> imported,
        CancellationToken cancellationToken
    )
    {
        var chainResult = await GeoFeatureSyncDefaults.RunChainAsync(imported, matchSource, regionSource);

        return await chainResult
            .MapAsync(chain => ApplyCandidatesAsync(chain.Candidates, cancellationToken))
            .MapAsync(stats => new GeoFeatureSyncApplyDto.Response(
                country,
                stats.Count(GeoFeatureApplyOutcome.Created),
                stats.Count(GeoFeatureApplyOutcome.Updated),
                stats.Count(GeoFeatureApplyOutcome.Promoted),
                stats
                    .Items(GeoFeatureApplyOutcome.Skipped)
                    .Select(candidate => candidate.Imported.ExternalId)
                    .ToList()
            ));
    }

    private async Task<SyncStats<GeoFeatureApplyOutcome, GeoFeatureSyncCandidate>> ApplyCandidatesAsync(
        IList<GeoFeatureSyncCandidate> candidates,
        CancellationToken cancellationToken
    )
    {
        var applier = new Applier(context);
        var stats = new SyncStats<GeoFeatureApplyOutcome, GeoFeatureSyncCandidate>();

        foreach (var candidate in candidates)
        {
            var action = Applier.Decide(candidate);
            var outcome = await applier.Apply(action, candidate, cancellationToken);
            stats.Record(outcome, candidate);
        }

        await context.SaveChangesAsync(cancellationToken);

        return stats;
    }

    private sealed class Applier(TripDbContext context)
    {
        public enum ApplyAction
        {
            Skip,
            Create,
            CreateAndPromote,
            Update,
            UpdateAndPromote,

            // Unchanged feature, but its Region resolved for the first time since last sync.
            Promote,
        }

        public static ApplyAction Decide(GeoFeatureSyncCandidate candidate)
        {
            if (candidate.HasMissingDataWarning)
            {
                return ApplyAction.Skip;
            }

            var isPeakWithRegion = candidate.Imported.Kind is GeoFeatureKind.Peak && candidate.RegionId is not null;

            return (candidate.Status, isPeakWithRegion) switch
            {
                (SyncStatus.New, true) => ApplyAction.CreateAndPromote,
                (SyncStatus.New, false) => ApplyAction.Create,
                (SyncStatus.Changed, true) => ApplyAction.UpdateAndPromote,
                (SyncStatus.Changed, false) => ApplyAction.Update,
                (_, true) => ApplyAction.Promote,
                (_, false) => ApplyAction.Skip,
            };
        }

        private static GeoFeatureApplyOutcome UpdateFeature(GeoFeatureSyncCandidate candidate)
        {
            candidate
                .MatchedFeature!.Rename(candidate.Imported.Name!)
                .Relocate(candidate.Imported)
                .UpdateElevation((int)candidate.Imported.ElevationM!.Value);

            return GeoFeatureApplyOutcome.Updated;
        }

        public async Task<GeoFeatureApplyOutcome> Apply(
            ApplyAction action,
            GeoFeatureSyncCandidate candidate,
            CancellationToken cancellationToken
        )
        {
            return action switch
            {
                ApplyAction.Skip => GeoFeatureApplyOutcome.Skipped,
                ApplyAction.Create => Create(candidate),
                ApplyAction.CreateAndPromote => await CreateAndPromote(candidate, cancellationToken),
                ApplyAction.Update => UpdateFeature(candidate),
                ApplyAction.UpdateAndPromote => await UpdateAndPromote(candidate, cancellationToken),
                ApplyAction.Promote => await Promote(candidate, cancellationToken),
                _ => throw new UnreachableException($"Unhandled {nameof(ApplyAction)}"),
            };
        }

        private GeoFeatureApplyOutcome Create(GeoFeatureSyncCandidate candidate)
        {
            CreateFeature(candidate);
            return GeoFeatureApplyOutcome.Created;
        }

        private async Task<GeoFeatureApplyOutcome> CreateAndPromote(
            GeoFeatureSyncCandidate candidate,
            CancellationToken cancellationToken
        )
        {
            var geoFeature = CreateFeature(candidate);
            await PromotePeakAsync(geoFeature, isNewFeature: true, candidate.RegionId!.Value, cancellationToken);

            return GeoFeatureApplyOutcome.Promoted;
        }

        private async Task<GeoFeatureApplyOutcome> UpdateAndPromote(
            GeoFeatureSyncCandidate candidate,
            CancellationToken cancellationToken
        )
        {
            UpdateFeature(candidate);
            await PromotePeakAsync(
                candidate.MatchedFeature!,
                isNewFeature: false,
                candidate.RegionId!.Value,
                cancellationToken
            );

            return GeoFeatureApplyOutcome.Promoted;
        }

        private async Task<GeoFeatureApplyOutcome> Promote(
            GeoFeatureSyncCandidate candidate,
            CancellationToken cancellationToken
        )
        {
            await PromotePeakAsync(
                candidate.MatchedFeature!,
                isNewFeature: false,
                candidate.RegionId!.Value,
                cancellationToken
            );

            return GeoFeatureApplyOutcome.Promoted;
        }

        private GeoFeature CreateFeature(GeoFeatureSyncCandidate candidate)
        {
            var geoFeature = GeoFeature.Create(
                candidate.Imported.Kind,
                candidate.Imported.Name!,
                candidate.Imported,
                candidate.Imported.ExternalId
            );
            context.GeoFeatures.Add(geoFeature);

            return geoFeature;
        }

        private async Task PromotePeakAsync(
            GeoFeature geoFeature,
            bool isNewFeature,
            int regionId,
            CancellationToken cancellationToken
        )
        {
            var existingPeak = isNewFeature
                ? null
                : await context.Peaks.FirstOrDefaultAsync(
                    peak => peak.GeoFeatureId == geoFeature.Id,
                    cancellationToken
                );

            if (existingPeak is null)
            {
                CreatePeak(geoFeature, regionId);
            }
            else
            {
                existingPeak.UpdateRegion(regionId);
            }
        }

        private void CreatePeak(GeoFeature geoFeature, int regionId)
        {
            context.Peaks.Add(Peak.Create(geoFeature, regionId));
        }
    }
}
