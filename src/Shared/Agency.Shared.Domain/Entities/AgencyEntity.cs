using System.ComponentModel.DataAnnotations;

namespace Agency.Shared.Domain.Entities;

public class AgencyEntity : BaseAuditableEntity
{
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Address { get; set; }
    
    [MaxLength(20)]
    public string? Phone { get; set; }
    
    [MaxLength(100)]
    public string? BusinessDomain { get; set; }
    
    public string? Settings { get; set; } // JSON
    
    public bool IsActive { get; set; } = true;
    
    // Navigation Properties
    public virtual ICollection<UserEntity> Users { get; set; } = new List<UserEntity>();
    public virtual ICollection<InventoryEntity> Inventories { get; set; } = new List<InventoryEntity>();
    public virtual ICollection<CustomerEntity> Customers { get; set; } = new List<CustomerEntity>();
    public virtual ICollection<TransactionEntity> Transactions { get; set; } = new List<TransactionEntity>();
}
