using AutoMapper;
using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.Clients.Queries;

public class GetAllClientsQueryHandler : IRequestHandler<GetAllClientsQuery, Result<List<GetClientDto>>>
{
    private readonly IClientRepository _clientRepository;
    private readonly IMapper _mapper;

    public GetAllClientsQueryHandler(IClientRepository clientRepository, IMapper mapper)
    {
        _clientRepository = clientRepository;
        _mapper = mapper;
    }

    public async Task<Result<List<GetClientDto>>> Handle(GetAllClientsQuery request, CancellationToken cancellationToken)
    {
        var result = await _clientRepository.GetAllAsync(request.Archived);
        
        return Result.Success(_mapper.Map<List<GetClientDto>>(result));
    }
}