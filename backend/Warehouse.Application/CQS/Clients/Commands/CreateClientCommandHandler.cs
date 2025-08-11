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

public class CreateClientCommandHandler : IRequestHandler<CreateClientCommand, Result<CreateClientDto>>
{
    private readonly IClientRepository _clientRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateClientCommandHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _clientRepository = clientRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<CreateClientDto>> Handle(CreateClientCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<CreateClientDto>("Client name cannot be empty");

        var name = request.Name.Trim();
        
        var existingClient = await _clientRepository.GetByNameAsync(name);
        if (existingClient != null)
            return Result.Failure<CreateClientDto>($"Client with name '{name}' already exists");
        
        var address = Address.Create(request.Address);
        if (address.IsFailure)
            return Result.Failure<CreateClientDto>(address.Error);

        var client = Client.Create(name, address.Value, ClientStatus.Active);

        if (client.IsFailure)
            return Result.Failure<CreateClientDto>(client.Error);

        await _clientRepository.AddAsync(client.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        var dto = _mapper.Map<CreateClientDto>(client.Value);
        return Result.Success(dto);
    }
}