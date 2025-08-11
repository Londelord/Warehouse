using AutoMapper;
using Warehouse.Domain.Entities;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Mappers;

public class ShipmentResourceProfile : Profile
{
    public ShipmentResourceProfile()
    {
        CreateMap<ShipmentResource, ShipmentResourceEntity>()
            .ForMember(dest => dest.Id,
                opt => opt.MapFrom(s => s.Id))
            .ForMember(dest => dest.ResourceId,
                opt => opt.MapFrom(s => s.Resource.Id))
            .ForMember(dest => dest.UnitOfMeasureId,
                opt => opt.MapFrom(s => s.UnitOfMeasure.Id))
            .ForMember(dest => dest.Quantity,
                opt => opt.MapFrom(s => s.Quantity))
            .ForMember(dest => dest.Resource, 
                opt => opt.Ignore())
            .ForMember(dest => dest.UnitOfMeasure,
                opt => opt.Ignore())
            .ForMember(dest => dest.ShipmentDocument,
                opt => opt.Ignore());

        CreateMap<ShipmentResourceEntity, ShipmentResource>()
            .ForMember(dest => dest.Id,
                opt => opt.MapFrom(s => s.Id))
            .ForMember(dest => dest.Resource,
                opt => opt.MapFrom(s => s.Resource))
            .ForMember(dest => dest.UnitOfMeasure,
                opt => opt.MapFrom(s => s.UnitOfMeasure))
            .ForMember(dest => dest.Quantity,
                opt => opt.MapFrom(s => s.Quantity));
    }
}