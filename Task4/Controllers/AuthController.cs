using MediatR;
using Microsoft.AspNetCore.Mvc;
using Task4.Application.Core.Commands;

namespace Task4.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserCommand command, CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);

        return Ok(new { message = "Registered. Confirmation email sent." });
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResult>> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return Ok(result);
    }

    [HttpGet("confirm")]
    public async Task<IActionResult> Confirm([FromQuery] string email, [FromQuery] string token, CancellationToken cancellationToken)
    {
        await _mediator.Send(new ConfirmEmailCommand(email, token), cancellationToken);

        return Ok(new { message = "Email confirmed." });
    }
}
