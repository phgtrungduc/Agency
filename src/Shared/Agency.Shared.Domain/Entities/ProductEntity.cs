using System.ComponentModel.DataAnnotations;

namespace Agency.Shared.Domain.Entities;

public class ProductEntity : BaseEntity
{
    [Required]
    public Guid InventoryId { get; set; }
    
    [MaxLength(100)]
    public string? Sku { get; set; }
    
    [MaxLength(255)]
    public string? Origin { get; set; }
    
    public string? Specifications { get; set; } // JSON for product specifications
    
    [MaxLength(50)]
    public string? Unit { get; set; }
    
    public decimal? UnitPrice { get; set; }
    
    public int? MinOrderQuantity { get; set; }
    
    public int? LeadTime { get; set; } // in days
    
    public string? Certifications { get; set; } // JSON for certifications
    
    // Navigation Properties
    public virtual InventoryEntity? Inventory { get; set; }
    public virtual ICollection<ProductAttributeEntity> Attributes { get; set; } = new List<ProductAttributeEntity>();
    public virtual ICollection<ShipmentEntity> Shipments { get; set; } = new List<ShipmentEntity>();
}

public class ProductAttributeEntity : BaseEntity
{
    [Required]
    public Guid ProductId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Key { get; set; } = string.Empty;
    
    public string? Value { get; set; }
    
    [MaxLength(50)]
    public string? Unit { get; set; }
    
    public bool IsSearchable { get; set; } = false;
    
    public bool IsFilterable { get; set; } = false;
    
    public bool IsComparable { get; set; } = false;
    
    public int SortOrder { get; set; } = 0;
    
    // Navigation Properties
    public virtual ProductEntity? Product { get; set; }
}

public class SupplierEntity : BaseTenantEntity
{
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(255)]
    public string? ContactPerson { get; set; }
    
    [MaxLength(255)]
    public string? Email { get; set; }
    
    [MaxLength(20)]
    public string? Phone { get; set; }
    
    public string? Address { get; set; }
    
    public decimal? Rating { get; set; }
    
    [MaxLength(100)]
    public string? Category { get; set; }
    
    public string? PaymentTerms { get; set; }
    
    // Navigation Properties
    public virtual ICollection<ShipmentEntity> Shipments { get; set; } = new List<ShipmentEntity>();
}
