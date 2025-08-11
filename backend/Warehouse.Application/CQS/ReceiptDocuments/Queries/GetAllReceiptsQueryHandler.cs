using AutoMapper;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.ReceiptDocuments.Queries;

public class GetAllReceiptsQueryHandler : IRequestHandler<GetAllReceiptsQuery, List<ReceiptDto>>
{
    private readonly IReceiptDocumentRepository _repository;
    private readonly IMapper _mapper;

    public GetAllReceiptsQueryHandler(IReceiptDocumentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ReceiptDto>> Handle(GetAllReceiptsQuery request, CancellationToken cancellationToken)
    {
        var receipts = await _repository.GetAllAsync(
            request.From,
            request.To,
            request.Numbers,
            request.ResourceNames,
            request.UnitOfMeasureNames);

        return _mapper.Map<List<ReceiptDto>>(receipts);
    }
}
