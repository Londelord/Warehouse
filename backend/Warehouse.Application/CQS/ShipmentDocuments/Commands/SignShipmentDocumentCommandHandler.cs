using AutoMapper;
using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Interfaces;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.ShipmentDocuments.Commands;

public class
    SignShipmentDocumentCommandHandler : IRequestHandler<SignShipmentDocumentCommand, Result<GetShipmentDocumentDto>>
{
    private readonly IShipmentDocumentRepository _shipmentRepository;
    private readonly IBalanceRepository _balanceRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SignShipmentDocumentCommandHandler(IShipmentDocumentRepository shipmentRepository,
        IBalanceRepository balanceRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _shipmentRepository = shipmentRepository;
        _balanceRepository = balanceRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<GetShipmentDocumentDto>> Handle(SignShipmentDocumentCommand request,
        CancellationToken cancellationToken)
    {
        var document = await _shipmentRepository.GetWithResourcesByNumberAsync(request.Number);
        if (document == null)
            return Result.Failure<GetShipmentDocumentDto>("Shipment not found");

        if (document.Status == ShipmentStatus.Signed)
            return Result.Failure<GetShipmentDocumentDto>("Shipment already signed");

        foreach (var r in document.Resources)
        {
            var ok = await _balanceRepository.TryDecreaseAsync(r.Resource.Id, r.UnitOfMeasure.Id, r.Quantity);
            if (!ok)
                return Result.Failure<GetShipmentDocumentDto>(
                    $"Insufficient balance for resource '{r.Resource.Name}'/{r.UnitOfMeasure.Name}");
        }

        await _shipmentRepository.SetStatusAsync(request.Number, ShipmentStatus.Signed);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(_mapper.Map<GetShipmentDocumentDto>(document));
    }
}