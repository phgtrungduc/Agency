# Kiến trúc hệ thống Agency

## Tổng quan

Tôi đề xuất một kiến trúc **Microservices** và **Event-Driven Architecture (EDA)** để đảm bảo tính linh hoạt, khả năng mở rộng (scalability) và khả năng thích ứng với các nghiệp vụ khác trong tương lai. Kiến trúc này sẽ giúp các nghiệp vụ độc lập (bất động sản, xuất nhập khẩu, thiết kế) phát triển riêng biệt mà không ảnh hưởng đến nhau.

## 1. Các thành phần chính

### Client-side (Frontend)

- **Ứng dụng web (Web App)**: Được xây dựng với các framework hiện đại như React hoặc Vue.js
- **Ứng dụng di động (Mobile App)**: Cho Android và iOS được phát triển bằng React Native hoặc Flutter để tái sử dụng code

### Server-side (Backend)

#### API Gateway
- Điểm truy cập duy nhất cho tất cả các request từ frontend
- Nhiệm vụ: xác thực (authentication), phân quyền (authorization), định tuyến (routing) và cân bằng tải (load balancing)

#### Microservices
Các dịch vụ nhỏ, độc lập, tập trung vào một nghiệp vụ cụ thể:

- **User Service**: Quản lý thông tin người dùng, phân quyền
- **Office Service**: Quản lý văn phòng môi giới, nhân sự, cơ chế xét duyệt nội bộ
- **Inventory Service**: Quản lý kho hàng bất động sản (tải lên, phân loại, gắn nhãn, cảnh báo tồn kho)
- **Transaction Service**: Theo dõi tiến độ giao dịch, lịch sử tương tác và các công việc liên quan
- **CRM Service**: Quản lý danh bạ khách hàng, lịch sử giao dịch và sở thích
- **Report & Analytics Service**: Cung cấp các báo cáo tổng hợp, phân tích dữ liệu
- **Notification Service**: Gửi thông báo (email, push notification) cho các hoạt động quan trọng như lịch hẹn, cảnh báo giao dịch

#### Messaging Queue (MQ)
- Sử dụng các công cụ như RabbitMQ hoặc Kafka
- Các microservices giao tiếp bất đồng bộ (asynchronously) thông qua các sự kiện (events)
- Giúp giảm sự phụ thuộc lẫn nhau

### Database

- **Polyglot persistence**: Mỗi microservice sẽ có một cơ sở dữ liệu riêng
- **Cơ sở dữ liệu quan hệ** (PostgreSQL, MySQL): Cho các dữ liệu có cấu trúc và cần tính nhất quán cao (như thông tin giao dịch, người dùng)
- **Cơ sở dữ liệu NoSQL** (MongoDB, ElasticSearch): Cho các dữ liệu phi cấu trúc hoặc cần tốc độ tìm kiếm nhanh (như kho hàng bất động sản, logs)

### Infrastructure

- **Docker**: Đóng gói (containerize) các microservices
- **Kubernetes**: Tự động hóa việc triển khai, mở rộng và quản lý các container
- **Cloud Services**: AWS, Google Cloud hoặc Azure

## 2. Tính năng cụ thể của các phần

Dựa trên tài liệu "Agency_Overview.pdf", các tính năng cốt lõi của MVP sẽ được chia thành các microservices như sau:

### 2.1 Inventory Service

- **Đăng tải và quản lý BĐS**: Cho phép môi giới trong văn phòng đăng tải thông tin chi tiết về các BĐS, bao gồm thông tin cơ bản, hình ảnh, tình trạng pháp lý, giá cả và trạng thái bán hàng
- **Phân loại và gắn nhãn tự động**: Hệ thống tự động phân loại BĐS theo loại hình, khu vực, mức giá và gắn nhãn trạng thái (mới, đang bán, khó bán, đã bán)
- **Cảnh báo hàng tồn**: Tự động cảnh báo các BĐS đã đăng lâu mà chưa có giao dịch, giúp văn phòng điều chỉnh chiến lược bán hàng
- **Tìm kiếm và lọc nâng cao**: Công cụ tìm kiếm mạnh mẽ giúp môi giới nhanh chóng tìm được BĐS phù hợp với nhu cầu khách hàng
- **Hiển thị thời gian cập nhật**: Để tăng tính minh bạch và độ tin cậy của thông tin

### 2.2 Transaction Service

