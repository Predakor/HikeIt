using Application.Commons.Mappers.Interfaces;
using Application.Locations.Peaks;
using Application.Locations.Regions;
using Domain.Peaks;

namespace Application.Commons.Mappers.Implementations;

public class PeakMapper : IEntityDtoMapper<Peak, PeakDto>
{
    public static PeakDto.Complete MapToCompleteDto(Peak entity)
    {
        RegionDto.Complete regionDto = (RegionDto.Complete)RegionMapper.MapToDto(entity.Region);

        return new PeakDto.Complete(entity.GeoFeature.ElevationM, entity.GeoFeature.Name, regionDto);
    }

    public PeakDto MapToDto(Peak entity)
    {
        if (entity.Region != null)
        {
            return MapToCompleteDto(entity);
        }

        return new PeakDto.Simple(entity.GeoFeature.ElevationM, entity.GeoFeature.Name, 1);
    }
}
