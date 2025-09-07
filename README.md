# Agency Management System

Hệ thống quản lý đa nghiệp vụ cho các văn phòng môi giới được xây dựng với .NET 8, SQL Server và RabbitMQ.

## 🏗️ Kiến trúc Hệ thống

### Mono Repository Structure
```
Agency.Solution/
├── src/
│   ├── Gateway/
│   │   └── Agency.Gateway/                 # YARP API Gateway
│   ├── Services/
│   │   ├── Core/
│   │   │   ├── Agency.UserService/         # User Management
│   │   │   ├── Agency.AgencyService/       # Agency Management  
│   │   │   ├── Agency.InventoryService/    # Generic Inventory
│   │   │   └── Agency.TransactionService/  # Transaction Management
│   │   ├── Business/
│   │   │   ├── Agency.CrmService/          # CRM
│   │   │   ├── Agency.MarketingService/    # Marketing
│   │   │   ├── Agency.DocumentService/     # Document Management
│   │   │   └── Agency.NotificationService/ # Notifications
│   │   └── Domain/
│   │       ├── Agency.RealEstateService/   # Real Estate Domain
│   │       └── Agency.ImportExportService/ # Import/Export Domain (Future)
│   ├── Shared/
│   │   ├── Agency.Shared.Contracts/        # API Contracts & DTOs
│   │   ├── Agency.Shared.Domain/           # Domain Models & Entities
│   │   ├── Agency.Shared.Infrastructure/   # Common Infrastructure
│   │   ├── Agency.Shared.EventBus/         # RabbitMQ Integration
│   │   └── Agency.Shared.Security/         # Authentication & Authorization
│   └── BuildingBlocks/
│       ├── Agency.BuildingBlocks.WebHost/  # Common Web Host Configuration
│       ├── Agency.BuildingBlocks.EventBus/ # Event Bus Abstractions
│       └── Agency.BuildingBlocks.Logging/  # Structured Logging
├── tests/
├── docker/
└── scripts/
```

### Tech Stack
- **.NET 8** - Backend framework
- **ASP.NET Core Web API** - RESTful APIs
- **YARP** - API Gateway
- **SQL Server 2022** - Primary database
- **Entity Framework Core** - ORM
- **RabbitMQ** - Message broker
- **Redis** - Caching
- **Elasticsearch** - Search engine
- **Docker & Docker Compose** - Containerization
- **Serilog** - Structured logging

## 🚀 Quick Start

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Git](https://git-scm.com/)

### 1. Clone Repository
```bash
git clone <repository-url>
cd Agency
```

### 2. Build and Run
```powershell
# Windows PowerShell
.\scripts\build-and-run.ps1
```

```bash
# Linux/macOS
chmod +x scripts/build-and-run.sh
./scripts/build-and-run.sh
```

### 3. Access Services
- **API Gateway**: http://localhost:5000
- **API Gateway (HTTPS)**: https://localhost:5001
- **User Service**: http://localhost:5101
- **Swagger UI**: http://localhost:5101/swagger

### 4. Management Interfaces
- **RabbitMQ Management**: http://localhost:15672 (admin/admin123)
- **Elasticsearch**: http://localhost:9200

### 5. Database
- **SQL Server**: localhost:1433 (sa/YourStrong@Passw0rd)
- **Redis**: localhost:6379

## 📋 Available Services

### Core Services
| Service | Port | Description |
|---------|------|-------------|
| API Gateway | 5000/5001 | YARP reverse proxy |
| User Service | 5101 | User management & authentication |
| Agency Service | 5102 | Agency management |
| Inventory Service | 5103 | Generic inventory management |
| Transaction Service | 5104 | Transaction processing |

### Business Services
| Service | Port | Description |
|---------|------|-------------|
| CRM Service | 5201 | Customer relationship management |
| Marketing Service | 5202 | Marketing campaigns |
| Document Service | 5203 | Document management |
| Notification Service | 5204 | Multi-channel notifications |

### Domain Services
| Service | Port | Description |
|---------|------|-------------|
| Real Estate Service | 5301 | Real estate specific features |

## 🔧 Development

### Build Solution
```bash
dotnet build Agency.sln
```

### Run Individual Service
```bash
cd src/Services/Core/Agency.UserService
dotnet run
```

### Database Migrations
```bash
# Add migration
dotnet ef migrations add InitialCreate -p src/Shared/Agency.Shared.Domain -s src/Services/Core/Agency.UserService

# Update database
dotnet ef database update -p src/Shared/Agency.Shared.Domain -s src/Services/Core/Agency.UserService
```

### View Logs
```bash
# All services
docker-compose logs -f

# Specific service
docker-compose logs -f user-service
```

## 🧪 Testing

### Run Tests
```bash
dotnet test
```

### API Testing
Import Postman collection from `/tests/postman/` directory.

## 🛑 Stop Services

```powershell
# Windows PowerShell
.\scripts\stop-services.ps1
```

```bash
# Linux/macOS
./scripts/stop-services.sh
```

## 📚 API Documentation

### Authentication
All APIs (except login) require JWT token in Authorization header:
```
Authorization: Bearer <jwt-token>
```

### User Service APIs
- `POST /api/users/login` - User login
- `POST /api/users` - Create user
- `GET /api/users` - Get users (paginated)
- `GET /api/users/{id}` - Get user by ID
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Deactivate user

### Example Login Request
```json
POST /api/users/login
{
  "username": "admin",
  "password": "password123"
}
```

### Example Response
```json
{
  "success": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresAt": "2024-01-01T12:00:00Z",
    "user": {
      "id": "guid",
      "username": "admin",
      "email": "admin@agency.com",
      "role": "admin"
    }
  }
}
```

## 🔒 Security

### JWT Configuration
Update JWT settings in `appsettings.json`:
```json
{
  "Jwt": {
    "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "Agency.System",
    "Audience": "Agency.Users",
    "ExpiryHours": 24
  }
}
```

### Agency Isolation
Each request is automatically isolated by Agency ID extracted from JWT token.

## 🐳 Docker

### Build Images
```bash
# Build all images
docker-compose build

# Build specific service
docker-compose build user-service
```

### Environment Variables
Key environment variables in `docker-compose.yml`:
- `ConnectionStrings__DefaultConnection` - SQL Server connection
- `RabbitMQ__HostName` - RabbitMQ host
- `Redis__ConnectionString` - Redis connection

## 📊 Monitoring

### Health Checks
- Service health: `GET /health`
- Database health: Included in health checks

### Logging
- Structured logging with Serilog
- Logs stored in `/logs` directory
- Console and file output

## 🤝 Contributing

1. Fork the repository
2. Create feature branch
3. Make changes
4. Add tests
5. Submit pull request

## 📄 License

This project is licensed under the MIT License.

## 🆘 Troubleshooting

### Common Issues

1. **SQL Server connection failed**
   - Ensure Docker Desktop is running
   - Wait for SQL Server to fully initialize (30-60 seconds)

2. **Port already in use**
   - Stop existing services: `docker-compose down`
   - Check for other applications using ports 5000-5301

3. **Build errors**
   - Ensure .NET 8 SDK is installed
   - Clean solution: `dotnet clean`
   - Restore packages: `dotnet restore`

4. **RabbitMQ connection failed**
   - Verify RabbitMQ is running: http://localhost:15672
   - Check credentials in configuration

### Get Help
- Check logs: `docker-compose logs -f`
- View service status: `docker-compose ps`
- Restart services: `docker-compose restart`
