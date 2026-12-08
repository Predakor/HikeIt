using Application.Commons.Abstractions.Queries;

namespace Application.Trips.Analytics.ElevationProfiles;

public interface IElevationProfileQueryService : IQueryService
{
    Task<Result<ElevationProfileDto>> GetElevationProfile(Guid id);
}
