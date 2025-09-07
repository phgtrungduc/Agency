# Document Service

## Mô tả
Document Service quản lý tất cả các tài liệu trong hệ thống Agency. Service này cung cấp các tính năng upload, lưu trữ, quản lý và chia sẻ tài liệu với khả năng bảo mật cao.

## Chức năng chính

### 📄 **Document Management**
- Upload và lưu trữ tài liệu
- Quản lý metadata tài liệu
- Version control cho tài liệu
- Document categorization

### 🔍 **Search & Discovery**
- Full-text search trong tài liệu
- Metadata-based filtering
- Tag-based organization
- Advanced search capabilities

### 🔐 **Security & Access Control**
- Role-based access control
- Document encryption
- Access audit logging
- Secure sharing links

### 📊 **Document Analytics**
- Document usage tracking
- Access statistics
- Storage analytics
- Compliance reporting

## API Endpoints

### Document CRUD
```http
GET /api/documents
GET /api/documents/{id}
POST /api/documents/upload
PUT /api/documents/{id}
DELETE /api/documents/{id}
GET /api/documents/{id}/download
```

### Document Management
```http
POST /api/documents/{id}/versions
GET /api/documents/{id}/versions
POST /api/documents/{id}/share
PUT /api/documents/{id}/permissions
GET /api/documents/{id}/audit-log
```

### Search & Filter
```http
GET /api/documents/search?q={query}
GET /api/documents/filter?category={category}&type={type}
GET /api/documents/tags
POST /api/documents/bulk-operations
```

### Analytics
```http
GET /api/documents/analytics/usage
GET /api/documents/analytics/storage
GET /api/documents/reports/access-log
```

## Data Models

### DocumentEntity
```csharp
public class DocumentEntity : BaseTenantEntity
{
    public string FileName { get; set; }
    public string FileUrl { get; set; }
    public string ContentType { get; set; }
    public long FileSize { get; set; }
    public string Category { get; set; }
    public string? Tags { get; set; }
    public string? Metadata { get; set; } // JSON
    public Guid UploadedBy { get; set; }
}
```

### Request/Response DTOs
- `UploadDocumentRequest` - Upload tài liệu mới
- `UpdateDocumentRequest` - Cập nhật metadata
- `DocumentDto` - Thông tin tài liệu
- `ShareDocumentRequest` - Chia sẻ tài liệu
- `DocumentSearchDto` - Kết quả tìm kiếm

## Business Logic

### Document Categories
- **Contracts** - Hợp đồng
- **Legal** - Tài liệu pháp lý
- **Financial** - Tài liệu tài chính
- **Property** - Tài liệu bất động sản
- **Identity** - Giấy tờ tùy thân
- **Marketing** - Tài liệu marketing
- **Internal** - Tài liệu nội bộ

### File Type Support
```csharp
public static readonly Dictionary<string, string[]> SupportedFileTypes = new()
{
    ["Documents"] = [".pdf", ".doc", ".docx", ".txt", ".rtf"],
    ["Images"] = [".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff"],
    ["Spreadsheets"] = [".xls", ".xlsx", ".csv"],
    ["Presentations"] = [".ppt", ".pptx"],
    ["Archives"] = [".zip", ".rar", ".7z"]
};
```

### Version Control
- Automatic version creation on updates
- Version comparison
- Rollback capabilities
- Version history tracking

### Access Control
```csharp
public enum DocumentPermission
{
    Read = 1,
    Write = 2,
    Delete = 4,
    Share = 8,
    Admin = 15 // All permissions
}
```

## Configuration

