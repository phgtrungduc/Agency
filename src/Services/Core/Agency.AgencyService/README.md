# Agency Service

## Mô tả
Agency Service quản lý thông tin các agency (công ty/tổ chức) trong hệ thống. Đây là service core cung cấp multi-tenant capabilities và quản lý metadata của từng agency.

## Chức năng chính

### 🏢 **Agency Management**
- Tạo mới agency
- Cập nhật thông tin agency
- Xem danh sách agencies
- Soft delete agencies

### ⚙️ **Configuration Management**
- Quản lý settings của agency
- Custom configurations per agency
- Business domain classification
- Feature toggles per agency

### 📊 **Multi-tenant Support**
- Data isolation theo agency
- Agency-specific customizations
- Tenant provisioning
- Resource allocation

### 📍 **Business Information**
- Thông tin liên hệ
- Địa chỉ kinh doanh
- Số điện thoại
- Domain kinh doanh (real estate, import/export, etc.)

## API Endpoints

### Agency CRUD
```http
GET /api/agencies
GET /api/agencies/{id}
POST /api/agencies
PUT /api/agencies/{id}
DELETE /api/agencies/{id}
```

### Agency Configuration
```http
GET /api/agencies/{id}/settings
PUT /api/agencies/{id}/settings
GET /api/agencies/{id}/features
PUT /api/agencies/{id}/features
```

### Agency Statistics
```http
GET /api/agencies/{id}/stats
GET /api/agencies/{id}/users/count
GET /api/agencies/{id}/activity
```

## Data Models

### AgencyEntity
```csharp
public class AgencyEntity : BaseAuditableEntity
{
    public string Name { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? BusinessDomain { get; set; }
    public string? Settings { get; set; } // JSON
}
```

### Request/Response DTOs
- `CreateAgencyRequest` - Tạo agency mới
- `UpdateAgencyRequest` - Cập nhật thông tin
- `AgencyDto` - Thông tin agency response
- `AgencySettingsDto` - Cấu hình agency

## Business Logic

### Agency Creation
- Validation thông tin agency
- Tạo default settings
- Initialize default roles
- Setup initial configuration

### Settings Management
- JSON-based flexible settings
- Schema validation
- Version control for settings
- Default value fallbacks

### Business Domain Classification
- Real Estate agencies
- Import/Export companies
- General business agencies
- Custom domain types

## Configuration

### Default Agency Settings
```json
{
  "features": {
    "realEstate": true,
    "importExport": false,
    "crm": true,
    "marketing": true,
    "notifications": true
  },
  "limits": {
    "maxUsers": 100,
    "maxInventoryItems": 10000,
    "storageGB": 10
  },
  "customization": {
    "theme": "default",
    "logo": null,
    "primaryColor": "#007bff"
  }
}
```

## Business Rules

### Agency Validation
- Tên agency phải unique
- Business domain validation
- Contact information validation
- Settings schema validation

### Multi-tenant Isolation
- Mỗi agency có data riêng biệt
- Cross-agency data access bị cấm
- Agency-level permissions

### Resource Management
- Quota management per agency
- Usage tracking
- Billing integration ready

## Events Published

### Agency Events
```csharp
public record AgencyCreatedEvent(Guid AgencyId, string Name, string BusinessDomain);
public record AgencyUpdatedEvent(Guid AgencyId, string[] ChangedFields);
public record AgencySettingsChangedEvent(Guid AgencyId, Dictionary<string, object> NewSettings);
public record AgencyDeactivatedEvent(Guid AgencyId, DateTime DeactivatedAt);
```

## Integration Points

### User Service
- Agency-User relationships
- User provisioning
- Role assignments

### All Other Services
- Agency ID validation
- Tenant isolation
- Feature flag checks

## Dependencies
- Entity Framework Core
- AutoMapper
- MediatR
- FluentValidation
- Newtonsoft.Json (for settings)

## Chạy Service

```bash
# Development
dotnet run --urls="https://localhost:5002"

# Production
dotnet run --environment Production

# Docker
docker build -t agency-agencyservice .
docker run -p 5002:80 agency-agencyservice
```

## Database
- **Primary**: SQL Server
- **Tables**: Agencies, AgencySettings, AgencyFeatures
- **Indexes**: Name (unique), BusinessDomain, CreatedAt

## Monitoring
- Health checks: Database connectivity
- Metrics: Agency creation rate, active agencies
- Logging: Agency operations, settings changes

## Security
- Agency data isolation
- Admin-only agency creation
- Audit logging for all changes
- Settings encryption for sensitive data
