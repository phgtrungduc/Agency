# Inventory Service

## Mô tả
Inventory Service quản lý tất cả các mặt hàng/tài sản trong hệ thống Agency. Service này hỗ trợ nhiều domain khác nhau như bất động sản, xuất nhập khẩu, và các loại hàng hóa khác.

## Chức năng chính

### 📦 **Inventory Management**
- Thêm mới inventory items
- Cập nhật thông tin items
- Xóa/vô hiệu hóa items
- Quản lý trạng thái items

### 🔍 **Advanced Search**
- Tìm kiếm theo từ khóa
- Filter theo domain, status, type
- Pagination với sorting
- Full-text search trong metadata

### 🏷️ **Flexible Metadata**
- JSON-based metadata storage
- Custom attributes per item
- Domain-specific fields
- Extensible data structure

### 📊 **Multi-Domain Support**
- Real Estate properties
- Import/Export products
- General inventory items
- Custom domain types

## API Endpoints

### Inventory CRUD
```http
GET /api/inventory
GET /api/inventory/{id}
POST /api/inventory
PUT /api/inventory/{id}
DELETE /api/inventory/{id}
```

### Search & Filter
```http
GET /api/inventory?domain=real_estate&status=active&page=1&pageSize=10
GET /api/inventory?search=villa&type=property
POST /api/inventory/search
```

### Bulk Operations
```http
POST /api/inventory/bulk
PUT /api/inventory/bulk/status
DELETE /api/inventory/bulk
```

## Data Models

### InventoryEntity
```csharp
public class InventoryEntity : BaseTenantEntity
{
    public string Type { get; set; }
    public string? Metadata { get; set; } // JSON
    public string Status { get; set; }
    public Guid PostedBy { get; set; }
    public string Domain { get; set; }
}
```

### Request/Response DTOs
- `CreateInventoryRequest` - Tạo inventory item
- `UpdateInventoryRequest` - Cập nhật item
- `SearchInventoryRequest` - Tìm kiếm nâng cao
- `InventoryDto` - Response data

## Business Logic

### Status Management
- **Active** - Có sẵn để giao dịch
- **Pending** - Đang chờ xử lý
- **Sold** - Đã bán/giao dịch
- **Inactive** - Tạm ngưng
- **Draft** - Bản nháp

### Domain-Specific Logic

#### Real Estate
```json
{
  "propertyType": "villa",
  "bedrooms": 4,
  "bathrooms": 3,
  "area": 250,
  "price": 500000,
  "location": {
    "address": "123 Main St",
    "city": "Ho Chi Minh",
    "district": "District 1"
  },
  "features": ["pool", "garden", "parking"]
}
```

#### Import/Export
```json
{
  "productName": "Coffee Beans",
  "category": "Food & Beverage",
  "origin": "Vietnam",
  "quantity": 1000,
  "unit": "kg",
  "specifications": {
    "grade": "Premium",
    "moisture": "12%",
    "packaging": "Jute bags"
  }
}
```

### Search Capabilities
- Full-text search trong Type và Metadata
- Faceted search theo Domain
- Geographic search (cho real estate)
- Price range filtering
- Date range filtering

## Configuration

### Search Settings
```json
{
  "Search": {
    "DefaultPageSize": 10,
    "MaxPageSize": 100,
    "EnableFullTextSearch": true,
    "IndexedFields": ["Type", "Metadata", "Status"]
  },
  "Domains": {
    "RealEstate": {
      "RequiredFields": ["propertyType", "price", "location"],
      "SearchableFields": ["address", "city", "features"]
    },
    "ImportExport": {
      "RequiredFields": ["productName", "category", "quantity"],
      "SearchableFields": ["productName", "origin", "specifications"]
    }
  }
}
```

## Business Rules

### Validation Rules
- Type không được rỗng
- Domain phải hợp lệ
- Metadata phải là valid JSON
- PostedBy phải tồn tại trong User Service

### Agency Isolation
- Chỉ xem được inventory của agency mình
- Cross-agency access bị cấm
- Agency ID trong mọi operations

### Status Transitions
- Draft → Active → Sold
- Active → Inactive → Active
- Pending → Active/Inactive
- Audit trail cho status changes

## Events Published

### Inventory Events
```csharp
public record InventoryItemCreatedEvent(Guid ItemId, string Type, string Domain, Guid AgencyId);
public record InventoryItemUpdatedEvent(Guid ItemId, string[] ChangedFields);
public record InventoryItemStatusChangedEvent(Guid ItemId, string OldStatus, string NewStatus);
public record InventoryItemDeletedEvent(Guid ItemId, DateTime DeletedAt);
```

## Integration Points

### User Service
- Validate PostedBy user exists
- User permissions for inventory operations

### Transaction Service
- Inventory availability checks
- Status updates after transactions

### Real Estate Service
- Property-specific operations
- Enhanced real estate features

## Dependencies
- Entity Framework Core
- AutoMapper
- MediatR
- FluentValidation
- Elasticsearch.Net (for advanced search)
- NEST (Elasticsearch client)

## Chạy Service

```bash
# Development
dotnet run --urls="https://localhost:5003"

# Production
dotnet run --environment Production

# Docker
docker build -t agency-inventoryservice .
docker run -p 5003:80 agency-inventoryservice
```

## Database
- **Primary**: SQL Server
- **Search**: Elasticsearch (optional)
- **Tables**: Inventories, InventoryAttributes
- **Indexes**: Domain, Status, PostedBy, CreatedAt

## Performance

### Caching Strategy
- Redis cache for frequently accessed items
- Cache invalidation on updates
- Search result caching

### Optimization
- Database indexing on search fields
- Pagination for large datasets
- Async operations for bulk updates

## Monitoring
- Health checks: Database + Elasticsearch
- Metrics: Search performance, item creation rate
- Logging: Search queries, bulk operations

## Security
- Agency-level data isolation
- User-based access control
- Sensitive data encryption in metadata
- Audit logging for all operations
