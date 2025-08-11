using AutoMapper;
using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Aggregates;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Interfaces;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.ShipmentDocuments.Commands;

public class
    CreateShipmentDocumentCommandHandler : IRequestHandler<CreateShipmentDocumentCommand,
    Result<GetShipmentDocumentDto>>
{
    private readonly IShipmentDocumentRepository _shipmentRepository;
    private readonly IClientRepository _clientRepository;
    private readonly IResourceRepository _resourceRepository;
    private readonly IUnitOfMeasureRepository _unitRepository;
    private readonly IBalanceRepository _balanceRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateShipmentDocumentCommandHandler(
        IShipmentDocumentRepository shipmentRepository,
        IClientRepository clientRepository,
        IResourceRepository resourceRepository,
        IUnitOfMeasureRepository unitRepository,
        IBalanceRepository balanceRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _shipmentRepository = shipmentRepository;
        _clientRepository = clientRepository;
        _resourceRepository = resourceRepository;
        _unitRepository = unitRepository;
        _balanceRepository = balanceRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<GetShipmentDocumentDto>> Handle(CreateShipmentDocumentCommand request,
        CancellationToken cancellationToken)
    {
        if (request.Resources.Count == 0)
            return Result.Failure<GetShipmentDocumentDto>("Shipment document cannot be empty");

        var existing = await _shipmentRepository.GetByNumberAsync(request.Number);
        if (existing != null)
            return Result.Failure<GetShipmentDocumentDto>($"Shipment with number {request.Number} already exists");

        var client = await _clientRepository.GetByNameAsync(request.ClientName);
        if (client == null)
            return Result.Failure<GetShipmentDocumentDto>($"Client '{request.ClientName}' not found");

        if (client.Status != ClientStatus.Active)
            return Result.Failure<GetShipmentDocumentDto>(
                $"Client '{request.ClientName}' is archived and cannot be selected");

        var createResult = ShipmentDocument.Create(request.Number, client, request.Date ?? DateTime.UtcNow,
            ShipmentStatus.Unsigned);

        if (createResult.IsFailure)
            return Result.Failure<GetShipmentDocumentDto>(createResult.Error);

        var items = new List<ShipmentResource>();
        foreach (var i in request.Resources)
        {
            var res = await _resourceRepository.GetByNameAsync(i.ResourceName);

            if (res == null)
                return Result.Failure<GetShipmentDocumentDto>($"Resource '{i.ResourceName}' not found");
            
            if (res.Status != ResourceStatus.Active)
                return Result.Failure<GetShipmentDocumentDto>(
                    $"Resource '{i.ResourceName}' is archived and cannot be selected");

            var uom = await _unitRepository.GetByNameAsync(i.UnitOfMeasureName);

            if (uom == null)
                return Result.Failure<GetShipmentDocumentDto>($"Unit of measure '{i.UnitOfMeasureName}' not found");

            if (uom.Status != UnitOfMeasureStatus.Active)
                return Result.Failure<GetShipmentDocumentDto>(
                    $"Unit of measure '{i.UnitOfMeasureName}' is archived and cannot be selected");

            var sr = ShipmentResource.Create(res, uom, i.Quantity);
            if (sr.IsFailure)
                return Result.Failure<GetShipmentDocumentDto>(sr.Error);

            items.Add(sr.Value);
        }

        var doc = createResult.Value;
        doc.AddRange(items);

        await _shipmentRepository.AddAsync(doc);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(_mapper.Map<GetShipmentDocumentDto>(doc));
    }
}