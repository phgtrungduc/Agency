using System.ComponentModel.DataAnnotations;

namespace Agency.Shared.Domain.Entities;

public class WorkflowEntity : BaseTenantEntity
{
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    [MaxLength(50)]
    public string Status { get; set; } = "active";
    
    // Navigation Properties
    public virtual ICollection<WorkflowStageEntity> Stages { get; set; } = new List<WorkflowStageEntity>();
    public virtual ICollection<TransactionEntity> Transactions { get; set; } = new List<TransactionEntity>();
}

public class WorkflowStageEntity : BaseEntity
{
    [Required]
    public Guid WorkflowId { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    
    public int Order { get; set; }
    
    public string? Requirements { get; set; } // JSON for stage requirements
    
    public bool AutoAdvance { get; set; } = false;
    
    // Navigation Properties
    public virtual WorkflowEntity? Workflow { get; set; }
}
