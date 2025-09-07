# Transaction Service

## Mô tả
Transaction Service quản lý tất cả các giao dịch trong hệ thống Agency. Service này xử lý các giao dịch mua bán, thuê, và các loại giao dịch khác giữa khách hàng và agency.

## Chức năng chính

### 💰 **Transaction Management**
- Tạo và quản lý giao dịch
- Theo dõi trạng thái giao dịch
- Xử lý thanh toán
- Quản lý hoa hồng

### 📋 **Transaction Types**
- **Sale** - Giao dịch bán
- **Rent** - Giao dịch thuê
- **Lease** - Giao dịch cho thuê dài hạn
- **Service** - Giao dịch dịch vụ

### 🔄 **Workflow Management**
- Transaction lifecycle management
- Status transitions
- Approval workflows
- Document management

### 📊 **Financial Tracking**
- Revenue tracking
- Commission calculations
- Payment status monitoring
- Financial reporting

## API Endpoints

### Transaction CRUD
```http
GET /api/transactions
GET /api/transactions/{id}
POST /api/transactions
PUT /api/transactions/{id}
DELETE /api/transactions/{id}
```

### Transaction Workflow
```http
POST /api/transactions/{id}/approve
POST /api/transactions/{id}/reject
POST /api/transactions/{id}/complete
POST /api/transactions/{id}/cancel
```

### Financial Operations
```http
GET /api/transactions/{id}/payments
POST /api/transactions/{id}/payments
GET /api/transactions/{id}/commission
PUT /api/transactions/{id}/commission
```

### Reporting
```http
GET /api/transactions/reports/revenue
GET /api/transactions/reports/commission
GET /api/transactions/reports/summary
```

## Data Models

### TransactionEntity
```csharp
public class TransactionEntity : BaseTenantEntity
{
    public Guid InventoryId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid? BrokerId { get; set; }
    public string Type { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; }
    public string? Metadata { get; set; } // JSON
}
```

### Request/Response DTOs
- `CreateTransactionRequest` - Tạo giao dịch mới
- `UpdateTransactionRequest` - Cập nhật giao dịch
- `TransactionDto` - Thông tin giao dịch
- `PaymentDto` - Thông tin thanh toán

## Business Logic

### Transaction Status Flow
```
Draft → Pending → Approved → In Progress → Completed
  ↓       ↓         ↓           ↓
Cancelled ← Rejected ← Cancelled ← Failed
```

### Status Definitions
- **Draft** - Bản nháp, chưa submit
- **Pending** - Chờ duyệt
- **Approved** - Đã duyệt, sẵn sàng thực hiện
- **In Progress** - Đang thực hiện
- **Completed** - Hoàn thành
- **Cancelled** - Đã hủy
- **Rejected** - Bị từ chối
- **Failed** - Thất bại

### Commission Calculation
```csharp
public decimal CalculateCommission(decimal amount, decimal rate, string type)
{
    return type switch
    {
        "Sale" => amount * rate / 100,
        "Rent" => amount * rate / 100 * 12, // Annual calculation
        "Lease" => amount * rate / 100,
        _ => 0
    };
}
```

### Payment Processing
- Multiple payment methods support
- Installment payments
- Payment scheduling
- Payment verification

## Configuration

### Transaction Settings
```json
{
  "Transaction": {
    "DefaultCommissionRate": 3.0,
    "MaxTransactionAmount": 10000000,
    "RequireApprovalAbove": 1000000,
    "AutoCompleteAfterDays": 30
  },
  "PaymentMethods": [
    "Cash",
    "BankTransfer",
    "CreditCard",
    "Installment"
  ],
  "CommissionRates": {
    "Sale": 3.0,
    "Rent": 10.0,
    "Lease": 5.0,
    "Service": 15.0
  }
}
```

## Business Rules

### Validation Rules
- Inventory item phải available
- Customer phải tồn tại
- Amount phải > 0
- Broker phải thuộc agency

### Approval Workflow
- Transactions > 1M VND cần approval
- Manager approval required
- Audit trail cho approvals

### Inventory Integration
- Check inventory availability
- Reserve inventory khi tạo transaction
- Update inventory status khi complete

## Events Published

### Transaction Events
```csharp
public record TransactionCreatedEvent(Guid TransactionId, Guid InventoryId, decimal Amount);
public record TransactionApprovedEvent(Guid TransactionId, Guid ApprovedBy);
public record TransactionCompletedEvent(Guid TransactionId, decimal FinalAmount);
public record PaymentReceivedEvent(Guid TransactionId, decimal Amount, string Method);
```

## Integration Points

### Inventory Service
- Check item availability
- Reserve/release inventory
- Update item status

### Customer Service (CRM)
- Customer validation
- Customer transaction history
- Customer credit checks

### User Service
- Broker validation
- User permissions
- Commission tracking

### Notification Service
- Transaction status updates
- Payment reminders
- Completion notifications

## Dependencies
- Entity Framework Core
- AutoMapper
- MediatR
- FluentValidation
- Hangfire (for scheduled tasks)

## Chạy Service

```bash
# Development
dotnet run --urls="https://localhost:5004"

# Production
dotnet run --environment Production

# Docker
docker build -t agency-transactionservice .
docker run -p 5004:80 agency-transactionservice
```

## Database
- **Primary**: SQL Server
- **Tables**: Transactions, Payments, CommissionRecords
- **Indexes**: Status, CustomerId, InventoryId, CreatedAt

## Financial Features

### Revenue Tracking
- Daily/Monthly/Yearly revenue reports
- Revenue by transaction type
- Revenue by broker
- Profit margin analysis

### Commission Management
- Automatic commission calculation
- Commission payment tracking
- Broker performance metrics
- Commission adjustments

### Payment Processing
- Payment gateway integration ready
- Multiple currency support
- Exchange rate handling
- Payment reconciliation

## Monitoring
- Health checks: Database connectivity
- Metrics: Transaction volume, success rate
- Logging: All transaction operations
- Alerts: Failed transactions, high-value transactions

## Security
- Financial data encryption
- PCI compliance ready
- Audit logging for all financial operations
- Role-based access to financial data
- Transaction approval workflows
