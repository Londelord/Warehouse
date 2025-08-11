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
    UpdateUnitOfMeasureCommandHandler : IRequestHandler<UpdateUnitOfMeasureCommand, Result<GetUnitOfMeasureDto>>
{
    private readonly IUnitOfMeasureRepository _unitOfMeasureRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateUnitOfMeasureCommandHandler(IUnitOfMeasureRepository unitOfMeasureRepository, IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfMeasureRepository = unitOfMeasureRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<GetUnitOfMeasureDto>> Handle(UpdateUnitOfMeasureCommand request,
        CancellationToken cancellationToken)
    {
        var status = request.IsActive ? UnitOfMeasureStatus.Active : UnitOfMeasureStatus.Archived;
        var createResult = UnitOfMeasure.Create(request.Name, status);
        
        if (createResult.IsFailure)
            return Result.Failure<GetUnitOfMeasureDto>(createResult.Error);
        
        var uom = createResult.Value;
        uom.SetId(request.Id);
        
        var updateResult = await _unitOfMeasureRepository.UpdateAsync(uom);
        
        if (updateResult.IsFailure)
            return Result.Failure<GetUnitOfMeasureDto>(updateResult.Error);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(_mapper.Map<GetUnitOfMeasureDto>(updateResult.Value));
    }
}