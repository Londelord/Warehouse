using AutoMapper;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Mappers;

public class BalanceDtoProfile : Profile
{
    public BalanceDtoProfile()
    {
        CreateMap<Balance, GetBalanceDto>()
            .ConstructUsing(src => 
                new GetBalanceDto(src.Id, src.Resource.Name, src.UnitOfMeasure.Name, src.Quantity));
    }
}