using System.ComponentModel.DataAnnotations;

namespace Agency.Shared.Domain.Entities;

public class DocumentEntity : BaseTenantEntity
{
    [Required]
    [MaxLength(100)]
    public string Type { get; set; } = string.Empty; // contract, agreement, certificate, etc.
    
    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;
    
    public string? Content { get; set; }
    
    public string? FileUrl { get; set; }
    
    [MaxLength(20)]
    public string Version { get; set; } = "1.0";
    
    // Navigation Properties
    public virtual ICollection<DocumentSignatureEntity> Signatures { get; set; } = new List<DocumentSignatureEntity>();
}

public class DocumentSignatureEntity : BaseEntity
{
    [Required]
    public Guid DocumentId { get; set; }
    
    [Required]
    public Guid UserId { get; set; }
    
    [MaxLength(50)]
    public string Status { get; set; } = "pending"; // pending, signed, rejected
    
    public DateTime? SignedAt { get; set; }
    
    public string? SignatureData { get; set; } // Base64 signature or digital signature
    
    // Navigation Properties
    public virtual DocumentEntity? Document { get; set; }
    public virtual UserEntity? User { get; set; }
}
