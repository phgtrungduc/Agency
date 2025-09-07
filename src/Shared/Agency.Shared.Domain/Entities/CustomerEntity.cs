using System.ComponentModel.DataAnnotations;

namespace Agency.Shared.Domain.Entities;

public class CustomerEntity : BaseTenantEntity
{
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    
    public string? ContactInfo { get; set; } // JSON for flexible contact information
    
    public string? Metadata { get; set; } // JSON for domain-specific data
    
    public Guid? AssignedBroker { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Domain { get; set; } = string.Empty; // 'real_estate', 'import_export', etc.
    
    // Navigation Properties
    public virtual UserEntity? AssignedBrokerUser { get; set; }
    public virtual ICollection<CustomerInteractionEntity> Interactions { get; set; } = new List<CustomerInteractionEntity>();
    public virtual ICollection<TransactionEntity> Transactions { get; set; } = new List<TransactionEntity>();
    public virtual ICollection<CrmEntity> CrmRecords { get; set; } = new List<CrmEntity>();
    public virtual ICollection<AppointmentEntity> Appointments { get; set; } = new List<AppointmentEntity>();
}

public class CustomerInteractionEntity : BaseEntity
{
    [Required]
    public Guid CustomerId { get; set; }
    
    [Required]
    public Guid BrokerId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Type { get; set; } = string.Empty; // call, email, meeting, etc.
    
    public string? Metadata { get; set; } // JSON for interaction details
    
    // Navigation Properties
    public virtual CustomerEntity? Customer { get; set; }
    public virtual UserEntity? Broker { get; set; }
}
