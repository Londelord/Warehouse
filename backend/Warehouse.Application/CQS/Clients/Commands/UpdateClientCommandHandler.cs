using AutoMapper;
using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Interfaces;
using Warehouse.Domain.Repositories;
using Warehouse.Domain.ValueObjects;

namespace Warehouse.Application.CQS.Clients.Commands;

public class UpdateClientCommandHandler : IRequestHandler<UpdateClientCommand, Result<GetClientDto>>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClientRepository _clientRepository;

    public UpdateClientCommandHandler(IMapper mapper, IUnitOfWork unitOfWork, IClientRepository clientRepository)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
        _clientRepository = clientRepository;
    }

    public async Task<Result<GetClientDto>> Handle(UpdateClientCommand request, CancellationToken cancellationToken)
    {
        var addressResult = Address.Create(request.Address);

        if (addressResult.IsFailure)
            return Result.Failure<GetClientDto>(addressResult.Error);

        var status = request.IsActive ? ClientStatus.Active : ClientStatus.Archived;
        
        var clientResult = Client.Create(request.Name, addressResult.Value, status);

        if (clientResult.IsFailure)
            return Result.Failure<GetClientDto>(clientResult.Error);

        var client = clientResult.Value;
        client.SetId(request.Id);

        var updated = await _clientRepository.UpdateAsync(client);

        if (updated.IsFailure)
            return Result.Failure<GetClientDto>(updated.Error);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(_mapper.Map<GetClientDto>(updated.Value));
    }
}