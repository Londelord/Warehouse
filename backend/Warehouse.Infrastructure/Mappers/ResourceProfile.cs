using AutoMapper;
using Warehouse.Domain.Common;
using Warehouse.Domain.Entities;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Mappers;

public class ResourceProfile : Profile
{
    public ResourceProfile()
    {
        CreateMap<Resource, ResourceEntity>()
            .ForMember(dest => dest.Id, 
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, 
                opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Status, 
                opt => opt.MapFrom(src => src.Status))
            .ForMember(dest => dest.Balances, 
                opt => opt.Ignore())
            .ForMember(dest => dest.Receipts, 
                opt => opt.Ignore())
            .ForMember(dest => dest.Shipments, 
                opt => opt.Ignore());

        CreateMap<ResourceEntity, Resource>()
            .ForMember(dest => dest.Id,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name,
                opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => src.Status));
    }
}