using AutoMapper;
using Warehouse.Domain.Entities;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Mappers;

public class BalanceProfile : Profile
{
    public BalanceProfile()
    {
        CreateMap<BalanceEntity, Balance>()
            .ForMember(dest => dest.Id,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Resource,
                opt => opt.MapFrom(src => src.Resource))
            .ForMember(dest => dest.UnitOfMeasure,
                opt => opt.MapFrom(src => src.UnitOfMeasure))
            .ForMember(dest => dest.Quantity,
                opt => opt.MapFrom(src => src.Quantity));
    }
}