### Document Settings
```json
{
  "Documents": {
    "MaxFileSize": 104857600, // 100MB
    "AllowedExtensions": [".pdf", ".doc", ".docx", ".jpg", ".png"],
    "StorageProvider": "AzureBlob", // or "AWS", "Local"
    "EnableVersioning": true,
    "MaxVersions": 10,
    "EnableFullTextSearch": true
  },
  "Storage": {
    "AzureBlob": {
      "ConnectionString": "...",
      "ContainerName": "documents"
    },
    "AWS": {
      "AccessKey": "...",
      "SecretKey": "...",
      "BucketName": "agency-documents"
    }
  },
  "Security": {
    "EncryptDocuments": true,
    "RequireApprovalForSharing": true,
    "AuditAllAccess": true
  }
}
```

## Business Rules

### Upload Validation
- File size limits per file type
- Virus scanning integration
- Content validation
- Duplicate detection

### Access Control
- Agency-level isolation
- Role-based permissions
- Document-level permissions
- Temporary access links

### Retention Policies
- Automatic archival after inactivity
- Legal hold capabilities
- Compliance with data retention laws
- Secure deletion procedures

## Events Published

### Document Events
```csharp
public record DocumentUploadedEvent(Guid DocumentId, string FileName, Guid UploadedBy);
public record DocumentAccessedEvent(Guid DocumentId, Guid AccessedBy, DateTime AccessTime);
public record DocumentSharedEvent(Guid DocumentId, Guid SharedBy, string[] Recipients);
public record DocumentDeletedEvent(Guid DocumentId, Guid DeletedBy, DateTime DeletedAt);
```

## Integration Points

### User Service
- User authentication for access
- User permissions validation
- Upload user tracking

### CRM Service
- Customer document association
- Contract document linking
- Lead document attachments

### Transaction Service
- Transaction document requirements
- Contract document management
- Financial document storage

### Notification Service
- Document sharing notifications
- Access request notifications
- Expiration reminders

## Dependencies
- Entity Framework Core
- AutoMapper
- MediatR
- FluentValidation
- Azure.Storage.Blobs (or AWS SDK)
- iTextSharp (PDF processing)

## Chạy Service

```bash
# Development
dotnet run --urls="https://localhost:5203"

# Production
dotnet run --environment Production

# Docker
docker build -t agency-documentservice .
docker run -p 5203:80 agency-documentservice
```

## Database
- **Primary**: SQL Server
- **Storage**: Azure Blob Storage / AWS S3
- **Tables**: Documents, DocumentVersions, DocumentPermissions, AccessLogs
- **Indexes**: FileName, Category, UploadedBy, CreatedAt

## Storage Features

### Cloud Storage
- Azure Blob Storage integration
- AWS S3 compatibility
- CDN integration for fast delivery
- Automatic backup and replication

### File Processing
- Thumbnail generation for images
- PDF text extraction for search
- Document preview generation
- Metadata extraction

### Security
- Encryption at rest and in transit
- Secure access tokens
- IP-based access restrictions
- Watermarking for sensitive documents

## Search Capabilities

### Full-Text Search
- OCR for scanned documents
- Content indexing
- Metadata search
- Tag-based filtering

### Advanced Features
- Similarity search
- Duplicate detection
- Content classification
- Auto-tagging using AI

## Compliance Features

### Audit Trail
- Complete access logging
- Change history tracking
- User activity monitoring
- Compliance reporting

### Data Protection
- GDPR compliance
- Right to be forgotten
- Data anonymization
- Consent management

### Legal Hold
- Litigation hold capabilities
- Retention policy enforcement
- Secure archival
- Chain of custody

## Performance Optimization

### Caching
- Metadata caching
- Thumbnail caching
- Search result caching
- CDN integration

### Scalability
- Horizontal scaling support
- Load balancing
- Database sharding
- Async processing

## Monitoring
- Health checks: Storage connectivity + database
- Metrics: Upload/download rates, storage usage
- Logging: All document operations, access patterns
- Alerts: Storage quota, failed uploads, security violations

## Security
- Document encryption
- Access control lists
- Secure sharing mechanisms
- Audit logging
- Virus scanning integration
- DLP (Data Loss Prevention) ready
