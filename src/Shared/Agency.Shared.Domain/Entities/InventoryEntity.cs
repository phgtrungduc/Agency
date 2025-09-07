using System.ComponentModel.DataAnnotations;

namespace Agency.Shared.Domain.Entities;

public class InventoryEntity : BaseTenantEntity
{
    [Required]
    [MaxLength(100)]
    public string Type { get; set; } = string.Empty;
    
    public string? Metadata { get; set; } // JSON for flexible attributes
    
    [MaxLength(50)]
    public string Status { get; set; } = "active";
    
    [Required]
    public Guid PostedBy { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Domain { get; set; } = string.Empty; // 'real_estate', 'import_export', etc.
    
    // Navigation Properties
    public virtual UserEntity? PostedByUser { get; set; }
    public virtual ICollection<InventoryAttributeEntity> Attributes { get; set; } = new List<InventoryAttributeEntity>();
    public virtual ICollection<TransactionEntity> Transactions { get; set; } = new List<TransactionEntity>();
    
    // Domain-specific navigation properties
    public virtual PropertyEntity? Property { get; set; }
    public virtual ProductEntity? Product { get; set; }
}

public class InventoryAttributeEntity : BaseEntity
{
    [Required]
    public Guid InventoryId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Key { get; set; } = string.Empty;
    
    public string? Value { get; set; }
    
    [MaxLength(50)]
    public string? Type { get; set; } // string, number, boolean, date, etc.
    
    // Navigation Properties
    public virtual InventoryEntity? Inventory { get; set; }
}
