using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PolicyService.DTOs;
using PolicyService.Exceptions;
using PolicyService.Models;
using PolicyService.Services;

namespace PolicyService.Controllers;

[ApiController]
[Route("api/policies")]
[Authorize]
public class PoliciesController(IPolicyService policyService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<PolicyResponse>> Create([FromBody] CreatePolicyRequest request, CancellationToken cancellationToken)
    {
        var response = await policyService.CreateAsync(GetUserId(), request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<PolicyResponse>>> GetMine(CancellationToken cancellationToken)
    {
        var response = await policyService.GetByCurrentUserAsync(GetUserId(), cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PolicyResponse>> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await policyService.GetByIdAsync(id, GetUserId(), IsAdmin(), cancellationToken);
        return Ok(response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PolicyResponse>> Update([FromRoute] int id, [FromBody] UpdatePolicyRequest request, CancellationToken cancellationToken)
    {
        var response = await policyService.UpdateAsync(id, GetUserId(), IsAdmin(), request, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        await policyService.DeleteAsync(id, GetUserId(), IsAdmin(), cancellationToken);
        return NoContent();
    }

    [HttpGet("type/{type}")]
    public async Task<ActionResult<IReadOnlyCollection<PolicyResponse>>> GetByType([FromRoute] string type, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<PolicyType>(type, true, out var policyType))
        {
            throw new InvalidPolicyTypeException(type);
        }

        var response = await policyService.GetByTypeAsync(policyType, cancellationToken);
        return Ok(response);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<IReadOnlyCollection<PolicyResponse>>> GetByStatus([FromRoute] string status, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<PolicyStatus>(status, true, out var policyStatus))
        {
            throw new InvalidPolicyStatusException(status);
        }

        var response = await policyService.GetByStatusAsync(policyStatus, cancellationToken);
        return Ok(response);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyCollection<PolicyResponse>>> Search([FromQuery] string keyword, CancellationToken cancellationToken)
    {
        var response = await policyService.SearchAsync(keyword ?? string.Empty, cancellationToken);
        return Ok(response);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<IReadOnlyCollection<PolicyResponse>>> GetByUserId([FromRoute] int userId, CancellationToken cancellationToken)
    {
        var response = await policyService.GetByUserIdAsync(userId, cancellationToken);
        return Ok(response);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<PolicyResponse>> ChangeStatus([FromRoute] int id, [FromBody] UpdatePolicyStatusRequest request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<PolicyStatus>(request.Status, true, out var status))
        {
            throw new InvalidPolicyStatusException(request.Status);
        }

        var response = await policyService.ChangeStatusAsync(id, GetUserId(), IsAdmin(), status, cancellationToken);
        return Ok(response);
    }

    private int GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.FindFirstValue(ClaimTypes.Name)
                    ?? User.FindFirstValue("sub");

        if (!int.TryParse(value, out var userId))
        {
            throw new UnauthorizedAccessException("User id claim is missing.");
        }

        return userId;
    }

    private bool IsAdmin()
    {
        return User.IsInRole("Admin");
    }
}
