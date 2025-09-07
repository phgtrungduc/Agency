using System.ComponentModel.DataAnnotations;

namespace Agency.Shared.Domain.Entities;

public class ShipmentEntity : BaseEntity
{
    [Required]
    public Guid ProductId { get; set; }
    
    [Required]
    public Guid SupplierId { get; set; }
    
    [MaxLength(100)]
    public string? ShipmentNumber { get; set; }
    
    [MaxLength(255)]
    public string? Origin { get; set; }
    
    [MaxLength(255)]
    public string? Destination { get; set; }
    
    public DateTime? DepartureDate { get; set; }
    
    public DateTime? ArrivalDate { get; set; }
    
    [MaxLength(255)]
    public string? Carrier { get; set; }
    
    [MaxLength(100)]
    public string? TrackingNumber { get; set; }
    
    // Navigation Properties
    public virtual ProductEntity? Product { get; set; }
    public virtual SupplierEntity? Supplier { get; set; }
    public virtual ICollection<CustomsDocumentEntity> CustomsDocuments { get; set; } = new List<CustomsDocumentEntity>();
    public virtual ICollection<ContainerEntity> Containers { get; set; } = new List<ContainerEntity>();
}

public class CustomsDocumentEntity : BaseEntity
{
    [Required]
    public Guid ShipmentId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string DocType { get; set; } = string.Empty; // invoice, packing_list, co, cq, etc.
    
    [MaxLength(100)]
    public string? DocNumber { get; set; }
    
    public DateTime? IssueDate { get; set; }
    
    public DateTime? ExpiryDate { get; set; }
    
    [MaxLength(255)]
    public string? IssuingAuthority { get; set; }
    
    [MaxLength(50)]
    public string Status { get; set; } = "pending";
    
    public string? FileUrl { get; set; }
    
    // Navigation Properties
    public virtual ShipmentEntity? Shipment { get; set; }
}

public class ContainerEntity : BaseEntity
{
    [Required]
    public Guid ShipmentId { get; set; }
    
    [MaxLength(100)]
    public string? ContainerNumber { get; set; }
    
    [MaxLength(50)]
    public string? ContainerType { get; set; }
    
    [MaxLength(100)]
    public string? SealNumber { get; set; }
    
    public decimal? GrossWeight { get; set; }
    
    public decimal? NetWeight { get; set; }
    
    public decimal? Volume { get; set; }
    
    [MaxLength(50)]
    public string LoadingStatus { get; set; } = "empty";
    
    // Navigation Properties
    public virtual ShipmentEntity? Shipment { get; set; }
}
