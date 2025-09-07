using System.ComponentModel.DataAnnotations;

namespace Agency.Shared.Domain.Entities;

public class PropertyTransactionEntity : BaseEntity
{
    [Required]
    public Guid TransactionId { get; set; }
    
    [Required]
    public Guid PropertyId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string TransactionType { get; set; } = string.Empty; // sale, rent, lease
    
    public decimal? DepositAmount { get; set; }
    
    public decimal? CommissionRate { get; set; }
    
    public decimal? TaxAmount { get; set; }
    
    public decimal? LegalFees { get; set; }
    
    [MaxLength(50)]
    public string Status { get; set; } = "initiated";
    
    // Navigation Properties
    public virtual TransactionEntity? Transaction { get; set; }
    public virtual PropertyEntity? Property { get; set; }
}

public class ValuationEntity : BaseEntity
{
    [Required]
    public Guid PropertyId { get; set; }
    
    public DateTime ValuationDate { get; set; } = DateTime.UtcNow;
    
    public decimal? MarketValue { get; set; }
    
    [MaxLength(100)]
    public string? ValuationMethod { get; set; }
    
    [MaxLength(255)]
    public string? Appraiser { get; set; }
    
    public string? Factors { get; set; } // JSON for valuation factors
    
    public string? ComparableProperties { get; set; } // JSON for comparable properties
    
    public decimal? ConfidenceScore { get; set; }
    
    // Navigation Properties
    public virtual PropertyEntity? Property { get; set; }
}

public class AppointmentEntity : BaseEntity
{
    [Required]
    public Guid PropertyId { get; set; }
    
    [Required]
    public Guid CustomerId { get; set; }
    
    [Required]
    public Guid BrokerId { get; set; }
    
    public DateTime AppointmentTime { get; set; }
    
    [MaxLength(50)]
    public string Status { get; set; } = "scheduled"; // scheduled, completed, cancelled
    
    public string? Notes { get; set; }
    
    public string? Feedback { get; set; }
    
    // Navigation Properties
    public virtual PropertyEntity? Property { get; set; }
    public virtual CustomerEntity? Customer { get; set; }
    public virtual UserEntity? Broker { get; set; }
}
