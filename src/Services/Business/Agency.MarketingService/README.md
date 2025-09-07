# Marketing Service

## Mô tả
Marketing Service quản lý các hoạt động marketing và quảng cáo trong hệ thống Agency. Service này cung cấp các tính năng tạo và quản lý campaigns, email marketing, và phân tích hiệu quả marketing.

## Chức năng chính

### 📢 **Campaign Management**
- Tạo và quản lý marketing campaigns
- Multi-channel campaign support
- Campaign scheduling và automation
- A/B testing cho campaigns

### 📧 **Email Marketing**
- Email template management
- Automated email sequences
- Email list segmentation
- Email performance tracking

### 📱 **Digital Marketing**
- Social media integration
- Google Ads integration
- Facebook Ads management
- Content marketing tools

### 📊 **Analytics & Reporting**
- Campaign performance metrics
- ROI tracking
- Conversion attribution
- Marketing funnel analysis

## API Endpoints

### Campaign Management
```http
GET /api/marketing/campaigns
GET /api/marketing/campaigns/{id}
POST /api/marketing/campaigns
PUT /api/marketing/campaigns/{id}
DELETE /api/marketing/campaigns/{id}
POST /api/marketing/campaigns/{id}/launch
POST /api/marketing/campaigns/{id}/pause
```

### Email Marketing
```http
GET /api/marketing/email-templates
POST /api/marketing/email-templates
GET /api/marketing/email-lists
POST /api/marketing/email-lists
POST /api/marketing/emails/send
GET /api/marketing/emails/{id}/stats
```

### Analytics
```http
GET /api/marketing/analytics/campaigns
GET /api/marketing/analytics/roi
GET /api/marketing/analytics/conversion-funnel
GET /api/marketing/reports/monthly
```

### Content Management
```http
GET /api/marketing/content
POST /api/marketing/content
PUT /api/marketing/content/{id}
GET /api/marketing/content/performance
```

## Data Models

### MarketingEntity
```csharp
public class MarketingEntity : BaseTenantEntity
{
    public string CampaignName { get; set; }
    public string Type { get; set; }
    public string Status { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal Budget { get; set; }
    public string? Metrics { get; set; } // JSON
}
```

### Request/Response DTOs
- `CreateCampaignRequest` - Tạo campaign mới
- `UpdateCampaignRequest` - Cập nhật campaign
- `CampaignDto` - Thông tin campaign
- `EmailTemplateDto` - Template email
- `AnalyticsDto` - Dữ liệu phân tích

## Business Logic

### Campaign Types
- **Email** - Email marketing campaigns
- **Social** - Social media campaigns
- **PPC** - Pay-per-click advertising
- **Content** - Content marketing
- **Event** - Event marketing
- **Referral** - Referral programs

### Campaign Status Flow
```
Draft → Scheduled → Active → Paused → Completed
  ↓        ↓         ↓        ↓         ↓
Cancelled ← Cancelled ← Cancelled ← Cancelled ← Archived
```

### Email Automation
```csharp
public class EmailSequence
{
    public string TriggerEvent { get; set; } // "lead_created", "property_viewed"
    public List<EmailStep> Steps { get; set; }
    public TimeSpan DelayBetweenEmails { get; set; }
}

public class EmailStep
{
    public string TemplateId { get; set; }
    public TimeSpan DelayAfterTrigger { get; set; }
    public string[] Conditions { get; set; }
}
```

### Lead Scoring Integration
- Track marketing touchpoints
- Attribution modeling
- Lead source tracking
- Conversion path analysis

## Configuration

### Marketing Settings
```json
{
  "Marketing": {
    "DefaultCampaignBudget": 1000000,
    "EmailSendingLimit": 1000,
    "AutoPauseOnBudgetExhausted": true,
    "RequireApprovalAbove": 5000000
  },
  "EmailSettings": {
    "FromName": "Agency Name",
    "FromEmail": "marketing@agency.com",
    "ReplyToEmail": "support@agency.com",
    "UnsubscribeUrl": "https://agency.com/unsubscribe"
  },
  "SocialMedia": {
    "FacebookEnabled": true,
    "GoogleAdsEnabled": true,
    "LinkedInEnabled": false
  }
}
```

## Business Rules

### Campaign Management
- Budget validation và approval workflow
- Campaign scheduling rules
- Audience targeting validation
- Content approval process

### Email Marketing
- Unsubscribe management
- Spam compliance (CAN-SPAM)
- Email frequency capping
- Bounce handling

### Analytics
- Attribution window (30 days default)
- Conversion tracking setup
- ROI calculation methodology
- Data retention policies

## Events Published

### Marketing Events
```csharp
public record CampaignLaunchedEvent(Guid CampaignId, string Type, decimal Budget);
public record EmailSentEvent(Guid EmailId, string Recipient, Guid CampaignId);
public record CampaignCompletedEvent(Guid CampaignId, Dictionary<string, object> FinalMetrics);
public record LeadGeneratedEvent(Guid LeadId, Guid CampaignId, string Source);
```

## Integration Points

### CRM Service
- Lead generation và tracking
- Customer segmentation
- Contact list management
- Lead scoring updates

### User Service
- Broker performance tracking
- User-generated content
- Internal marketing campaigns

### Analytics Service
- Marketing data aggregation
- Performance reporting
- ROI calculations

### Notification Service
- Campaign status updates
- Performance alerts
- Budget notifications

## Dependencies
- Entity Framework Core
- AutoMapper
- MediatR
- FluentValidation
- Hangfire (for scheduled campaigns)
- SendGrid/Mailgun (email service)

## Chạy Service

```bash
# Development
dotnet run --urls="https://localhost:5202"

# Production
dotnet run --environment Production

# Docker
docker build -t agency-marketingservice .
docker run -p 5202:80 agency-marketingservice
```

## Database
- **Primary**: SQL Server
- **Tables**: Campaigns, EmailTemplates, EmailLists, CampaignMetrics
- **Indexes**: Status, Type, StartDate, CreatedAt

## Marketing Features

### Email Marketing
- Drag-and-drop email builder
- Responsive email templates
- Personalization tokens
- A/B testing for subject lines

### Campaign Automation
- Trigger-based campaigns
- Drip email sequences
- Behavioral targeting
- Dynamic content insertion

### Social Media
- Multi-platform posting
- Social media calendar
- Hashtag management
- Social listening

### Analytics Dashboard
- Real-time campaign metrics
- Conversion tracking
- Customer journey mapping
- Attribution reporting

## Performance Tracking

### Key Metrics
- **CTR** - Click-through rate
- **Open Rate** - Email open rate
- **Conversion Rate** - Lead to customer
- **ROI** - Return on investment
- **CAC** - Customer acquisition cost
- **LTV** - Customer lifetime value

### Reporting Features
- Automated report generation
- Custom dashboard creation
- Export to Excel/PDF
- Scheduled report delivery

## Third-party Integrations

### Email Services
- SendGrid integration
- Mailgun support
- Amazon SES compatibility
- Custom SMTP configuration

### Advertising Platforms
- Google Ads API
- Facebook Marketing API
- LinkedIn Campaign Manager
- Twitter Ads API

### Analytics
- Google Analytics integration
- Facebook Pixel tracking
- Custom event tracking
- UTM parameter management

## Monitoring
- Health checks: Email service + external APIs
- Metrics: Campaign performance, email deliverability
- Logging: Campaign activities, email sends
- Alerts: Budget exhaustion, low performance campaigns

## Security
- Email template XSS protection
- Customer data privacy
- Unsubscribe compliance
- API key management
- Campaign approval workflows
