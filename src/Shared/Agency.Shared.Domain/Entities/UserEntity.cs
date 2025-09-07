using System.ComponentModel.DataAnnotations;

namespace Agency.Shared.Domain.Entities;

public class UserEntity : BaseAuditableEntity
{
    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(255)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    
    [MaxLength(255)]
    public string? FullName { get; set; }
    
    [MaxLength(20)]
    public string? Phone { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Role { get; set; } = string.Empty;
    
    [Required]
    public Guid AgencyId { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    // Navigation Properties
    public virtual AgencyEntity? Agency { get; set; }
    public virtual UserEntity? CreatedByUser { get; set; }
    public virtual ICollection<UserEntity> CreatedUsers { get; set; } = new List<UserEntity>();
    public virtual ICollection<InventoryEntity> PostedInventories { get; set; } = new List<InventoryEntity>();
    public virtual ICollection<TransactionEntity> BrokerTransactions { get; set; } = new List<TransactionEntity>();
}
