using FinCoTrack.Api.Contracts.User;
using FinCoTrack.Application.Users.Registration.Abstractions;
using FinCoTrack.Application.Users.Registration.Commands;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinCoTrack.Api.Controllers;

[ApiController]
[Route("api/users")]
[AllowAnonymous]
public sealed class UsersController : ControllerBase
{
    private readonly IUserRegistrationService _registrationService;
    private readonly IAntiforgery _antiforgery;

    public UsersController(IUserRegistrationService registrationService, IAntiforgery antiforgery)
    {
        _registrationService = registrationService;
        _antiforgery = antiforgery;
    }

    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(RegisterUserRequest request)
    {
        if (!await _antiforgery.IsRequestValidAsync(HttpContext))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Token antifalsificación ausente o inválido.",
                Status = StatusCodes.Status401Unauthorized
            });
        }

        var command = new RegisterUserCommand(
            request.Name,
            request.LastName,
            request.NickName,
            request.Email,
            request.Password
         );

        var result = await _registrationService.RegisterAsync(command);
        if (!result.Succeeded)
        {
            var errors = result.Errors
                .GroupBy(error => error.Field)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.Description).ToArray());

            return BadRequest(new ValidationProblemDetails(errors));
        }

        return StatusCode(StatusCodes.Status201Created, new
        {
            message = "La cuenta se creó correctamente."
        });
    }
}
