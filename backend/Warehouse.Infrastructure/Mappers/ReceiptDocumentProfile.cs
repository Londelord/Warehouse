using AutoMapper;
using Warehouse.Domain.Aggregates;
using Warehouse.Domain.Entities;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Mappers;

public class ReceiptDocumentProfile : Profile
{
    public ReceiptDocumentProfile()
    {
        CreateMap<ReceiptDocument, ReceiptDocumentEntity>()
            .ForMember(dest => dest.Number,
                opt => opt.MapFrom(src => src.Number))
            .ForMember(dest => dest.Date,
                opt => opt.MapFrom(src => src.Date))
            .ForMember(dest => dest.ReceiptResources,
                opt => opt.MapFrom(src => src.Resources));

        CreateMap<ReceiptDocumentEntity, ReceiptDocument>()
            .ForMember(dest => dest.Number,
                opt => opt.MapFrom(src => src.Number))
            .ForMember(dest => dest.Id,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Date,
                opt => opt.MapFrom(src => src.Date))
            .AfterMap((src, dest, context) =>
            {
                var resources = context.Mapper.Map<List<ReceiptResource>>(src.ReceiptResources);
                dest.AddRange(resources);
            });
    }
}