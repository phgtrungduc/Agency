namespace Agency.Shared.EventBus.Abstractions;

public interface IEventBus
{
    Task PublishAsync<T>(T @event, string? routingKey = null, CancellationToken cancellationToken = default) where T : class;
    Task SubscribeAsync<T>(Func<T, Task> handler, string? routingKey = null, CancellationToken cancellationToken = default) where T : class;
    Task SubscribeAsync<T, TH>() where T : class where TH : class, IEventHandler<T>;
}

public interface IEventHandler<in T> where T : class
{
    Task HandleAsync(T @event, CancellationToken cancellationToken = default);
}

public interface IEvent
{
    Guid Id { get; }
    DateTime OccurredAt { get; }
    string EventType { get; }
}

public abstract class BaseEvent : IEvent
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime OccurredAt { get; protected set; } = DateTime.UtcNow;
    public abstract string EventType { get; }
}
