using AutoMapper;
using Warehouse.Application.CQS.Clients.Queries;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Mappers;

public class ClientDtoProfile : Profile
{
    public ClientDtoProfile()
    {
        CreateMap<Client, CreateClientDto>()
            .ConstructUsing(src => new CreateClientDto(src.Name, src.Address.Value));

        CreateMap<Client, GetClientDto>()
            .ConstructUsing(src =>
                new GetClientDto(src.Id, src.Name, src.Address.Value, src.Status == ClientStatus.Active));
    }
}