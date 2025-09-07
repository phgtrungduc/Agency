# Agency Shared Event Bus

## Mô tả
Agency.Shared.EventBus là thư viện shared cung cấp event-driven architecture cho toàn bộ hệ thống Agency Microservices. Thư viện này sử dụng RabbitMQ làm message broker và cung cấp các abstractions để publish/subscribe events giữa các services.

## Chức năng chính

### 📡 **Event Publishing**
- Publish events đến RabbitMQ exchange
- Routing key-based message routing
- JSON serialization tự động
- Error handling và retry logic

### 🎯 **Event Subscription**
- Subscribe events với typed handlers
- Automatic message deserialization
- Dependency injection integration
- Concurrent message processing

### 🔄 **Event-Driven Architecture**
- Loose coupling giữa services
- Asynchronous communication
- Event sourcing ready
- Scalable message processing

### 🛡️ **Reliability Features**
- Message persistence
- Dead letter queue support
- Connection recovery
- Error handling và logging

## Architecture

### Core Components

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   Publisher     │───▶│   RabbitMQ      │───▶│   Subscriber    │
│   Service       │    │   Exchange      │    │   Service       │
└─────────────────┘    └─────────────────┘    └─────────────────┘
         │                       │                       │
         ▼                       ▼                       ▼
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│ IEventBus       │    │ Topic Exchange  │    │ IEventHandler   │
│ PublishAsync    │    │ Routing Keys    │    │ HandleAsync     │
└─────────────────┘    └─────────────────┘    └─────────────────┘
```

## Interfaces & Abstractions

### IEventBus
```csharp
public interface IEventBus
{
    Task PublishAsync<T>(T @event, string? routingKey = null, CancellationToken cancellationToken = default) where T : class;
    Task SubscribeAsync<T>(Func<T, Task> handler, string? routingKey = null, CancellationToken cancellationToken = default) where T : class;
    Task SubscribeAsync<T, TH>() where T : class where TH : class, IEventHandler<T>;
}
```

### IEventHandler
```csharp
public interface IEventHandler<in T> where T : class
{
    Task HandleAsync(T @event, CancellationToken cancellationToken = default);
}
```

### BaseEvent
```csharp
public abstract class BaseEvent : IEvent
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime OccurredAt { get; protected set; } = DateTime.UtcNow;
    public abstract string EventType { get; }
}
```

## Usage Examples

### 1. Publishing Events

```csharp
// In your service
public class UserService
{
    private readonly IEventBus _eventBus;

    public async Task CreateUserAsync(CreateUserRequest request)
    {
        // Create user logic...
        var user = new User(request.Email, request.Name);
        
        // Publish event
        var userCreatedEvent = new UserCreatedEvent(
            user.Id, 
            user.Username, 
            user.Email, 
            user.Role, 
            user.AgencyId
        );
        
        await _eventBus.PublishAsync(userCreatedEvent, "user.created");
    }
}
```

### 2. Subscribing to Events

```csharp
// Event Handler
public class UserCreatedEventHandler : IEventHandler<UserCreatedEvent>
{
    private readonly ILogger<UserCreatedEventHandler> _logger;
    private readonly IEmailService _emailService;

    public async Task HandleAsync(UserCreatedEvent @event, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("User created: {UserId}", @event.UserId);
        
        // Send welcome email
        await _emailService.SendWelcomeEmailAsync(@event.Email, @event.Username);
    }
}

// In Startup/Program.cs
services.AddScoped<IEventHandler<UserCreatedEvent>, UserCreatedEventHandler>();
await eventBus.SubscribeAsync<UserCreatedEvent, UserCreatedEventHandler>();
```

### 3. Lambda-based Subscription

```csharp
// Simple lambda handler
await eventBus.SubscribeAsync<UserCreatedEvent>(async (@event) =>
{
    Console.WriteLine($"User {event.Username} was created!");
});
```

## Configuration

### RabbitMQ Options
```csharp
public class RabbitMQOptions
{
    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";
    public string ExchangeName { get; set; } = "agency.events";
    public string QueueNamePrefix { get; set; } = "agency";
}
```

### appsettings.json
```json
{
  "RabbitMQ": {
    "HostName": "localhost",
    "Port": 5672,
    "UserName": "admin",
    "Password": "password",
    "VirtualHost": "/",
    "ExchangeName": "agency.events",
    "QueueNamePrefix": "agency"
  }
}
```

### Dependency Injection Setup
```csharp
// In Program.cs
services.Configure<RabbitMQOptions>(configuration.GetSection("RabbitMQ"));
services.AddSingleton<IEventBus, RabbitMQEventBus>();

// Auto-register all event handlers
services.Scan(scan => scan
    .FromAssemblyOf<Program>()
    .AddClasses(classes => classes.AssignableTo(typeof(IEventHandler<>)))
    .AsImplementedInterfaces()
    .WithScopedLifetime());
```

## Predefined Events

### User Events
```csharp
// User lifecycle events
UserCreatedEvent(userId, username, email, role, agencyId)
UserUpdatedEvent(userId, updatedBy)
UserActivatedEvent(userId, agencyId, activatedBy)
UserDeactivatedEvent(userId, agencyId, deactivatedBy)
```

### Event Naming Convention
- **Format**: `{Domain}.{Action}`
- **Examples**: 
  - `user.created`
  - `user.updated`
  - `inventory.added`
  - `transaction.completed`

## Routing Keys

### Pattern-based Routing
```csharp
// Specific event
"user.created"

