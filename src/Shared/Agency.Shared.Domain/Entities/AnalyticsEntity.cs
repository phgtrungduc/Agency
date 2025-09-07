using System.ComponentModel.DataAnnotations;

namespace Agency.Shared.Domain.Entities;

public class AnalyticsEntity : BaseTenantEntity
{
    [Required]
    [MaxLength(100)]
    public string Type { get; set; } = string.Empty; // performance, sales, marketing, etc.
    
    public string? Metrics { get; set; } // JSON for metrics data
    
    [MaxLength(50)]
    public string Period { get; set; } = "daily"; // daily, weekly, monthly, yearly
    
    public decimal? Value { get; set; }
}
