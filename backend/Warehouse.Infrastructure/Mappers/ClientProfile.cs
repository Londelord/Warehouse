using AutoMapper;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Entities;
using Warehouse.Domain.ValueObjects;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Mappers;

public class ClientProfile : Profile
{
    public ClientProfile()
    {
        CreateMap<Client, ClientEntity>()
            .ForMember(dest => dest.Id,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name,
                opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => src.Status))
            .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => src.Address.ToString()));
        
        CreateMap<ClientEntity, Client>()
            .ForMember(dest => dest.Id, 
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name,
                opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => src.Status))
            .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => 
                    Address.Create(src.Address).Value));
    }
}