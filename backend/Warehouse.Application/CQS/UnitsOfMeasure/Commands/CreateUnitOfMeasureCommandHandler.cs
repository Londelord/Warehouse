using AutoMapper;
using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Interfaces;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.UnitsOfMeasure.Commands;

public class
    CreateUnitOfMeasureCommandHandler : IRequestHandler<CreateUnitOfMeasureCommand, Result<GetUnitOfMeasureDto>>
{
    private readonly IUnitOfMeasureRepository _unitOfMeasureRepository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUnitOfMeasureCommandHandler(IUnitOfMeasureRepository unitOfMeasureRepository, IMapper mapper,
        IUnitOfWork unitOfWork)
    {
        _unitOfMeasureRepository = unitOfMeasureRepository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<GetUnitOfMeasureDto>> Handle(CreateUnitOfMeasureCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<GetUnitOfMeasureDto>("Unit of measure name cannot be empty");

        var name = request.Name.Trim();

        var existing = await _unitOfMeasureRepository.GetByNameAsync(name);
        if (existing != null)
            return Result.Failure<GetUnitOfMeasureDto>($"Unit of measure with name '{name}' already exists");

        var createResult = UnitOfMeasure.Create(name, UnitOfMeasureStatus.Active);
        
        if (createResult.IsFailure)
            return Result.Failure<GetUnitOfMeasureDto>(createResult.Error);
        
        await _unitOfMeasureRepository.AddAsync(createResult.Value);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(_mapper.Map<GetUnitOfMeasureDto>(createResult.Value));
    }
}