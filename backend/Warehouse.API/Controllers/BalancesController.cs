using MediatR;
using Microsoft.AspNetCore.Mvc;
using Warehouse.Application.CQS.Balances.Queries;
using Warehouse.Application.DTOs;

namespace Warehouse.API.Controllers;

[ApiController]
[Route("[controller]")]
public class BalancesController : ControllerBase
{
    private readonly IMediator _mediator;

    public BalancesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<GetBalanceDto>>> Get([FromQuery] GetAllBalancesQuery query)
    {
        var namesCount = (query.ResourceNames?.Count ?? 0) + (query.UnitOfMeasureNames?.Count ?? 0);
        if (namesCount > 100)
            return BadRequest("Too many filters. Max - 100");
        
        var balances = await _mediator.Send(query);
        return Ok(balances);
    }
}