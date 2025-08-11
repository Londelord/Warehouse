using AutoMapper;
using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Interfaces;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.ShipmentDocuments.Commands;

public class
    DeleteShipmentDocumentCommandHandler : IRequestHandler<DeleteShipmentDocumentCommand,
    Result<GetShipmentDocumentDto>>
{
    private readonly IShipmentDocumentRepository _shipmentDocumentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public DeleteShipmentDocumentCommandHandler(IUnitOfWork unitOfWork,
        IMapper mapper, IShipmentDocumentRepository shipmentDocumentRepository)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _shipmentDocumentRepository = shipmentDocumentRepository;
    }

    public async Task<Result<GetShipmentDocumentDto>> Handle(DeleteShipmentDocumentCommand request,
        CancellationToken cancellationToken)
    {
        var document = await _shipmentDocumentRepository.GetByIdAsync(request.Id);

        if (document == null)
            return Result.Failure<GetShipmentDocumentDto>($"Shipment document with id {request.Id} not found");

        if (document.Status == ShipmentStatus.Signed)
            return Result.Failure<GetShipmentDocumentDto>($"Shipment document with id {request.Id} is already signed");

        await _shipmentDocumentRepository.RemoveAsync(request.Id);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(_mapper.Map<GetShipmentDocumentDto>(document));
    }
}