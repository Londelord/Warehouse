using AutoMapper;
using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Interfaces;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.Resources.Commands;

public class DeleteResourceCommandHandler :  IRequestHandler<DeleteResourceCommand, Result<GetResourceDto>>
{
    private readonly IResourceRepository _resourceRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public DeleteResourceCommandHandler(IResourceRepository resourceRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _resourceRepository = resourceRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<GetResourceDto>> Handle(DeleteResourceCommand request, CancellationToken cancellationToken)
    {
        if (await _resourceRepository.GetByIdAsync(request.Id) == null)
            return Result.Failure<GetResourceDto>($"Resource with id {request.Id} not found");
        
        if (await _resourceRepository.FindUsageByIdAsync(request.Id))
            return Result.Failure<GetResourceDto>($"Resource with id {request.Id} is used");
        
        var deleteResult = await _resourceRepository.DeleteAsync(request.Id);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result.Success(_mapper.Map<GetResourceDto>(deleteResult));
    }
}