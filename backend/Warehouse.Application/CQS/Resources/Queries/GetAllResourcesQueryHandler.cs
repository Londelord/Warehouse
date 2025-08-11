using AutoMapper;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.Resources.Queries;

public class GetAllResourcesQueryHandler : IRequestHandler<GetAllResourcesQuery, List<GetResourceDto>>
{
    private readonly IMapper _mapper;
    private readonly IResourceRepository _repository;

    public GetAllResourcesQueryHandler(IMapper mapper, IResourceRepository repository)
    {
        _mapper = mapper;
        _repository = repository;
    }

    public async Task<List<GetResourceDto>> Handle(GetAllResourcesQuery request, CancellationToken cancellationToken)
    {
        var resources = await _repository.GetAllAsync(request.Archived);
        return _mapper.Map<List<GetResourceDto>>(resources);
    }
}