// All user events
"user.*"

// All events from specific service
"userservice.*"

// All events
"#"
```

### Service-specific Queues
```csharp
// Each service gets its own queue
"agency.userservice.user.created"
"agency.crmservice.user.created"
"agency.notificationservice.user.created"
```

## Error Handling

### Retry Logic
```csharp
public class RetryEventHandler<T> : IEventHandler<T> where T : class
{
    private readonly IEventHandler<T> _innerHandler;
    private readonly int _maxRetries = 3;

    public async Task HandleAsync(T @event, CancellationToken cancellationToken = default)
    {
        for (int i = 0; i < _maxRetries; i++)
        {
            try
            {
                await _innerHandler.HandleAsync(@event, cancellationToken);
                return;
            }
            catch (Exception ex) when (i < _maxRetries - 1)
            {
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, i)), cancellationToken);
            }
        }
    }
}
```

### Dead Letter Queue
- Failed messages after max retries
- Manual inspection và reprocessing
- Error analysis và debugging

## Performance Considerations

### Connection Management
- Single connection per application
- Channel pooling for high throughput
- Connection recovery on failures

### Message Serialization
- JSON serialization với System.Text.Json
- Compact message format
- Schema evolution support

### Scaling
- Multiple consumer instances
- Load balancing across consumers
- Horizontal scaling support

## Monitoring & Observability

### Logging
```csharp
// Built-in logging
_logger.LogInformation("Publishing event {EventType} with routing key {RoutingKey}", 
    typeof(T).Name, routingKey);

_logger.LogError(ex, "Failed to handle event {EventType}", typeof(T).Name);
```

### Metrics
- Message publish rate
- Message processing time
- Error rates
- Queue depths

### Health Checks
```csharp
services.AddHealthChecks()
    .AddRabbitMQ(connectionString: "amqp://localhost:5672");
```

## Best Practices

### Event Design
1. **Immutable Events** - Events should not change after creation
2. **Rich Events** - Include all necessary data to avoid service calls
3. **Versioning** - Plan for event schema evolution
4. **Idempotency** - Handlers should be idempotent

### Performance
1. **Async Processing** - Always use async/await
2. **Batch Processing** - Process multiple events together when possible
3. **Connection Pooling** - Reuse connections and channels
4. **Message Size** - Keep events reasonably small

### Reliability
1. **Error Handling** - Always handle exceptions gracefully
2. **Retry Logic** - Implement exponential backoff
3. **Dead Letter Queues** - Handle permanently failed messages
4. **Monitoring** - Monitor queue depths và processing times

## Dependencies
- **RabbitMQ.Client** - RabbitMQ .NET client
- **Microsoft.Extensions.DependencyInjection** - DI abstractions
- **Microsoft.Extensions.Logging** - Logging abstractions
- **Microsoft.Extensions.Options** - Configuration options
- **System.Text.Json** - JSON serialization

## Integration with Services

### Service Registration
```csharp
// Each microservice registers the EventBus
services.AddEventBus(configuration);

// Register specific event handlers
services.AddScoped<IEventHandler<UserCreatedEvent>, SendWelcomeEmailHandler>();
services.AddScoped<IEventHandler<UserCreatedEvent>, CreateCrmContactHandler>();
```

### Cross-Service Communication
```
UserService ──publish──▶ UserCreatedEvent ──subscribe──▶ CrmService
     │                                                       │
     ▼                                                       ▼
NotificationService ◀──subscribe── UserCreatedEvent ──subscribe──▶ MarketingService
```

## Testing

### Unit Testing
```csharp
[Test]
public async Task Should_Publish_Event_Successfully()
{
    // Arrange
    var mockEventBus = new Mock<IEventBus>();
    var service = new UserService(mockEventBus.Object);
    
    // Act
    await service.CreateUserAsync(new CreateUserRequest());
    
    // Assert
    mockEventBus.Verify(x => x.PublishAsync(
        It.IsAny<UserCreatedEvent>(), 
        "user.created", 
        It.IsAny<CancellationToken>()), Times.Once);
}
```

### Integration Testing
```csharp
[Test]
public async Task Should_Handle_Event_End_To_End()
{
    // Use TestContainers for RabbitMQ
    var container = new RabbitMqTestcontainer();
    await container.StartAsync();
    
    // Setup event bus with test container
    var eventBus = new RabbitMQEventBus(/* test connection */);
    
    // Test publish/subscribe flow
    var received = false;
    await eventBus.SubscribeAsync<UserCreatedEvent>(e => { received = true; return Task.CompletedTask; });
    await eventBus.PublishAsync(new UserCreatedEvent(/* params */));
    
    // Assert
    Assert.That(received, Is.True);
}
```

## Troubleshooting

### Common Issues
1. **Connection Failures** - Check RabbitMQ server status
2. **Serialization Errors** - Verify event class structure
3. **Handler Not Called** - Check subscription registration
4. **Message Loss** - Ensure durable queues và persistent messages

### Debugging
```csharp
// Enable detailed logging
services.AddLogging(builder => builder.SetMinimumLevel(LogLevel.Debug));

// Monitor RabbitMQ Management UI
// http://localhost:15672 (guest/guest)
```

Thư viện Event Bus này cung cấp foundation vững chắc cho event-driven architecture trong hệ thống Agency Microservices! 🚀
