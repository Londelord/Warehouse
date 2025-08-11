using AutoMapper;
using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Interfaces;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.ReceiptDocuments.Commands;

public class DeleteReceiptDocumentCommandHandler : IRequestHandler<DeleteReceiptDocumentCommand, Result<ReceiptDto>>
{
    private readonly IReceiptDocumentRepository _receiptDocumentRepository;
    private readonly IBalanceRepository _balanceRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public DeleteReceiptDocumentCommandHandler(IReceiptDocumentRepository receiptDocumentRepository,
        IUnitOfWork unitOfWork, IBalanceRepository balanceRepository, IMapper mapper)
    {
        _receiptDocumentRepository = receiptDocumentRepository;
        _unitOfWork = unitOfWork;
        _balanceRepository = balanceRepository;
        _mapper = mapper;
    }

    public async Task<Result<ReceiptDto>> Handle(DeleteReceiptDocumentCommand request,
        CancellationToken cancellationToken)
    {
        var document = await _receiptDocumentRepository.GetByIdAsync(request.Id);

        if (document == null)
            return Result.Failure<ReceiptDto>($"Receipt document with id {request.Id} not found");

        foreach (var balance in document.Resources)
        {
            var ok =
                await _balanceRepository.TryDecreaseAsync(balance.Resource.Id, balance.UnitOfMeasure.Id,
                    balance.Quantity);

            if (!ok)
                return Result.Failure<ReceiptDto>(
                    $"Insufficient balance for resource '{balance.Resource.Name}'/{balance.UnitOfMeasure.Name}");
        }

        await _receiptDocumentRepository.RemoveAsync(request.Id);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(_mapper.Map<ReceiptDto>(document));
    }
}