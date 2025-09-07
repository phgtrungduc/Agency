# Agency Gateway Service

## Mô tả
API Gateway là điểm vào duy nhất cho toàn bộ hệ thống Agency Microservices. Sử dụng YARP (Yet Another Reverse Proxy) để định tuyến requests đến các microservices phù hợp.

## Chức năng chính

### 🔀 **Reverse Proxy & Load Balancing**
- Định tuyến requests đến các microservices
- Load balancing giữa multiple instances
- Health checks cho downstream services

### 🔐 **Authentication & Authorization**
- JWT token validation
- Agency isolation middleware
- User context propagation

### 📊 **Monitoring & Logging**
- Request/Response logging
- Performance metrics
- Error handling và reporting

### 🛡️ **Security**
- CORS configuration
- Rate limiting (có thể enable)
- Request validation

## Endpoints

### Core Services
- `/api/users/**` → User Service (Port 5001)
- `/api/agencies/**` → Agency Service (Port 5002)
- `/api/inventory/**` → Inventory Service (Port 5003)
- `/api/transactions/**` → Transaction Service (Port 5004)

### Business Services
- `/api/crm/**` → CRM Service (Port 5201)
- `/api/marketing/**` → Marketing Service (Port 5202)
- `/api/documents/**` → Document Service (Port 5203)
- `/api/notifications/**` → Notification Service (Port 5204)

### Domain Services
- `/api/realestate/**` → Real Estate Service (Port 5301)

## Configuration

### appsettings.json
```json
{
  "ReverseProxy": {
    "Routes": {
      "user-route": {
        "ClusterId": "user-cluster",
        "Match": {
          "Path": "/api/users/{**catch-all}"
        }
      }
    },
    "Clusters": {
      "user-cluster": {
        "Destinations": {
          "destination1": {
            "Address": "http://localhost:5001/"
          }
        }
      }
    }
  }
}
```

## Middleware Pipeline

1. **Serilog Request Logging**
2. **CORS**
3. **Authentication (JWT)**
4. **Authorization**
5. **Agency Isolation** - Thêm Agency ID vào headers
6. **Request Logging** - Log chi tiết requests
7. **Error Handling** - Global exception handling
8. **YARP Reverse Proxy**

## Chạy Service

```bash
# Development
dotnet run

# Production
dotnet run --environment Production

# Docker
docker build -t agency-gateway .
docker run -p 5000:80 agency-gateway
```

## Health Checks
- **Endpoint**: `/health`
- **Status**: Kiểm tra kết nối đến downstream services

## Monitoring
- **Logs**: Structured logging với Serilog
- **Metrics**: Request count, response time, error rate
- **Tracing**: Request correlation IDs

## Dependencies
- YARP.ReverseProxy
- Microsoft.AspNetCore.Authentication.JwtBearer
- Serilog.AspNetCore
- Agency.Shared.Security
