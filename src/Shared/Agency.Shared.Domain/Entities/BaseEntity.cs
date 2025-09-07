using System.ComponentModel.DataAnnotations;

namespace Agency.Shared.Domain.Entities;

public abstract class BaseEntity
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public abstract class BaseAuditableEntity : BaseEntity
{
    public Guid? CreatedBy { get; set; }
    
    public Guid? UpdatedBy { get; set; }
    
    public bool IsDeleted { get; set; } = false;
    
    public DateTime? DeletedAt { get; set; }
    
    public Guid? DeletedBy { get; set; }
}

public abstract class BaseTenantEntity : BaseAuditableEntity
{
    [Required]
    public Guid AgencyId { get; set; }
    
    public virtual AgencyEntity? Agency { get; set; }
}
