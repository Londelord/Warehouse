using AutoMapper;
using Warehouse.Domain.Aggregates;
using Warehouse.Domain.Entities;
using Warehouse.Domain.ValueObjects;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Mappers;

public class ShipmentDocumentProfile : Profile
{
    public ShipmentDocumentProfile()
    {
        CreateMap<ShipmentDocument, ShipmentDocumentEntity>()
            .ForMember(dest => dest.Id,
                opt => opt.MapFrom(s => s.Id))
            .ForMember(dest => dest.Number,
                opt => opt.MapFrom(s => s.Number))
            .ForMember(dest => dest.ClientId,
                opt => opt.MapFrom(s => s.Client.Id))
            .ForMember(dest => dest.Date,
                opt => opt.MapFrom(s => s.Date))
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(s => s.Status))
            .ForMember(dest => dest.ShipmentResources,
                opt => opt.MapFrom(s => s.Resources))
            .ForMember(dest => dest.Client,
                opt => opt.Ignore());

        CreateMap<ShipmentDocumentEntity, ShipmentDocument>()
            .ConstructUsing((src, context) =>
                ShipmentDocument.Create(
                    src.Number,
                    context.Mapper.Map<Client>(src.Client),
                    src.Date,
                    src.Status
                ).Value)
            .AfterMap((src, dest, context) =>
            {
                dest.SetId(src.Id);
                var resources = context.Mapper.Map<List<ShipmentResource>>(src.ShipmentResources);
                dest.AddRange(resources);
            });
    }
}