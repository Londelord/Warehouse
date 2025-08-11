using AutoMapper;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Mappers;

public class UnitOfMeasureDtoProfile : Profile
{
    public UnitOfMeasureDtoProfile()
    {
        CreateMap<UnitOfMeasure, GetUnitOfMeasureDto>()
            .ConstructUsing(src => new GetUnitOfMeasureDto(src.Id, src.Name, src.Status == UnitOfMeasureStatus.Active));
    }
}