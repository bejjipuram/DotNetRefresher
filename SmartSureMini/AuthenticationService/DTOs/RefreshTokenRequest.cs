using System.ComponentModel.DataAnnotations;

namespace AuthenticationService.DTOs;

public class RefreshTokenRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
