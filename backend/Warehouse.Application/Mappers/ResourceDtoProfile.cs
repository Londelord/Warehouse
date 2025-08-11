using AutoMapper;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Mappers;

public class ResourceDtoProfile : Profile
{
    public ResourceDtoProfile()
    {
        CreateMap<Resource, GetResourceDto>()
            .ConstructUsing(src => 
                new GetResourceDto(src.Id, src.Name, src.Status == ResourceStatus.Active));
    }
}