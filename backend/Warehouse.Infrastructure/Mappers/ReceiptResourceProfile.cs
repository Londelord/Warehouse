using AutoMapper;
using Warehouse.Domain.Aggregates;
using Warehouse.Domain.Entities;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Mappers;

public class ReceiptResourceProfile : Profile
{
    public ReceiptResourceProfile()
    {
        CreateMap<ReceiptResource, ReceiptResourceEntity>()
            .ForMember(dest => dest.Id,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.UnitOfMeasureId,
                opt => opt.MapFrom(src => src.UnitOfMeasure.Id))
            .ForMember(dest => dest.ResourceId,
                opt => opt.MapFrom(src => src.Resource.Id))
            .ForMember(dest => dest.Quantity,
                opt  => opt.MapFrom(src => src.Quantity))
            .ForMember(dest => dest.Resource, 
                opt => opt.Ignore())
            .ForMember(dest => dest.UnitOfMeasure, 
                opt => opt.Ignore())
            .ForMember(dest => dest.ReceiptDocument, 
                opt => opt.Ignore());
        
        CreateMap<ReceiptResourceEntity, ReceiptResource>()
            .ForMember(dest => dest.Id,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.UnitOfMeasure,
                opt => opt.MapFrom(src => src.UnitOfMeasure))
            .ForMember(dest => dest.Quantity,
                opt => opt.MapFrom(src => src.Quantity))
            .ForMember(dest => dest.Resource,
                opt => opt.MapFrom(src => src.Resource));
    }
}