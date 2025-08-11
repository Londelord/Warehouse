using AutoMapper;
using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Interfaces;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.Clients.Commands;

public class DeleteClientCommandHandler : IRequestHandler<DeleteClientCommand, Result<GetClientDto>>
{
    private readonly IClientRepository _clientRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public DeleteClientCommandHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _clientRepository = clientRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<GetClientDto>> Handle(DeleteClientCommand request, CancellationToken cancellationToken)
    {
        if (await _clientRepository.GetByIdAsync(request.Id) == null)
            return Result.Failure<GetClientDto>($"Client with id {request.Id} not found");
        
        if (await _clientRepository.FindUsageByIdAsync(request.Id))
            return Result.Failure<GetClientDto>($"Client with id {request.Id} is used");
        
        var result = await _clientRepository.DeleteAsync(request.Id);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
         
        return Result.Success(_mapper.Map<GetClientDto>(result));
    }
}