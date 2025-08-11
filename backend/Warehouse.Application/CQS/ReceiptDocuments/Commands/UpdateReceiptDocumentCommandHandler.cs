using AutoMapper;
using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Interfaces;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.ReceiptDocuments.Commands;

public class UpdateReceiptDocumentCommandHandler : IRequestHandler<UpdateReceiptDocumentCommand, Result<ReceiptDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IResourceRepository _resourceRepository;
    private readonly IUnitOfMeasureRepository _unitOfMeasureRepository;
    private readonly IReceiptDocumentRepository _receiptDocumentRepository;
    private readonly IBalanceRepository _balanceRepository;
    private readonly IMapper _mapper;

    public UpdateReceiptDocumentCommandHandler(IUnitOfWork unitOfWork, IBalanceRepository balanceRepository,
        IReceiptDocumentRepository receiptDocumentRepository, IUnitOfMeasureRepository unitOfMeasureRepository,
        IResourceRepository resourceRepository, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _balanceRepository = balanceRepository;
        _receiptDocumentRepository = receiptDocumentRepository;
        _unitOfMeasureRepository = unitOfMeasureRepository;
        _resourceRepository = resourceRepository;
        _mapper = mapper;
    }

    public async Task<Result<ReceiptDto>> Handle(UpdateReceiptDocumentCommand request,
        CancellationToken cancellationToken)
    {
        var document = await _receiptDocumentRepository.GetByIdAsync(request.Id);

        if (document == null)
            return Result.Failure<ReceiptDto>($"Receipt document with id {request.Id} not found");

        var resList = new List<ReceiptResource>();

        if (request.Resources != null) 
        {
            foreach (var resource in request.Resources)
            {
                var res = await _resourceRepository.GetByNameAsync(resource.ResourceName);

                if (res == null)
                    return Result.Failure<ReceiptDto>($"Resource with name {resource.ResourceName} not found");

                var unit = await _unitOfMeasureRepository.GetByNameAsync(resource.UnitOfMeasureName);

                if (unit == null)
                    return Result.Failure<ReceiptDto>(
                        $"Unit of measure with name {resource.UnitOfMeasureName} not found");

                var rr = ReceiptResource.Create(res, unit, resource.Quantity);

                if (rr.IsFailure)
                    return Result.Failure<ReceiptDto>(rr.Error);

                resList.Add(rr.Value);
            }
        }
        
        var newKeys = resList
            .Select(r => (r.Resource.Name, r.UnitOfMeasure.Name))
            .ToHashSet();

        var toRemove = document.Resources
            .Where(r => !newKeys.Contains((r.Resource.Name, r.UnitOfMeasure.Name)))
            .ToList();

        foreach (var resource in toRemove)
        {
            var res = await _resourceRepository.GetByNameAsync(resource.Resource.Name);
            var unit = await _unitOfMeasureRepository.GetByNameAsync(resource.UnitOfMeasure.Name);

            var ok = await _balanceRepository.TryDecreaseAsync(res!.Id, unit!.Id, resource.Quantity);
            if (!ok)
                return Result.Failure<ReceiptDto>(
                    $"Insufficient balance for resource '{res.Name}'/{unit.Name} to remove from document");

            document.Remove(resource);
        }
        
        foreach (var resource in resList)
        {
            var existing = document.Resources.FirstOrDefault(rr =>
                rr.Resource.Name == resource.Resource.Name &&
                rr.UnitOfMeasure.Name == resource.UnitOfMeasure.Name);

            var res = await _resourceRepository.GetByNameAsync(resource.Resource.Name);
            var unit = await _unitOfMeasureRepository.GetByNameAsync(resource.UnitOfMeasure.Name);

            if (existing == null)
            {
                document.Add(resource);
                await _balanceRepository.IncreaseAsync(res!.Id, unit!.Id, resource.Quantity);
                continue;
            }

            var diff = existing.Quantity - resource.Quantity;
            existing.UpdateQuantity(resource.Quantity);

            if (diff > 0)
            {
                var ok = await _balanceRepository.TryDecreaseAsync(res!.Id, unit!.Id, diff);
                if (!ok)
                    return Result.Failure<ReceiptDto>(
                        $"Insufficient balance for resource '{res.Name}'/{unit.Name}");
            }
            else if (diff < 0)
            {
                await _balanceRepository.IncreaseAsync(res!.Id, unit!.Id, Math.Abs(diff));
            }
        }

        var updateNumberResult = document.UpdateNumber(request.Number);
        if (updateNumberResult.IsFailure)
            return Result.Failure<ReceiptDto>(updateNumberResult.Error);
            
        await _receiptDocumentRepository.UpdateAsync(document);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(_mapper.Map<ReceiptDto>(document));
    }
}