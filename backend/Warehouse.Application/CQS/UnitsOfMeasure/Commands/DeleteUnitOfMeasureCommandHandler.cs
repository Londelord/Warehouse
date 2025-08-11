using AutoMapper;
using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Interfaces;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.UnitsOfMeasure.Commands;

public class DeleteUnitOfMeasureCommandHandler : IRequestHandler<DeleteUnitOfMeasureCommand, Result<GetUnitOfMeasureDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IUnitOfMeasureRepository _unitOfMeasureRepository;

    public DeleteUnitOfMeasureCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IUnitOfMeasureRepository unitOfMeasureRepository)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _unitOfMeasureRepository = unitOfMeasureRepository;
    }

    public async Task<Result<GetUnitOfMeasureDto>> Handle(DeleteUnitOfMeasureCommand request, CancellationToken cancellationToken)
    {
        if (await _unitOfMeasureRepository.GetByIdAsync(request.Id) == null)
            return Result.Failure<GetUnitOfMeasureDto>($"Unit of measure with id {request.Id} not found");
        
        if (await _unitOfMeasureRepository.FindUsageByIdAsync(request.Id))
            return Result.Failure<GetUnitOfMeasureDto>($"Unit of measure with id {request.Id} is used");
        
        var deleteResult = await _unitOfMeasureRepository.DeleteAsync(request.Id);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(_mapper.Map<GetUnitOfMeasureDto>(deleteResult));
    }
}