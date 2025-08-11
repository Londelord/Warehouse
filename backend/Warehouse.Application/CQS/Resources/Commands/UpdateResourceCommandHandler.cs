using AutoMapper;
using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Interfaces;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.Resources.Commands;

public class UpdateResourceCommandHandler : IRequestHandler<UpdateResourceCommand, Result<GetResourceDto>>
{
    private readonly IResourceRepository _resourceRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    
    public UpdateResourceCommandHandler(IResourceRepository resourceRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _resourceRepository = resourceRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<GetResourceDto>> Handle(UpdateResourceCommand request, CancellationToken cancellationToken)
    {
        var status = request.IsActive ? ResourceStatus.Active : ResourceStatus.Archived;
        var createResult = Resource.Create(request.Name, status);
        
        if (createResult.IsFailure)
            return Result.Failure<GetResourceDto>(createResult.Error);
        
        var resource = createResult.Value;
        resource.SetId(request.Id);
        
        var updateResult = await _resourceRepository.UpdateAsync(resource);
        
        if (updateResult.IsFailure)
            return Result.Failure<GetResourceDto>(updateResult.Error);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<GetResourceDto>(updateResult.Value);
    }
}