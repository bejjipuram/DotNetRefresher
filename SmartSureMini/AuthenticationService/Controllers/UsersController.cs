using AuthenticationService.DTOs;
using AuthenticationService.Exceptions;
using AuthenticationService.Models;
using AuthenticationService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationService.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController(IAuthService authService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<UserResponse>>> GetUsers(CancellationToken cancellationToken)
    {
        var users = await authService.GetUsersAsync(cancellationToken);
        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserResponse>> GetUserById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var user = await authService.GetUserByIdAsync(id, cancellationToken);
        return Ok(user);
    }

    [HttpPut("{id:int}/role")]
    public async Task<ActionResult<UserResponse>> UpdateRole([FromRoute] int id, [FromBody] UpdateRoleRequest request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<UserRole>(request.Role, true, out var role))
        {
            throw new InvalidRoleException(request.Role);
        }

        var user = await authService.UpdateRoleAsync(id, role, cancellationToken);
        return Ok(user);
    }
}
