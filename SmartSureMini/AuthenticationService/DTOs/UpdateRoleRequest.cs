using System.ComponentModel.DataAnnotations;

namespace AuthenticationService.DTOs;

public class UpdateRoleRequest
{
    [Required]
    public string Role { get; set; } = string.Empty;
}
