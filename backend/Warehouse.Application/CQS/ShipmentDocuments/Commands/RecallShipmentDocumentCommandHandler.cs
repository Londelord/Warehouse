using AutoMapper;
using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Interfaces;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.ShipmentDocuments.Commands;

public class
    RecallShipmentDocumentCommandHandler : IRequestHandler<RecallShipmentDocumentCommand,
    Result<GetShipmentDocumentDto>>
{
    private readonly IShipmentDocumentRepository _shipmentRepository;
    private readonly IBalanceRepository _balanceRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RecallShipmentDocumentCommandHandler(IShipmentDocumentRepository shipmentRepository,
        IBalanceRepository balanceRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _shipmentRepository = shipmentRepository;
        _balanceRepository = balanceRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<GetShipmentDocumentDto>> Handle(RecallShipmentDocumentCommand request,
        CancellationToken cancellationToken)
    {
        var document = await _shipmentRepository.GetWithResourcesByNumberAsync(request.Number);
        if (document == null)
            return Result.Failure<GetShipmentDocumentDto>("Shipment not found");

        if (document.Status != ShipmentStatus.Signed)
            return Result.Failure<GetShipmentDocumentDto>("Only signed shipments can be recalled");

        foreach (var sr in document.Resources)
        {
            await _balanceRepository.IncreaseAsync(sr.Resource.Id, sr.UnitOfMeasure.Id, sr.Quantity);
        }

        await _shipmentRepository.SetStatusAsync(request.Number, ShipmentStatus.Unsigned);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(_mapper.Map<GetShipmentDocumentDto>(document));
    }
}