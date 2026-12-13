using Domain.Common.Geography.ValueObjects;
using Domain.GeoFeatures;
using Domain.GeoFeatures.Sync;
using Domain.GeoFeatures.Sync.Filters;
using Domain.Locations.Regions;

namespace Domain.Tests.Pipeline;

public class GeoFeatureSyncFilterTests
{
    private static ImportedGeoFeature Imported(
        double lat,
        double lon,
        string? name = "Peak",
        double? elevationM = 1000,
        string externalId = "node/1"
    ) => new(GeoFeatureKind.Peak, externalId, lat, lon, name, elevationM);

    private static GeoFeatureSyncCandidate Candidate(ImportedGeoFeature imported) => new(imported);

    private static GeoFeatureSyncChain Chain(
        IList<GeoFeatureSyncCandidate> candidates,
        IGeoFeatureMatchSource? matchSource = null,
        IRegionMatchSource? regionSource = null
    ) => new(candidates, matchSource ?? new FakeMatchSource(null), regionSource ?? new FakeRegionMatchSource(null));

    [Fact]
    public async Task AssignRegion_PointInsideBoundary_AssignsRegionId()
    {
        var region = new Region { Id = 7, Name = "Test Region" };
        var candidate = Candidate(Imported(50, 20));
        var chain = Chain([candidate], regionSource: new FakeRegionMatchSource(region));

        await new AssignRegionFilter().ApplyAsync(chain);

        Assert.Equal(7, candidate.RegionId);
    }

    [Fact]
    public async Task AssignRegion_NoContainingRegion_LeavesCandidateUnassigned()
    {
        var candidate = Candidate(Imported(50, 20));
        var chain = Chain([candidate]);

        await new AssignRegionFilter().ApplyAsync(chain);

        Assert.Null(candidate.RegionId);
    }

    [Fact]
    public async Task MatchExisting_AttachesTheMatchedFeature()
    {
        var existing = GeoFeature.CreatePeak("Peak", new GpxPoint(50, 20, 1000), "node/1");
        var candidate = Candidate(Imported(50, 20));
        var chain = Chain([candidate], new FakeMatchSource(existing));

        await new MatchExistingFilter(new MatchExistingFilter.Config(100)).ApplyAsync(chain);

        Assert.Same(existing, candidate.MatchedFeature);
    }

    [Fact]
    public async Task MatchExisting_NoMatch_LeavesCandidateUnmatched()
    {
        var candidate = Candidate(Imported(50, 20));
        var chain = Chain([candidate], new FakeMatchSource(null));

        await new MatchExistingFilter(new MatchExistingFilter.Config(100)).ApplyAsync(chain);

        Assert.Null(candidate.MatchedFeature);
    }

    [Fact]
    public async Task Classify_NoMatch_IsNew()
    {
        var candidate = Candidate(Imported(50, 20));
        var chain = Chain([candidate]);

        await new ClassifyFilter(new ClassifyFilter.Config(25)).ApplyAsync(chain);

        Assert.Equal(SyncStatus.New, candidate.Status);
    }

    [Fact]
    public async Task Classify_MatchedWithinTolerance_IsUnchanged()
    {
        var existing = GeoFeature.CreatePeak("Peak", new GpxPoint(50, 20, 1000));
        var candidate = Candidate(Imported(50, 20, elevationM: 1010));
        candidate.MatchedFeature = existing;
        var chain = Chain([candidate]);

        await new ClassifyFilter(new ClassifyFilter.Config(25)).ApplyAsync(chain);

        Assert.Equal(SyncStatus.Unchanged, candidate.Status);
    }

    [Fact]
    public async Task Classify_MatchedOutsideTolerance_IsChanged()
    {
        var existing = GeoFeature.CreatePeak("Peak", new GpxPoint(50, 20, 1000));
        var candidate = Candidate(Imported(50, 20, elevationM: 1100));
        candidate.MatchedFeature = existing;
        var chain = Chain([candidate]);

        await new ClassifyFilter(new ClassifyFilter.Config(25)).ApplyAsync(chain);

        Assert.Equal(SyncStatus.Changed, candidate.Status);
    }

    [Fact]
    public async Task MissingDataPolicy_Skip_DropsCandidatesMissingRequiredFields()
    {
        var complete = Candidate(Imported(50, 20));
        var missingName = Candidate(Imported(50, 20, name: null));
        var chain = Chain([complete, missingName]);

        await new ApplyMissingDataPolicyFilter(
            new ApplyMissingDataPolicyFilter.Config(MissingFieldPolicy.Skip)
        ).ApplyAsync(chain);

        Assert.Equal([complete], chain.Candidates);
    }

    [Fact]
    public async Task MissingDataPolicy_ImportWithWarning_KeepsAndFlagsCandidate()
    {
        var missingElevation = Candidate(Imported(50, 20, elevationM: null));
        var chain = Chain([missingElevation]);

        await new ApplyMissingDataPolicyFilter(
            new ApplyMissingDataPolicyFilter.Config(MissingFieldPolicy.ImportWithWarning)
        ).ApplyAsync(chain);

        Assert.Equal([missingElevation], chain.Candidates);
        Assert.True(missingElevation.HasMissingDataWarning);
    }

    [Fact]
    public async Task UnassignedRegionPolicy_Skip_DropsUnassignedCandidates()
    {
        var assigned = Candidate(Imported(50, 20));
        assigned.RegionId = 1;
        var unassigned = Candidate(Imported(50, 20));
        var chain = Chain([assigned, unassigned]);

        await new ApplyUnassignedRegionPolicyFilter(
            new ApplyUnassignedRegionPolicyFilter.Config(UnassignedRegionPolicy.Skip)
        ).ApplyAsync(chain);

        Assert.Equal([assigned], chain.Candidates);
    }

    [Fact]
    public async Task UnassignedRegionPolicy_FlagUnassigned_KeepsAndFlagsCandidate()
    {
        var unassigned = Candidate(Imported(50, 20));
        var chain = Chain([unassigned]);

        await new ApplyUnassignedRegionPolicyFilter(
            new ApplyUnassignedRegionPolicyFilter.Config(UnassignedRegionPolicy.FlagUnassigned)
        ).ApplyAsync(chain);

        Assert.Equal([unassigned], chain.Candidates);
        Assert.True(unassigned.IsUnassignedRegionFlagged);
    }

    private sealed class FakeMatchSource(GeoFeature? match) : IGeoFeatureMatchSource
    {
        public Task<GeoFeature?> FindNearest(IGeoPoint point, double radiusM) => Task.FromResult(match);
    }

    private sealed class FakeRegionMatchSource(Region? match) : IRegionMatchSource
    {
        public Task<Region?> FindContaining(IGeoPoint point) => Task.FromResult(match);
    }
}
