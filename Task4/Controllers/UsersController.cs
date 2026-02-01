using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Task4.Application.Core.Commands;
using Task4.Application.Core.Queries;
using Task4.Application.DTOs;

namespace Task4.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public sealed class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<GetUsersResult> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = "", CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetUsersQuery(page, pageSize, search), cancellationToken);

        return result;
    }

    [HttpPost("block")]
    public async Task<IActionResult> Block([FromBody] BulkIdsDto dto, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new BlockUsersCommand(dto.Ids), cancellationToken);

        return Ok(new { result });
    }

    [HttpPost("unblock")]
    public async Task<IActionResult> Unblock([FromBody] BulkIdsDto dto, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new UnblockUsersCommand(dto.Ids), cancellationToken);

        return Ok(new { result });
    }

    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] BulkIdsDto dto, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteUsersCommand(dto.Ids), cancellationToken);

        return Ok(new { result });
    }

    [HttpPost("delete-unverified")]
    public async Task<IActionResult> DeleteUnverified(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteUnverifiedUsersCommand(), cancellationToken);

        return Ok(new { result });
    }
}