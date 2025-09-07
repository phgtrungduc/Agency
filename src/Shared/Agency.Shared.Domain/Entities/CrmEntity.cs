using System.ComponentModel.DataAnnotations;

namespace Agency.Shared.Domain.Entities;

public class CrmEntity : BaseTenantEntity
{
    [Required]
    public Guid CustomerId { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string LeadStatus { get; set; } = "new";
    
    [MaxLength(100)]
    public string? LeadSource { get; set; }
    
    [MaxLength(20)]
    public string Priority { get; set; } = "medium";
    
    public string? Notes { get; set; }
    
    public DateTime? FollowUpDate { get; set; }
    
    // Navigation Properties
    public virtual CustomerEntity? Customer { get; set; }
    public virtual ICollection<CrmActivityEntity> Activities { get; set; } = new List<CrmActivityEntity>();
}

public class CrmActivityEntity : BaseEntity
{
    [Required]
    public Guid CrmId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Type { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public DateTime? DueDate { get; set; }
    
    public bool Completed { get; set; } = false;
    
    // Navigation Properties
    public virtual CrmEntity? Crm { get; set; }
}
