using System.ComponentModel.DataAnnotations;

namespace Agency.Shared.Domain.Entities;

public class PropertyEntity : BaseEntity
{
    [Required]
    public Guid InventoryId { get; set; }
    
    [Required]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;
    
    public string? Location { get; set; } // JSON for coordinates, district, etc.
    
    public decimal? Area { get; set; }
    
    public decimal? Price { get; set; }
    
    public int? Bedrooms { get; set; }
    
    public int? Bathrooms { get; set; }
    
    public string? Features { get; set; } // JSON for property features
    
    [MaxLength(100)]
    public string? LegalStatus { get; set; }
    
    // Navigation Properties
    public virtual InventoryEntity? Inventory { get; set; }
    public virtual ICollection<PropertyDocumentEntity> Documents { get; set; } = new List<PropertyDocumentEntity>();
    public virtual ICollection<PropertyImageEntity> Images { get; set; } = new List<PropertyImageEntity>();
    public virtual ICollection<PropertyTransactionEntity> Transactions { get; set; } = new List<PropertyTransactionEntity>();
    public virtual ICollection<ValuationEntity> Valuations { get; set; } = new List<ValuationEntity>();
    public virtual ICollection<AppointmentEntity> Appointments { get; set; } = new List<AppointmentEntity>();
}

public class PropertyDocumentEntity : BaseEntity
{
    [Required]
    public Guid PropertyId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string DocType { get; set; } = string.Empty; // red_book, pink_book, construction_permit, etc.
    
    [MaxLength(100)]
    public string? DocNumber { get; set; }
    
    public DateTime? IssueDate { get; set; }
    
    public DateTime? ExpiryDate { get; set; }
    
    [MaxLength(255)]
    public string? IssuingAuthority { get; set; }
    
    [MaxLength(50)]
    public string Status { get; set; } = "valid";
    
    public string? FileUrl { get; set; }
    
    public string? Metadata { get; set; } // JSON for additional document info
    
    // Navigation Properties
    public virtual PropertyEntity? Property { get; set; }
}

public class PropertyImageEntity : BaseEntity
{
    [Required]
    public Guid PropertyId { get; set; }
    
    [Required]
    public string ImageUrl { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string? ImageType { get; set; } // exterior, interior, kitchen, bathroom, etc.
    
    public bool IsPrimary { get; set; } = false;
    
    public int SortOrder { get; set; } = 0;
    
    public string? Metadata { get; set; } // JSON for image metadata
    
    // Navigation Properties
    public virtual PropertyEntity? Property { get; set; }
}
