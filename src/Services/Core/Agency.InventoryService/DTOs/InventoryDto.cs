using System.ComponentModel.DataAnnotations;

namespace Agency.InventoryService.DTOs;

public class InventoryDto
{
    public Guid Id { get; set; }
    public Guid AgencyId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string? Metadata { get; set; }
    public string Status { get; set; } = string.Empty;
    public Guid PostedBy { get; set; }
    public string Domain { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateInventoryRequest
{
    [Required]
    [MaxLength(100)]
    public string Type { get; set; } = string.Empty;

    public string? Metadata { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Domain { get; set; } = string.Empty;

    // These will be set by the controller
    public Guid AgencyId { get; set; }
    public Guid PostedBy { get; set; }
}

public class UpdateInventoryRequest
{
    [MaxLength(100)]
    public string? Type { get; set; }

    public string? Metadata { get; set; }

    [MaxLength(50)]
    public string? Status { get; set; }

    [MaxLength(100)]
    public string? Domain { get; set; }

    public bool? IsActive { get; set; }
}

public class SearchInventoryRequest
{
    public string? SearchTerm { get; set; }
    public string? Type { get; set; }
    public string? Status { get; set; }
    public string? Domain { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    
    // Will be set by controller
    public Guid AgencyId { get; set; }
}
