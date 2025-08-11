using MediatR;
using Microsoft.AspNetCore.Mvc;
using Warehouse.Application.CQS.Balances.Queries;
using Warehouse.Application.CQS.Resources.Commands;
using Warehouse.Application.CQS.Resources.Queries;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Entities;

namespace Warehouse.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ResourcesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ResourcesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<long>> CreateResource([FromBody] CreateResourceCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return Ok(result.Value);
    }

    [HttpGet]
    public async Task<ActionResult<List<Resource>>> GetAllResources([FromQuery] GetAllResourcesQuery query, CancellationToken ct)
    {
        return Ok(await _mediator.Send(query, ct));
    }

    [HttpPut]
    public async Task<ActionResult<Resource>> UpdateResource([FromBody] UpdateResourceCommand command,
        CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return Ok(result.Value);
    }

    [HttpDelete]
    public async Task<ActionResult<Resource>> DeleteResource([FromQuery] DeleteResourceCommand command,
        CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        if (result.IsFailure)
            return BadRequest(result.Error);

        return Ok(result.Value);
    }
}