using AutoMapper;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.Balances.Queries;

public class GetAllBalancesQueryHandler : IRequestHandler<GetAllBalancesQuery, List<GetBalanceDto>>
{
    private readonly IMapper _mapper;
    private readonly IBalanceRepository _balanceRepository;

    public GetAllBalancesQueryHandler(IMapper mapper, IBalanceRepository balanceRepository)
    {
        _mapper = mapper;
        _balanceRepository = balanceRepository;
    }

    public async Task<List<GetBalanceDto>> Handle(GetAllBalancesQuery request, CancellationToken cancellationToken)
    {
        var balances = await _balanceRepository.GetAllAsync(request.ResourceNames, request.UnitOfMeasureNames);

        return _mapper.Map<List<GetBalanceDto>>(balances);
    }
}