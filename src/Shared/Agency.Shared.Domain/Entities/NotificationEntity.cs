using System.ComponentModel.DataAnnotations;

namespace Agency.Shared.Domain.Entities;

public class NotificationEntity : BaseEntity
{
    [Required]
    public Guid UserId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Type { get; set; } = string.Empty; // email, sms, push, in_app
    
    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;
    
    public string? Content { get; set; }
    
    [MaxLength(50)]
    public string Status { get; set; } = "pending";
    
    public DateTime? ReadAt { get; set; }
    
    // Navigation Properties
    public virtual UserEntity? User { get; set; }
    public virtual ICollection<NotificationChannelEntity> Channels { get; set; } = new List<NotificationChannelEntity>();
}

public class NotificationChannelEntity : BaseEntity
{
    [Required]
    public Guid NotificationId { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Channel { get; set; } = string.Empty; // email, sms, push
    
    [MaxLength(50)]
    public string Status { get; set; } = "pending";
    
    public DateTime? SentAt { get; set; }
    
    public DateTime? DeliveredAt { get; set; }
    
    // Navigation Properties
    public virtual NotificationEntity? Notification { get; set; }
}
