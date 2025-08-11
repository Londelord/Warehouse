using AutoMapper;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.CQS.UnitsOfMeasure.Queries;

public class GetAllUomQueryHandler : IRequestHandler<GetAllUomQuery, List<GetUnitOfMeasureDto>>
{
    private readonly IUnitOfMeasureRepository _unitOfMeasureRepository;
    private readonly IMapper _mapper;

    public GetAllUomQueryHandler(IUnitOfMeasureRepository unitOfMeasureRepository, IMapper mapper)
    {
        _unitOfMeasureRepository = unitOfMeasureRepository;
        _mapper = mapper;
    }

    public async Task<List<GetUnitOfMeasureDto>> Handle(GetAllUomQuery request, CancellationToken cancellationToken)
    {
        var uoms = await _unitOfMeasureRepository.GetAllAsync(request.Archived);
        return _mapper.Map<List<GetUnitOfMeasureDto>>(uoms);
    }
}