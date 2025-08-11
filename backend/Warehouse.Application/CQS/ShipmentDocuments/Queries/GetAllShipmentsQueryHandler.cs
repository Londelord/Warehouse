using AutoMapper;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.ShipmentDocuments.Queries;

public class GetAllShipmentsQueryHandler : IRequestHandler<GetAllShipmentsQuery, List<GetShipmentDocumentDto>>
{
    private readonly IShipmentDocumentRepository _repository;
    private readonly IMapper _mapper;

    public GetAllShipmentsQueryHandler(IShipmentDocumentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<GetShipmentDocumentDto>> Handle(GetAllShipmentsQuery request,
        CancellationToken cancellationToken)
    {
        var shipments = await _repository.GetAllAsync(
            request.From,
            request.To,
            request.Numbers,
            request.ClientNames,
            request.ResourceNames,
            request.UnitOfMeasureNames);

        return _mapper.Map<List<GetShipmentDocumentDto>>(shipments);
    }
}