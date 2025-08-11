using MediatR;
using Microsoft.AspNetCore.Mvc;
using Warehouse.Application.CQS.ShipmentDocuments.Commands;
using Warehouse.Application.CQS.ShipmentDocuments.Queries;
using Warehouse.Application.DTOs;

namespace Warehouse.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ShipmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ShipmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<GetShipmentDocumentDto>> Create([FromBody] CreateShipmentDocumentCommand command,
        CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return Ok(result.Value);
    }

    [HttpPost("sign")]
    public async Task<ActionResult<GetShipmentDocumentDto>> Sign([FromBody] SignShipmentDocumentCommand command,
        CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return Ok(result.Value);
    }

    [HttpPost("recall")]
    public async Task<ActionResult<GetShipmentDocumentDto>> Recall([FromBody] RecallShipmentDocumentCommand command,
        CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return Ok(result.Value);
    }

    [HttpGet]
    public async Task<ActionResult<List<GetShipmentDocumentDto>>> Get([FromQuery] GetAllShipmentsQuery query,
        CancellationToken ct)
    {
        var list = await _mediator.Send(query, ct);
        return Ok(list);
    }

    [HttpPut]
    public async Task<ActionResult<GetShipmentDocumentDto>> Update([FromBody] UpdateShipmentDocumentCommand command,
        CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        
        if (result.IsFailure)
            return BadRequest(result.Error);
        
        return Ok(result.Value);
    }

    [HttpDelete]
    public async Task<ActionResult<GetShipmentDocumentDto>> Delete([FromQuery] DeleteShipmentDocumentCommand command,
        CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        
        if (result.IsFailure)
            return BadRequest(result.Error);
        
        return Ok(result.Value);
    }
}