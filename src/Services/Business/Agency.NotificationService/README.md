# Notification Service

## Mô tả
Notification Service quản lý tất cả các thông báo trong hệ thống Agency. Service này cung cấp các tính năng gửi thông báo real-time, email, SMS và push notifications đến users và customers.

## Chức năng chính

### 🔔 **Real-time Notifications**
- SignalR-based real-time notifications
- Browser push notifications
- In-app notification center
- Notification badges và counters

### 📧 **Email Notifications**
- Transactional email sending
- Email template management
- Bulk email capabilities
- Email delivery tracking

### 📱 **SMS Notifications**
- SMS sending integration
- SMS templates
- Bulk SMS campaigns
- Delivery status tracking

### 📊 **Notification Analytics**
- Delivery rate tracking
- Open/click rate analytics
- User engagement metrics
- Notification performance reports

## API Endpoints

### Real-time Notifications
```http
GET /api/notifications
GET /api/notifications/{id}
POST /api/notifications/send
PUT /api/notifications/{id}/read
DELETE /api/notifications/{id}
```

### Email Notifications
```http
POST /api/notifications/email/send
POST /api/notifications/email/bulk
GET /api/notifications/email/templates
POST /api/notifications/email/templates
```

### SMS Notifications
```http
POST /api/notifications/sms/send
POST /api/notifications/sms/bulk
GET /api/notifications/sms/status/{id}
```

### Push Notifications
```http
POST /api/notifications/push/send
POST /api/notifications/push/subscribe
DELETE /api/notifications/push/unsubscribe
```

### Analytics
```http
GET /api/notifications/analytics/delivery-rates
GET /api/notifications/analytics/engagement
GET /api/notifications/reports/monthly
```

## Data Models

### NotificationEntity
```csharp
public class NotificationEntity : BaseTenantEntity
{
    public Guid RecipientId { get; set; }
    public string Type { get; set; }
    public string Title { get; set; }
    public string Message { get; set; }
    public string? Data { get; set; } // JSON
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public string Status { get; set; }
}
```

### Request/Response DTOs
- `SendNotificationRequest` - Gửi thông báo
- `BulkNotificationRequest` - Gửi hàng loạt
- `NotificationDto` - Thông tin thông báo
- `EmailTemplateDto` - Template email
- `NotificationStatsDto` - Thống kê thông báo

## Business Logic

### Notification Types
- **System** - Thông báo hệ thống
- **Transaction** - Thông báo giao dịch
- **Marketing** - Thông báo marketing
- **Reminder** - Nhắc nhở
- **Alert** - Cảnh báo
- **Update** - Cập nhật thông tin

### Delivery Channels
```csharp
public enum NotificationChannel
{
    InApp = 1,
    Email = 2,
    SMS = 4,
    Push = 8,
    All = 15
}
```

### Notification Priority
- **Low** - Thông báo thông thường
- **Normal** - Ưu tiên bình thường
- **High** - Ưu tiên cao
- **Critical** - Khẩn cấp

### Template System
```csharp
public class NotificationTemplate
{
    public string Name { get; set; }
    public string Subject { get; set; }
    public string Body { get; set; }
    public Dictionary<string, string> Variables { get; set; }
    public NotificationChannel Channels { get; set; }
}
```

## Configuration

### Notification Settings
```json
{
  "Notifications": {
    "EnableRealTime": true,
    "EnableEmail": true,
    "EnableSMS": true,
    "EnablePush": true,
    "DefaultRetryAttempts": 3,
    "BatchSize": 100
  },
  "Email": {
    "Provider": "SendGrid", // or "SMTP", "Mailgun"
    "ApiKey": "...",
    "FromEmail": "noreply@agency.com",
    "FromName": "Agency System"
  },
  "SMS": {
    "Provider": "Twilio", // or "AWS SNS"
    "AccountSid": "...",
    "AuthToken": "...",
    "FromNumber": "+1234567890"
  },
  "Push": {
    "VapidPublicKey": "...",
    "VapidPrivateKey": "...",
    "Subject": "mailto:admin@agency.com"
  }
}
```

## Business Rules

### Delivery Rules
- Retry failed notifications
- Respect user preferences
- Rate limiting per user
- Quiet hours enforcement

### User Preferences
- Channel preferences per notification type
- Frequency settings
- Opt-out management
- Do-not-disturb schedules

### Template Management
- Template versioning
- A/B testing support
- Localization support
- Dynamic content insertion

## Events Published

### Notification Events
```csharp
public record NotificationSentEvent(Guid NotificationId, Guid RecipientId, string Channel);
public record NotificationDeliveredEvent(Guid NotificationId, DateTime DeliveredAt);
public record NotificationReadEvent(Guid NotificationId, DateTime ReadAt);
public record NotificationFailedEvent(Guid NotificationId, string Reason);
```

## Integration Points

### User Service
- User preferences management
- Contact information retrieval
- Permission validation

### CRM Service
- Customer notification preferences
- Lead nurturing notifications
- Follow-up reminders

### Transaction Service
- Transaction status notifications
- Payment reminders
- Completion notifications

### Marketing Service
- Campaign notifications
- Promotional messages
- Newsletter subscriptions

## Dependencies
- Entity Framework Core
- AutoMapper
- MediatR
- SignalR (real-time notifications)
- SendGrid/Mailgun (email)
- Twilio (SMS)
- Hangfire (background jobs)

## Chạy Service

```bash
# Development
dotnet run --urls="https://localhost:5204"

# Production
dotnet run --environment Production

# Docker
docker build -t agency-notificationservice .
docker run -p 5204:80 agency-notificationservice
```

## Database
- **Primary**: SQL Server
- **Tables**: Notifications, NotificationTemplates, UserPreferences, DeliveryLogs
- **Indexes**: RecipientId, Type, Status, CreatedAt

## Real-time Features

### SignalR Integration
- Real-time notification delivery
- Connection management
- Group-based notifications
- Scalable with Redis backplane

### WebSocket Support
- Persistent connections
- Automatic reconnection
- Connection state management
- Mobile app support

## Email Features

### Template Engine
- HTML/Text templates
- Variable substitution
- Conditional content
- Responsive design

### Delivery Optimization
- Send time optimization
- A/B testing
- Bounce handling
- Unsubscribe management

## SMS Features

### Provider Integration
- Twilio integration
- AWS SNS support
- Custom provider support
- Delivery receipts

### SMS Optimization
- Character count optimization
- Unicode support
- Link shortening
- Opt-out handling

## Push Notifications

### Web Push
- Service worker integration
- VAPID protocol support
- Rich notifications
- Action buttons

### Mobile Push
- FCM integration (Android)
- APNs integration (iOS)
- Badge management
- Deep linking

## Analytics & Reporting

### Delivery Metrics
- Delivery success rates
- Bounce rates
- Open rates (email)
- Click-through rates

### User Engagement
- Notification interaction rates
- User preference analysis
- Channel effectiveness
- Time-based analytics

### Performance Monitoring
- Delivery latency
- Queue processing times
- Error rates by channel
- System performance metrics

## Compliance Features

### Privacy Compliance
- GDPR compliance
- Consent management
- Data retention policies
- Right to be forgotten

### Anti-Spam
- CAN-SPAM compliance
- Unsubscribe handling
- Frequency capping
- Content filtering

## Monitoring
- Health checks: External service connectivity
- Metrics: Delivery rates, queue sizes, processing times
- Logging: All notification activities, delivery status
- Alerts: Failed deliveries, queue backlogs, service outages

## Security
- Message encryption in transit
- API key management
- Rate limiting
- User consent validation
- Audit logging for all operations
