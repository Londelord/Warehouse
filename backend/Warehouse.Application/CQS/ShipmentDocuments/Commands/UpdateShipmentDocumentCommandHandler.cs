using AutoMapper;
using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Interfaces;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.ShipmentDocuments.Commands;

public class
    UpdateShipmentDocumentCommandHandler : IRequestHandler<UpdateShipmentDocumentCommand,
    Result<GetShipmentDocumentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IShipmentDocumentRepository _shipmentDocumentRepository;
    private readonly IBalanceRepository _balanceRepository;
    private readonly IClientRepository _clientRepository;
    private readonly IMapper _mapper;

    public UpdateShipmentDocumentCommandHandler(IUnitOfWork unitOfWork,
        IShipmentDocumentRepository shipmentDocumentRepository,
        IBalanceRepository balanceRepository,
        IMapper mapper,
        IClientRepository clientRepository)
    {
        _unitOfWork = unitOfWork;
        _shipmentDocumentRepository = shipmentDocumentRepository;
        _balanceRepository = balanceRepository;
        _mapper = mapper;
        _clientRepository = clientRepository;
    }

    public async Task<Result<GetShipmentDocumentDto>> Handle(UpdateShipmentDocumentCommand request,
        CancellationToken cancellationToken)
    {
        var document = await _shipmentDocumentRepository.GetByIdAsync(request.Id);

        if (document == null)
            return Result.Failure<GetShipmentDocumentDto>($"Shipment document with id {request.Id} not found");

        if (document.Status == ShipmentStatus.Signed)
            return Result.Failure<GetShipmentDocumentDto>("Shipment document already signed");
        
        var client = await _clientRepository.GetByNameAsync(request.Client);
        
        if (client == null)
            return Result.Failure<GetShipmentDocumentDto>($"Client \"{request.Client}\" not found");
        
        if (client.Status == ClientStatus.Archived)
            return Result.Failure<GetShipmentDocumentDto>($"Client \"{client.Name}\" already archived");

        var balances = await _balanceRepository.GetAllAsync();

        foreach (var resource in request.Resources)
        {
            var res = document.Resources.FirstOrDefault(sr =>
                sr.Resource.Name == resource.ResourceName && sr.UnitOfMeasure.Name == resource.UnitOfMeasureName);

            if (res == null)
                return Result.Failure<GetShipmentDocumentDto>(
                    $"Shipment resource {resource.ResourceName}/{resource.UnitOfMeasureName} not found");

            var currentBalance = balances.First(b =>
                b.Resource.Name == res.Resource.Name && b.UnitOfMeasure.Name == res.UnitOfMeasure.Name);

            if (currentBalance.Quantity < resource.Quantity)
                return Result.Failure<GetShipmentDocumentDto>(
                    $"Insufficient balance for resource '{res.Resource.Name}'/{res.UnitOfMeasure.Name} to remove from document");

            res.UpdateQuantity(resource.Quantity);
        }

        var updateNumberResult = document.UpdateNumber(request.Number);
        
        if (updateNumberResult.IsFailure)
            return Result.Failure<GetShipmentDocumentDto>(updateNumberResult.Error);
        
        var updateClientNameResult = document.Client.UpdateName(request.Client);
        
        if (updateClientNameResult.IsFailure)
            return Result.Failure<GetShipmentDocumentDto>(updateClientNameResult.Error);
        
        await _shipmentDocumentRepository.UpdateAsync(document);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(_mapper.Map<GetShipmentDocumentDto>(document));
    }
}