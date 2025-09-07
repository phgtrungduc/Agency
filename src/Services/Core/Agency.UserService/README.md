# User Service

## Mô tả
User Service quản lý authentication, authorization và thông tin người dùng trong hệ thống Agency. Đây là service core chịu trách nhiệm xác thực và phân quyền người dùng.

## Chức năng chính

### 🔐 **Authentication**
- Đăng ký người dùng mới
- Đăng nhập với email/password
- Tạo và validate JWT tokens
- Password hashing với BCrypt

### 👤 **User Management**
- CRUD operations cho user profiles
- Quản lý thông tin cá nhân
- Cập nhật thông tin liên hệ
- Soft delete users

### 🏢 **Agency Association**
- Liên kết user với agency
- Multi-tenant user isolation
- Role-based access trong agency

### 📧 **User Communication**
- Lưu trữ thông tin liên hệ
- Email validation
- Phone number management

## API Endpoints

### Authentication
```http
POST /api/users/register
POST /api/users/login
POST /api/users/refresh-token
POST /api/users/logout
```

### User Management
```http
GET /api/users/profile
PUT /api/users/profile
GET /api/users/{id}
PUT /api/users/{id}
DELETE /api/users/{id}
```

### Agency Users
```http
GET /api/users/agency/{agencyId}
POST /api/users/agency/{agencyId}/invite
```

## Data Models

### UserEntity
```csharp
public class UserEntity : BaseTenantEntity
{
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? Phone { get; set; }
    public string Role { get; set; }
    public Guid? CreatedBy { get; set; }
}
```

### Request/Response DTOs
- `RegisterRequest` - Đăng ký user mới
- `LoginRequest` - Thông tin đăng nhập
- `UserDto` - Thông tin user response
- `UpdateUserRequest` - Cập nhật thông tin user

## Business Logic

### Password Security
- BCrypt hashing với salt
- Minimum password requirements
- Password history (có thể implement)

### JWT Token Management
- Access token (15 phút)
- Refresh token (7 ngày)
- Token blacklisting
- Claims-based authorization

### Agency Isolation
- Mỗi user thuộc về một agency
- Agency ID trong JWT claims
- Data isolation theo agency

## Configuration

### appsettings.json
```json
{
  "Jwt": {
    "SecretKey": "YourSuperSecretKey",
    "ExpiryMinutes": 15,
    "RefreshTokenExpiryDays": 7
  },
  "PasswordPolicy": {
    "MinLength": 8,
    "RequireUppercase": true,
    "RequireNumbers": true,
    "RequireSpecialChars": true
  }
}
```

## Security Features

### Authentication
- JWT Bearer token authentication
- Secure password hashing
- Token expiration management

### Authorization
- Role-based access control
- Agency-level data isolation
- API endpoint protection

### Data Protection
- Sensitive data encryption
- Audit logging
- GDPR compliance ready

## Events Published

### User Events
```csharp
public record UserRegisteredEvent(Guid UserId, string Email, Guid AgencyId);
public record UserLoginEvent(Guid UserId, DateTime LoginTime);
public record UserProfileUpdatedEvent(Guid UserId, string[] ChangedFields);
```

## Dependencies
- Entity Framework Core
- BCrypt.Net-Next
- System.IdentityModel.Tokens.Jwt
- AutoMapper
- MediatR
- FluentValidation

## Chạy Service

```bash
# Development
dotnet run --urls="https://localhost:5001"

# Production
dotnet run --environment Production

# Docker
docker build -t agency-userservice .
docker run -p 5001:80 agency-userservice
```

## Database
- **Primary**: SQL Server
- **Tables**: Users, UserRoles, UserSessions
- **Migrations**: Entity Framework Code First

## Monitoring
- Health checks endpoint: `/health`
- Metrics: Login success/failure rates
- Logging: Authentication attempts, user actions
