using CSharpFunctionalExtensions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Warehouse.Application.CQS.Clients.Commands;
using Warehouse.Application.CQS.Clients.Queries;
using Warehouse.Application.DTOs;

namespace Warehouse.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ClientsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClientsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<CreateClientDto>> CreateClient(CreateClientCommand command, CancellationToken token)
    {
        var result = await _mediator.Send(command, token);
        
        if (result.IsFailure)
            return BadRequest(result.Error);
        
        return Created(string.Empty, result.Value);
    }

    [HttpGet]
    public async Task<ActionResult<List<GetClientDto>>> GetAllClients([FromQuery] GetAllClientsQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (result.IsFailure)
            return BadRequest(result.Error);
        
        return Ok(result.Value);
    }

    [HttpPut]
    public async Task<ActionResult<GetClientDto>> UpdateClient(UpdateClientCommand command, CancellationToken token)
    {
        var result = await _mediator.Send(command, token);
        
        if (result.IsFailure)
            return BadRequest(result.Error);
        
        return Ok(result.Value);
    }

    [HttpDelete]
    public async Task<ActionResult<GetClientDto>> DeleteClient([FromQuery] DeleteClientCommand command, CancellationToken token)
    {
        var result = await _mediator.Send(command, token);
        
        if (result.IsFailure)
            return BadRequest(result.Error);
        
        return Ok(result.Value);
    }
}