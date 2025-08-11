using AutoMapper;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Aggregates;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Mappers;

public class ReceiptDtoProfile : Profile
{
    public ReceiptDtoProfile()
    {
        CreateMap<ReceiptResource, ReceiptResourceItemDto>()
            .ForMember(d => d.Id, 
                opt => opt.MapFrom(s => s.Id))
            .ForMember(d => d.ResourceName, 
                opt => opt.MapFrom(s => s.Resource.Name))
            .ForMember(d => d.UnitOfMeasureName,
                opt => opt.MapFrom(s => s.UnitOfMeasure.Name))
            .ForMember(d => d.Quantity, 
                opt => opt.MapFrom(s => s.Quantity));

        CreateMap<ReceiptDocument, ReceiptDto>()
            .ForMember(d => d.Id, 
                opt => opt.MapFrom(s => s.Id))
            .ForMember(d => d.Number,
                opt => opt.MapFrom(s => s.Number))
            .ForMember(d => d.Date,
                opt => opt.MapFrom(s => s.Date))
            .ForMember(d => d.Resources,
                opt => opt.MapFrom(s => s.Resources));
    }
}