using System.ComponentModel.DataAnnotations;

namespace Agency.Shared.Domain.Entities;

public class MarketingEntity : BaseTenantEntity
{
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string Type { get; set; } = string.Empty; // campaign, email, social_media, etc.
    
    [MaxLength(50)]
    public string Status { get; set; } = "draft";
    
    public DateTime? StartDate { get; set; }
    
    public DateTime? EndDate { get; set; }
    
    public decimal? Budget { get; set; }
    
    // Navigation Properties
    public virtual ICollection<MarketingItemEntity> Items { get; set; } = new List<MarketingItemEntity>();
}

public class MarketingItemEntity : BaseEntity
{
    [Required]
    public Guid CampaignId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Type { get; set; } = string.Empty; // post, ad, email, etc.
    
    public string? Content { get; set; }
    
    [MaxLength(50)]
    public string Status { get; set; } = "draft";
    
    public string? Metrics { get; set; } // JSON for performance metrics
    
    // Navigation Properties
    public virtual MarketingEntity? Campaign { get; set; }
}
