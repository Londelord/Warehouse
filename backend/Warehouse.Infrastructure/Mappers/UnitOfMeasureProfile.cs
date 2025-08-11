using System.Security;
using AutoMapper;
using Warehouse.Domain.Entities;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Mappers;

public class UnitOfMeasureProfile : Profile
{
    public UnitOfMeasureProfile()
    {
        CreateMap<UnitOfMeasureEntity, UnitOfMeasure>()
            .ForMember(dest => dest.Name,
                opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => src.Status))
            .ForMember(dest => dest.Id,
                opt => opt.MapFrom(src => src.Id));

        CreateMap<UnitOfMeasure, UnitOfMeasureEntity>()
            .ForMember(dest => dest.Name,
                opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Id,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => src.Status));
    }
}