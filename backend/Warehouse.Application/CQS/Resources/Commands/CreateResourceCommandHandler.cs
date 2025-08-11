using AutoMapper;
using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Interfaces;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.Resources.Commands;

public class CreateResourceCommandHandler : IRequestHandler<CreateResourceCommand, Result<GetResourceDto>>
{
    private readonly IResourceRepository _resourceRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateResourceCommandHandler(IResourceRepository resourceRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _resourceRepository = resourceRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<GetResourceDto>> Handle(CreateResourceCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<GetResourceDto>("Resource name cannot be empty");
        
        var name = request.Name.Trim();
        
        var existingResource = await _resourceRepository.GetByNameAsync(name);
        if (existingResource != null)
            return Result.Failure<GetResourceDto>($"Resource with name '{name}' already exists");

        var resourceCreateResult = Resource.Create(name, ResourceStatus.Active);
        
        if (resourceCreateResult.IsFailure)
            return Result.Failure<GetResourceDto>(resourceCreateResult.Error);
        
        var resource = resourceCreateResult.Value;
        
        await _resourceRepository.AddAsync(resource);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(_mapper.Map<GetResourceDto>(resource));
    }
}