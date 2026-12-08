using Domain.Common.Geography.ValueObjects;
using Domain.GeoFeatures;
using Domain.Locations.Peaks;
using Domain.Peaks;

namespace Application.Locations.Peaks;

internal static class Helpers
{
    public static Peak ApplyChanges(this Peak peak, PeakDto.Update changes)
    {
        if (changes.Height.HasValue)
        {
            peak.GeoFeature.UpdateElevation(changes.Height.Value);
        }

        if (changes.Name is not null)
        {
            peak.GeoFeature.Rename(changes.Name);
        }

        if (changes.RegionId is not null && changes.RegionId != peak.RegionID)
        {
            peak.RegionID = changes.RegionId.Value;
        }

        var hasNewLocation = changes.Lat.HasValue || changes.Lon.HasValue;
        if (hasNewLocation)
        {
            var lat = changes.Lat ?? peak.GeoFeature.Lat;
            var lon = changes.Lon ?? peak.GeoFeature.Lon;
            peak.GeoFeature.Relocate(new GpxPoint(lat, lon, peak.GeoFeature.Ele));
        }

        return peak;
    }
}

public class PeakService : IPeaksService
{
    private readonly IPeaksRepository _repository;
    private readonly IPeaksQueryService _queries;
    private readonly TimeProvider _timeProvider;

    public PeakService(IPeaksRepository repository, IPeaksQueryService queries, TimeProvider timeProvider)
    {
        _repository = repository;
        _queries = queries;
        _timeProvider = timeProvider;
    }

    public async Task<Result<Peak>> Add(PeakDto.CreateNew newPeak)
    {
        var existingPeak = await _queries.GetPeakWithNameFromRegion(newPeak.Name, newPeak.RegionId);
        if (existingPeak.IsSuccess)
        {
            return Errors.NotUnique("peak with that name and region already exists");
        }

        IGeoPoint location = new GpxPoint(newPeak.Lat, newPeak.Lon, newPeak.Height);
        var geoFeature = GeoFeature.CreatePeak(newPeak.Name, location);

        var peak = Peak.Create(geoFeature, newPeak.RegionId);

        return await _repository
            .AddAsync(peak)
            .BindAsync(SaveChanges);
    }

    public async Task<Result<Peak>> Update(int peakId, PeakDto.Update newPeak)
    {
        return await _repository
            .GetByIdAsync(peakId)
            .MapAsync(peak => peak.ApplyChanges(newPeak))
            .BindAsync(SaveChanges);
    }

    public async Task<Result<Peak>> Delete(int peakId)
    {
        return await _repository
            .GetByIdAsync(peakId)
            .MapAsync(x => x.Delete(_timeProvider.GetUtcNow()))
            .BindAsync(SaveChanges);
    }

    private async Task<Result<Peak>> SaveChanges(Peak peak)
    {
        return await _repository
            .SaveChangesAsync(CancellationToken.None)
            .MapAsync(_ => peak);
    }
}
