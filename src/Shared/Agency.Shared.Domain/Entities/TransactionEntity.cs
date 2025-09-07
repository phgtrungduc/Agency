using System.ComponentModel.DataAnnotations;

namespace Agency.Shared.Domain.Entities;

public class TransactionEntity : BaseTenantEntity
{
    public Guid? InventoryId { get; set; }
    
    public Guid? CustomerId { get; set; }
    
    [Required]
    public Guid BrokerId { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "initiated";
    
    public Guid? WorkflowId { get; set; }
    
    public string? Metadata { get; set; } // JSON for transaction-specific data
    
    // Navigation Properties
    public virtual InventoryEntity? Inventory { get; set; }
    public virtual CustomerEntity? Customer { get; set; }
    public virtual UserEntity? Broker { get; set; }
    public virtual WorkflowEntity? Workflow { get; set; }
    public virtual ICollection<TransactionActivityEntity> Activities { get; set; } = new List<TransactionActivityEntity>();
    
    // Domain-specific navigation properties
    public virtual PropertyTransactionEntity? PropertyTransaction { get; set; }
}

public class TransactionActivityEntity : BaseEntity
{
    [Required]
    public Guid TransactionId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string ActivityType { get; set; } = string.Empty;
    
    public string? Metadata { get; set; } // JSON for activity details
    
    // Navigation Properties
    public virtual TransactionEntity? Transaction { get; set; }
}
