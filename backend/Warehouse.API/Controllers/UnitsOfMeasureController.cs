using MediatR;
using Microsoft.AspNetCore.Mvc;
using Warehouse.Application.CQS.UnitsOfMeasure.Commands;
using Warehouse.Application.CQS.UnitsOfMeasure.Queries;
using Warehouse.Application.DTOs;

namespace Warehouse.API.Controllers;

[ApiController]
[Route("[controller]")]
public class UnitsOfMeasureController : ControllerBase
{
    private readonly IMediator _mediator;

    public UnitsOfMeasureController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<GetUnitOfMeasureDto>>> GetAllUom([FromQuery] GetAllUomQuery request)
    {
        return Ok(await _mediator.Send(request));
    }

    [HttpPost]
    public async Task<ActionResult<GetUnitOfMeasureDto>> CreateUnitOfMeasure(
        [FromBody] CreateUnitOfMeasureCommand request, CancellationToken ct)
    {
        var result = await _mediator.Send(request, ct);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return Ok(result.Value);
    }

    [HttpPut]
    public async Task<ActionResult<GetUnitOfMeasureDto>> UpdateUnitOfMeasure(
        [FromBody] UpdateUnitOfMeasureCommand request, CancellationToken ct)
    {
        var result = await _mediator.Send(request, ct);
        
        if (result.IsFailure)
            return BadRequest(result.Error);
        
        return Ok(result.Value);
    }

    [HttpDelete]
    public async Task<ActionResult<GetUnitOfMeasureDto>> DeleteUnitOfMeasure(
        [FromQuery] DeleteUnitOfMeasureCommand request, CancellationToken ct)
    {
        var result = await _mediator.Send(request, ct);
        
        if (result.IsFailure)
            return BadRequest(result.Error);
        
        return Ok(result.Value);
    }
}