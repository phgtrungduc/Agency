using Agency.Shared.EventBus.Abstractions;

namespace Agency.Shared.EventBus.Events;

public class UserCreatedEvent : BaseEvent
{
    public override string EventType => "user.created";
    
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public Guid AgencyId { get; set; }
    public Guid? CreatedBy { get; set; }

    public UserCreatedEvent(Guid userId, string username, string email, string role, Guid agencyId, Guid? createdBy = null)
    {
        UserId = userId;
        Username = username;
        Email = email;
        Role = role;
        AgencyId = agencyId;
        CreatedBy = createdBy;
    }
}

public class UserUpdatedEvent : BaseEvent
{
    public override string EventType => "user.updated";
    
    public Guid UserId { get; set; }
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public string? Role { get; set; }
    public bool? IsActive { get; set; }
    public Guid? UpdatedBy { get; set; }

    public UserUpdatedEvent(Guid userId, Guid? updatedBy = null)
    {
        UserId = userId;
        UpdatedBy = updatedBy;
    }
}

public class UserActivatedEvent : BaseEvent
{
    public override string EventType => "user.activated";
    
    public Guid UserId { get; set; }
    public Guid AgencyId { get; set; }
    public Guid? ActivatedBy { get; set; }

    public UserActivatedEvent(Guid userId, Guid agencyId, Guid? activatedBy = null)
    {
        UserId = userId;
        AgencyId = agencyId;
        ActivatedBy = activatedBy;
    }
}

public class UserDeactivatedEvent : BaseEvent
{
    public override string EventType => "user.deactivated";
    
    public Guid UserId { get; set; }
    public Guid AgencyId { get; set; }
    public Guid? DeactivatedBy { get; set; }

    public UserDeactivatedEvent(Guid userId, Guid agencyId, Guid? deactivatedBy = null)
    {
        UserId = userId;
        AgencyId = agencyId;
        DeactivatedBy = deactivatedBy;
    }
}
