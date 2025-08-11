using AutoMapper;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Aggregates;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Mappers;

public class ShipmentDtoProfile : Profile
{
    public ShipmentDtoProfile()
    {
        CreateMap<ShipmentResource, ShipmentResourceItemDto>()
            .ForMember(dest => dest.Id, 
                opt => opt.MapFrom(s => s.Id))
            .ForMember(dest => dest.ResourceName, 
                opt => opt.MapFrom(s => s.Resource.Name))
            .ForMember(dest => dest.UnitOfMeasureName,
                opt => opt.MapFrom(s => s.UnitOfMeasure.Name))
            .ForMember(dest => dest.Quantity, 
                opt => opt.MapFrom(s => s.Quantity));

        CreateMap<ShipmentDocument, GetShipmentDocumentDto>()
            .ForMember(dest => dest.Id, 
                opt => opt.MapFrom(s => s.Id))
            .ForMember(dest => dest.Number, 
                opt => opt.MapFrom(s => s.Number))
            .ForMember(dest => dest.ClientName,
                opt => opt.MapFrom(s => s.Client.Name))
            .ForMember(dest => dest.Date, 
                opt => opt.MapFrom(s => s.Date))
            .ForMember(dest => dest.Status, 
                opt => opt.MapFrom(s => s.Status))
            .ForMember(dest => dest.Resources,
                opt => opt.MapFrom(s => s.Resources));
    }
}