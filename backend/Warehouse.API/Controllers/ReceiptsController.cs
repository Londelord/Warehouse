using MediatR;
using Microsoft.AspNetCore.Mvc;
using Warehouse.Application.CQS.ReceiptDocuments.Commands;
using Warehouse.Application.CQS.ReceiptDocuments.Queries;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Aggregates;

namespace Warehouse.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ReceiptsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReceiptsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<ReceiptDocument>> CreateDocument([FromBody] CreateReceiptDocumentCommand command,
        CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        
        if (result.IsFailure)
            return BadRequest(result.Error);
        
        return Ok(result.Value);
    }
    
    [HttpGet]
    public async Task<ActionResult<List<ReceiptDto>>> GetReceipts([FromQuery] GetAllReceiptsQuery query,
        CancellationToken ct)
    {
        var list = await _mediator.Send(query, ct);
        return Ok(list);
    }

    [HttpPut]
    public async Task<ActionResult<ReceiptDto>> UpdateDocument([FromBody] UpdateReceiptDocumentCommand command,
        CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        
        if (result.IsFailure)
            return BadRequest(result.Error);
        
        return Ok(result.Value);
    }

    [HttpDelete]
    public async Task<ActionResult<ReceiptDto>> DeleteDocument([FromQuery] DeleteReceiptDocumentCommand command,
        CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        
        if (result.IsFailure)
            return BadRequest(result.Error);
        
        return Ok(result.Value);
    }
}