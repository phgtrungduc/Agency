# CRM Service

## Mô tả
CRM Service quản lý quan hệ khách hàng (Customer Relationship Management) trong hệ thống Agency. Service này cung cấp các tính năng quản lý khách hàng, leads, và tương tác khách hàng.

## Chức năng chính

### 👥 **Customer Management**
- Quản lý thông tin khách hàng
- Customer profiles và preferences
- Contact information management
- Customer segmentation

### 🎯 **Lead Management**
- Lead capture và tracking
- Lead scoring và qualification
- Lead assignment to brokers
- Lead conversion tracking

### 📞 **Interaction Tracking**
- Call logs và meeting notes
- Email communication history
- Follow-up scheduling
- Customer touchpoint tracking

### 📊 **Analytics & Reporting**
- Customer behavior analysis
- Sales pipeline reporting
- Conversion rate tracking
- Customer lifetime value

## API Endpoints

### Customer Management
```http
GET /api/crm/customers
GET /api/crm/customers/{id}
POST /api/crm/customers
PUT /api/crm/customers/{id}
DELETE /api/crm/customers/{id}
```

### Lead Management
```http
GET /api/crm/leads
GET /api/crm/leads/{id}
POST /api/crm/leads
PUT /api/crm/leads/{id}/assign
PUT /api/crm/leads/{id}/qualify
POST /api/crm/leads/{id}/convert
```

### Interactions
```http
GET /api/crm/customers/{id}/interactions
POST /api/crm/customers/{id}/interactions
GET /api/crm/interactions/scheduled
PUT /api/crm/interactions/{id}/complete
```

### Analytics
```http
GET /api/crm/analytics/pipeline
GET /api/crm/analytics/conversion-rates
GET /api/crm/analytics/customer-segments
GET /api/crm/reports/monthly-summary
```

## Data Models

### CustomerEntity
```csharp
public class CustomerEntity : BaseTenantEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string? Phone { get; set; }
    public string? ContactInfo { get; set; } // JSON
    public string Status { get; set; }
    public string? Preferences { get; set; } // JSON
}
```

### Request/Response DTOs
- `CreateCustomerRequest` - Tạo khách hàng mới
- `UpdateCustomerRequest` - Cập nhật thông tin
- `CustomerDto` - Thông tin khách hàng
- `LeadDto` - Thông tin lead
- `InteractionDto` - Tương tác khách hàng

## Business Logic

### Customer Lifecycle
```
Lead → Prospect → Customer → Loyal Customer
  ↓       ↓         ↓           ↓
Lost ← Inactive ← Churned ← Reactivated
```

### Customer Status
- **Lead** - Khách hàng tiềm năng
- **Prospect** - Đang quan tâm
- **Active** - Khách hàng đang hoạt động
- **Inactive** - Không hoạt động
- **VIP** - Khách hàng VIP
- **Churned** - Đã rời bỏ

### Lead Scoring
```csharp
public int CalculateLeadScore(Lead lead)
{
    int score = 0;
    
    // Demographics
    score += lead.HasEmail ? 10 : 0;
    score += lead.HasPhone ? 15 : 0;
    
    // Behavior
    score += lead.WebsiteVisits * 2;
    score += lead.EmailOpens * 3;
    score += lead.PropertyViews * 5;
    
    // Engagement
    score += lead.InquiryCount * 10;
    score += lead.MeetingRequests * 20;
    
    return score;
}
```

### Customer Segmentation
- **High Value** - Giao dịch > 1B VND
- **Frequent Buyer** - > 3 giao dịch/năm
- **First Time** - Khách hàng mới
- **Referral Source** - Giới thiệu khách khác

## Configuration

### CRM Settings
```json
{
  "CRM": {
    "LeadScoringEnabled": true,
    "AutoAssignLeads": true,
    "FollowUpReminderDays": 3,
    "InactiveCustomerDays": 90
  },
  "Segmentation": {
    "HighValueThreshold": 1000000000,
    "FrequentBuyerTransactions": 3,
    "VIPCustomerSpending": 5000000000
  },
  "Communication": {
    "EmailTemplatesEnabled": true,
    "SMSNotificationsEnabled": true,
    "AutoFollowUpEnabled": true
  }
}
```

## Business Rules

### Lead Management
- Auto-assign leads based on broker availability
- Lead scoring updates in real-time
- Duplicate lead detection
- Lead nurturing workflows

### Customer Data
- GDPR compliance for data handling
- Customer consent management
- Data retention policies
- Privacy settings per customer

### Communication Rules
- Opt-out management
- Communication frequency limits
- Preferred contact methods
- Do-not-call list management

## Events Published

### CRM Events
```csharp
public record CustomerCreatedEvent(Guid CustomerId, string Email, Guid AgencyId);
public record LeadAssignedEvent(Guid LeadId, Guid BrokerId);
public record LeadConvertedEvent(Guid LeadId, Guid CustomerId);
public record InteractionLoggedEvent(Guid CustomerId, string Type, DateTime Timestamp);
```

## Integration Points

### User Service
- Broker assignment
- User activity tracking
- Permission management

### Transaction Service
- Customer transaction history
- Purchase behavior analysis
- Revenue per customer

### Marketing Service
- Campaign targeting
- Customer segmentation
- Marketing automation

### Notification Service
- Follow-up reminders
- Birthday notifications
- Communication alerts

## Dependencies
- Entity Framework Core
- AutoMapper
- MediatR
- FluentValidation
- Hangfire (for scheduled tasks)

## Chạy Service

```bash
# Development
dotnet run --urls="https://localhost:5201"

# Production
dotnet run --environment Production

# Docker
docker build -t agency-crmservice .
docker run -p 5201:80 agency-crmservice
```

## Database
- **Primary**: SQL Server
- **Tables**: Customers, Leads, Interactions, CustomerSegments
- **Indexes**: Email, Phone, Status, CreatedAt

## Analytics Features

### Customer Analytics
- Customer acquisition cost
- Customer lifetime value
- Churn rate analysis
- Retention metrics

### Sales Pipeline
- Lead conversion funnel
- Sales cycle length
- Win/loss analysis
- Broker performance

### Reporting
- Monthly customer reports
- Lead generation reports
- Interaction summaries
- Revenue attribution

## Communication Features

### Email Integration
- Email template management
- Automated email sequences
- Email tracking and analytics
- Personalized content

### SMS Integration
- SMS notifications
- Bulk SMS campaigns
- SMS templates
- Delivery tracking

### Call Management
- Call logging
- Call recording integration
- Call outcome tracking
- Follow-up scheduling

## Monitoring
- Health checks: Database + external integrations
- Metrics: Lead conversion rate, customer satisfaction
- Logging: Customer interactions, data changes
- Alerts: High-value customer activities

## Security
- Customer data encryption
- GDPR compliance
- Consent management
- Access control per customer data
- Audit logging for all customer operations
