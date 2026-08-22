using PolicyService.Models;

namespace PolicyService.DTOs;

public class PolicyResponse
{
    public int Id { get; set; }
    public string PolicyNumber { get; set; } = string.Empty;
    public int UserId { get; set; }
    public PolicyType PolicyType { get; set; }
    public decimal Premium { get; set; }
    public decimal CoverageAmount { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public PolicyStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