- **Theo dõi tiến độ giao dịch**: Ghi lại các bước trong quy trình bán hàng (xem nhà, đàm phán, ký hợp đồng, thanh toán) và cảnh báo khi có chậm trễ
- **Lịch sử tương tác và công việc**: Hệ thống cho phép ghi lại lịch sử tương tác (cuộc gọi, email, tin nhắn, cuộc họp) và các công việc cần xử lý liên quan đến từng giao dịch, giúp môi giới có cái nhìn toàn diện và không bỏ sót bất kỳ thông tin quan trọng nào

### 2.3 CRM Service

- **Cơ sở dữ liệu khách hàng tập trung**: Lưu trữ thông tin khách hàng, lịch sử giao dịch và sở thích của họ
- **Phân quyền truy cập**: Môi giới chỉ có thể truy cập khách hàng của mình, đảm bảo tính riêng tư và cạnh tranh công bằng
- **Nhắc nhở và theo dõi**: Hệ thống nhắc nhở các cuộc hẹn, gọi điện follow-up và các hoạt động chăm sóc khách hàng

### 2.4 Office Service

- **Quản lý nhân sự**: Lãnh đạo văn phòng có thể quản lý thông tin nhân viên, phân quyền truy cập hệ thống và theo dõi hiệu suất làm việc
- **Cơ chế xét duyệt nội bộ**: Cho phép lãnh đạo văn phòng xét duyệt các BĐS do nhân viên đăng tải trước khi công khai, đảm bảo chất lượng thông tin
- **Báo cáo tổng hợp**: Cung cấp báo cáo tổng quan về hoạt động của toàn văn phòng, bao gồm số lượng BĐS, giao dịch và doanh thu
- **Quản lý chi phí và doanh thu**: Theo dõi các khoản chi phí vận hành và doanh thu từ giao dịch để tính toán lợi nhuận

## 3. Đề xuất thiết kế Database (DB)

Sử dụng mô hình cơ sở dữ liệu quan hệ (ví dụ: PostgreSQL) cho các microservices chính để đảm bảo tính toàn vẹn dữ liệu. Dưới đây là phác thảo các bảng chính cho từng dịch vụ:

### 3.1 Inventory Service

#### Bảng Properties
```sql
property_id (PK)
title
description
type
area
price
legal_status
sale_status
posted_by_user_id (FK to Users.user_id)
office_id (FK to Offices.office_id)
posted_date
last_updated_date
```

#### Bảng Property_Images
```sql
image_id (PK)
property_id (FK)
image_url
```

#### Bảng Property_Tags
```sql
tag_id (PK)
property_id (FK)
tag_name
```

### 3.2 Transaction Service

#### Bảng Transactions
```sql
transaction_id (PK)
property_id (FK)
buyer_customer_id (FK to Customers.customer_id)
seller_user_id (FK to Users.user_id)
buyer_agent_id (FK to Users.user_id)
transaction_status
start_date
completion_date
```

#### Bảng Transaction_Logs
```sql
log_id (PK)
transaction_id (FK)
log_type (e.g., 'viewing', 'negotiation', 'contract_signed')
log_details
timestamp
```

### 3.3 CRM Service

#### Bảng Customers
```sql
customer_id (PK)
name
phone_number
email
preferences (JSONB for flexible data)
assigned_agent_id (FK to Users.user_id)
created_date
```

#### Bảng Customer_Interactions
```sql
interaction_id (PK)
customer_id (FK)
agent_id (FK)
interaction_type (e.g., 'call', 'email', 'meeting')
notes
timestamp
```

### 3.4 Office Service

#### Bảng Offices
```sql
office_id (PK)
office_name
office_manager_id (FK to Users.user_id)
```

#### Bảng Users
```sql
user_id (PK)
username
password_hash
email
full_name
role (e.g., 'agent', 'manager', 'admin')
office_id (FK)
```

#### Bảng Internal_Approvals
```sql
approval_id (PK)
property_id (FK)
approver_id (FK)
status (e.g., 'pending', 'approved', 'rejected')
comments
timestamp
```

## 4. Khả năng mở rộng cho nghiệp vụ khác

Để mở rộng sang các nghiệp vụ như xuất nhập khẩu hoặc thiết kế, ta chỉ cần thêm các microservices mới, ví dụ:

- **Import-Export Service**: Quản lý đơn hàng, kho bãi, vận chuyển
- **Design Service**: Quản lý dự án, tài nguyên thiết kế, khách hàng

Các dịch vụ mới này sẽ giao tiếp với các dịch vụ chung như User Service và CRM Service thông qua Messaging Queue, đảm bảo hệ thống có thể mở rộng mà không cần thay đổi kiến trúc cốt lõi.