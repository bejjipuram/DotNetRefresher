using System.ComponentModel.DataAnnotations;

namespace PolicyService.DTOs;

public class UpdatePolicyStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;
}
