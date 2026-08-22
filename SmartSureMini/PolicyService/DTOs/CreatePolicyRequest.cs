using System.ComponentModel.DataAnnotations;

namespace PolicyService.DTOs;

public class CreatePolicyRequest
{
    [Required]
    [MaxLength(50)]
    public string PolicyNumber { get; set; } = string.Empty;

    [Required]
    public string PolicyType { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal Premium { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal CoverageAmount { get; set; }

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
