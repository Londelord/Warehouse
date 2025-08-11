using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Domain.Aggregates;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Interfaces;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.ReceiptDocuments.Commands;

public class
    CreateReceiptDocumentCommandHandler : IRequestHandler<CreateReceiptDocumentCommand, Result<ReceiptDocument>>
{
    private readonly IReceiptDocumentRepository _receiptDocumentRepository;
    private readonly IResourceRepository _resourceRepository;
    private readonly IBalanceRepository _balanceRepository;
    private readonly IUnitOfMeasureRepository _unitOfMeasureRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateReceiptDocumentCommandHandler(IReceiptDocumentRepository receiptDocumentRepository,
        IUnitOfWork unitOfWork, IResourceRepository resourceRepository,
        IUnitOfMeasureRepository unitOfMeasureRepository, IBalanceRepository balanceRepository)
    {
        _receiptDocumentRepository = receiptDocumentRepository;
        _unitOfWork = unitOfWork;
        _resourceRepository = resourceRepository;
        _unitOfMeasureRepository = unitOfMeasureRepository;
        _balanceRepository = balanceRepository;
    }

    public async Task<Result<ReceiptDocument>> Handle(CreateReceiptDocumentCommand request,
        CancellationToken cancellationToken)
    {
        var existing = await _receiptDocumentRepository.GetByNumberAsync(request.Number);

        if (existing != null)
            return Result.Failure<ReceiptDocument>($"Receipt document with number {request.Number} already exists");

        var createResult = ReceiptDocument.Create(request.Number, request.Date ?? DateTime.UtcNow, []);

        if (createResult.IsFailure)
            return Result.Failure<ReceiptDocument>(createResult.Error);

        var receiptResources = new List<ReceiptResource>();

        foreach (var resource in request.Resources)
        {
            var res = await _resourceRepository.GetByNameAsync(resource.ResourceName);
            if (res == null)
                return Result.Failure<ReceiptDocument>($"Resource with name {resource.ResourceName} does not exist");

            if (res.Status != ResourceStatus.Active)
                return Result.Failure<ReceiptDocument>(
                    $"Resource '{resource.ResourceName}' is archived and cannot be selected");

            var unit = await _unitOfMeasureRepository.GetByNameAsync(resource.UnitOfMeasureName);
            if (unit == null)
                return Result.Failure<ReceiptDocument>(
                    $"Unit of measure with name {resource.UnitOfMeasureName} does not exist");

            if (unit.Status != UnitOfMeasureStatus.Active)
                return Result.Failure<ReceiptDocument>(
                    $"Unit of measure '{resource.UnitOfMeasureName}' is archived and cannot be selected");

            var receiptResourceResult = ReceiptResource.Create(res, unit, resource.Quantity);

            if (receiptResourceResult.IsFailure)
                return Result.Failure<ReceiptDocument>(receiptResourceResult.Error);

            var rr = receiptResourceResult.Value;
            receiptResources.Add(rr);
            await _balanceRepository.IncreaseAsync(res.Id, unit.Id, rr.Quantity);
        }

        var document = createResult.Value;
        document.AddRange(receiptResources);

        await _receiptDocumentRepository.AddAsync(document);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(document);
    }
}