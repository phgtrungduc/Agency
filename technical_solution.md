# Giải pháp Kỹ thuật Hệ thống Agency Bất động sản

## Tổng quan

Dựa trên phân tích yêu cầu từ `Agency_Overview.txt` và các vấn đề của môi giới đầu chủ (`Van_de_dau_chu.txt`) và môi giới đầu khách (`Van_de_dau_khach.txt`), hệ thống được thiết kế theo kiến trúc **Microservices** và **Event-Driven Architecture** để giải quyết các pain points chính và tối ưu hóa quy trình làm việc.

## 1. Kiến trúc Tổng thể

### 1.1 Sơ đồ Kiến trúc Tổng quan

#### 1.1.1 Kiến trúc Tổng thể
```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                                    PRESENTATION LAYER                           │
├─────────────────┬─────────────────┬─────────────────┬─────────────────────────┤
│   Web Client    │  Mobile Client  │   Admin Panel   │    Third-party Apps     │
│  (React.js)     │ (React Native)  │  (React.js)     │   (Zalo, Facebook)      │
└─────────┬───────┴─────────┬───────┴─────────┬───────┴─────────────────────────┘
          │                 │                 │
          └─────────────────┼─────────────────┘
                            │
┌───────────────────────────▼─────────────────────────────────────────────────────┐
│                                    API GATEWAY LAYER                            │
├─────────────────────────────────────────────────────────────────────────────────┤
│  Kong / AWS API Gateway                                                         │
│  • Authentication & Authorization                                               │
│  • Rate Limiting                                                                │
│  • Request Routing                                                              │
│  • Load Balancing                                                               │
│  • API Versioning                                                               │
└───────────────────────────┬─────────────────────────────────────────────────────┘
                            │
┌───────────────────────────▼─────────────────────────────────────────────────────┐
│                                  MICROSERVICES LAYER                            │
├─────────────────┬─────────────────┬─────────────────┬─────────────────────────┤
│   User Service  │  Office Service │ Inventory Service│  Transaction Service    │
│  • Auth/User Mgmt│  • Office Mgmt  │  • Property Mgmt │  • Transaction Tracking│
│  • Permissions   │  • Staff Mgmt   │  • AI/ML Features│  • Appointment Mgmt    │
│  • OAuth         │  • Approvals    │  • Search Engine │  • Progress Tracking   │
└─────────┬───────┴─────────┬───────┴─────────┬───────┴─────────────────────────┘
          │                 │                 │
┌─────────▼───────┬─────────▼───────┬─────────▼───────┬─────────────────────────┐
│   CRM Service   │ Marketing Service│ Notification Svc│  Document Service      │
│  • Customer Mgmt│  • Auto Marketing│  • Email/SMS    │  • Contract Generation │
│  • Interactions │  • Multi-platform│  • Push Notif   │  • Legal Documents     │
│  • Follow-ups   │  • Campaign Mgmt │  • Scheduling   │  • Online Notarization │
└─────────┬───────┴─────────┬───────┴─────────┬───────┴─────────────────────────┘
          │                 │                 │
┌─────────▼─────────────────▼─────────────────▼─────────────────────────────────┐
│                              Analytics Service                                │
│  • Real-time Dashboard                                                        │
│  • Performance Reports                                                        │
│  • Market Analytics                                                           │
│  • Predictive Analytics                                                       │
└─────────────────────────────────────────────────────────────────────────────────┘
```

#### 1.1.2 Kiến trúc Data Layer
```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                                    DATA LAYER                                   │
├─────────────────┬─────────────────┬─────────────────┬─────────────────────────┤
│   PostgreSQL    │   Elasticsearch │     Redis       │      AWS S3             │
│  • User Data    │  • Property     │  • Session Mgmt │  • Images & Videos      │
│  • Properties   │    Search       │  • Cache        │  • Documents            │
│  • Transactions │  • Customer     │  • Rate Limiting│  • Marketing Materials  │
│  • CRM Data     │    Search       │  • Notifications│                         │
└─────────┬───────┴─────────┬───────┴─────────┬───────┴─────────────────────────┘
          │                 │                 │
┌─────────▼─────────────────▼─────────────────▼─────────────────────────────────┐
│                              MESSAGE QUEUE LAYER                              │
├─────────────────────────────────────────────────────────────────────────────────┤
│  Apache Kafka                                                                   │
│  • Event Streaming                                                             │
│  • Service Communication                                                       │
│  • Data Pipeline                                                               │
│  • Event Sourcing                                                              │
└─────────────────────────────────────────────────────────────────────────────────┘
```

#### 1.1.3 Kiến trúc Infrastructure
```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                                INFRASTRUCTURE LAYER                            │
├─────────────────┬─────────────────┬─────────────────┬─────────────────────────┤
│   Kubernetes    │   Docker        │   AWS/GCP       │   Monitoring Stack      │
│  • Orchestration│  • Containers   │  • Cloud        │  • Prometheus           │
│  • Auto-scaling │  • Microservices│    Services     │  • Grafana              │
│  • Load Balance │  • CI/CD        │  • Storage      │  • ELK Stack            │
│  • Service Mesh │  • Deployment   │  • Networking   │  • Alerting             │
└─────────────────┴─────────────────┴─────────────────┴─────────────────────────┘
```

#### 1.1.4 Luồng Dữ liệu (Data Flow)
```
┌─────────────┐    ┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│   Client    │───▶│ API Gateway │───▶│ Microservice│───▶│ Database    │
│  Request    │    │             │    │             │    │             │
└─────────────┘    └─────────────┘    └─────────────┘    └─────────────┘
       │                   │                   │                   │
       │                   │                   │                   │
       ▼                   ▼                   ▼                   ▼
┌─────────────┐    ┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│   Client    │◀───│ API Gateway │◀───│ Microservice│◀───│ Database    │
│  Response   │    │             │    │             │    │             │
└─────────────┘    └─────────────┘    └─────────────┘    └─────────────┘

Event-Driven Communication:
┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│ Service A   │───▶│   Kafka     │───▶│ Service B   │
│ (Producer)  │    │ (Event Bus) │    │(Consumer)   │
└─────────────┘    └─────────────┘    └─────────────┘
```

#### 1.1.5 Security Architecture
```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                                SECURITY LAYERS                                  │
├─────────────────┬─────────────────┬─────────────────┬─────────────────────────┤
│   WAF/CloudFlare│   API Gateway   │   Microservices │   Database Layer        │
│  • DDoS Protection│  • Rate Limiting│  • JWT Auth     │  • Data Encryption     │
│  • Bot Protection│  • API Key Mgmt │  • RBAC         │  • Connection Security  │
│  • SSL/TLS       │  • CORS         │  • Input Validation│  • Audit Logging     │
└─────────────────┴─────────────────┴─────────────────┴─────────────────────────┘
```

#### 1.1.6 Scalability Architecture
```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                              SCALABILITY PATTERNS                               │
├─────────────────┬─────────────────┬─────────────────┬─────────────────────────┤
│   Horizontal    │   Vertical      │   Database      │   Cache Layer           │
│   Scaling       │   Scaling       │   Scaling       │                         │
│  • Auto-scaling │  • Resource     │  • Read Replicas│  • Redis Cluster        │
│  • Load Balance │    Optimization │  • Sharding     │  • CDN                  │
│  • Microservices│  • Performance  │  • Partitioning │  • Distributed Cache    │
└─────────────────┴─────────────────┴─────────────────┴─────────────────────────┘
```

### 1.2 Công nghệ Stack

#### Frontend
- **Web App**: React.js + TypeScript + Ant Design
- **Mobile App**: React Native + TypeScript
- **Admin Panel**: React.js + Material-UI

#### Backend
- **API Gateway**: Kong hoặc AWS API Gateway
- **Microservices**: Node.js + Express.js + TypeScript
- **Message Queue**: Apache Kafka
- **Event Store**: EventStoreDB

#### Database
- **Primary DB**: PostgreSQL (cho dữ liệu có cấu trúc)
- **Search Engine**: Elasticsearch (cho tìm kiếm BĐS)
- **Cache**: Redis (cho session và cache)
- **File Storage**: AWS S3 (cho hình ảnh, video)

#### Infrastructure
- **Containerization**: Docker + Kubernetes
- **Cloud**: AWS hoặc Google Cloud Platform
- **Monitoring**: Prometheus + Grafana
- **Logging**: ELK Stack (Elasticsearch, Logstash, Kibana)

## 2. Microservices Chi tiết

### 2.1 User Service
**Mục đích**: Quản lý người dùng, xác thực, phân quyền

**Tính năng chính**:
- Đăng ký, đăng nhập, quản lý profile
- Phân quyền theo role (môi giới, quản lý, admin)
- Quản lý session và token
- Tích hợp OAuth (Google, Facebook)

**API Endpoints**:
```
POST /api/users/register
POST /api/users/login
GET /api/users/profile
PUT /api/users/profile
POST /api/users/logout
GET /api/users/{id}/permissions
```

### 2.2 Office Service
**Mục đích**: Quản lý văn phòng, nhân sự, cơ chế xét duyệt

**Tính năng chính**:
- Quản lý thông tin văn phòng
- Quản lý nhân sự và phân quyền
- Cơ chế xét duyệt nội bộ cho BĐS
- Báo cáo hiệu suất văn phòng

**API Endpoints**:
```
GET /api/offices
POST /api/offices
GET /api/offices/{id}/staff
POST /api/offices/{id}/approvals
GET /api/offices/{id}/reports
```

### 2.3 Inventory Service
**Mục đích**: Quản lý kho hàng BĐS thông minh

**Tính năng chính**:
- Đăng tải và quản lý BĐS
- Phân loại và gắn nhãn tự động (AI/ML)
- Cảnh báo hàng tồn
- Tìm kiếm và lọc nâng cao
- Quản lý hình ảnh và video

**API Endpoints**:
```
POST /api/properties
GET /api/properties/search
PUT /api/properties/{id}
DELETE /api/properties/{id}
POST /api/properties/{id}/images
GET /api/properties/expired
POST /api/properties/{id}/tags
```

**AI/ML Features**:
- Tự động phân loại BĐS dựa trên mô tả
- Gợi ý giá dựa trên thị trường
- Phát hiện BĐS có khả năng bán cao
- Cảnh báo thời gian tồn kho

### 2.4 Transaction Service
**Mục đích**: Theo dõi giao dịch và quy trình bán hàng

**Tính năng chính**:
- Theo dõi tiến độ giao dịch
- Lịch sử tương tác và công việc
- Quản lý lịch hẹn xem nhà
- Theo dõi đàm phán và chốt giao dịch
- Quản lý thủ tục pháp lý

**API Endpoints**:
```
POST /api/transactions
GET /api/transactions/{id}/progress
POST /api/transactions/{id}/activities
POST /api/transactions/{id}/appointments
PUT /api/transactions/{id}/status
GET /api/transactions/upcoming
```

### 2.5 CRM Service
**Mục đích**: Quản lý khách hàng và mối quan hệ

**Tính năng chính**:
- Quản lý danh bạ khách hàng
- Lịch sử tương tác và giao dịch
- Phân loại khách hàng tiềm năng
- Nhắc nhở và follow-up tự động
- Báo cáo hiệu suất môi giới

**API Endpoints**:
```
POST /api/customers
GET /api/customers/search
PUT /api/customers/{id}
POST /api/customers/{id}/interactions
GET /api/customers/{id}/history
POST /api/customers/reminders
```

### 2.6 Marketing Service
**Mục đích**: Hỗ trợ marketing và quảng bá BĐS

**Tính năng chính**:
- Tạo tài liệu marketing tự động
- Đăng bài đa nền tảng
- Quản lý chiến dịch quảng cáo
- Phân tích hiệu quả marketing
- Tích hợp với mạng xã hội

**API Endpoints**:
```
POST /api/marketing/materials
POST /api/marketing/posts
GET /api/marketing/campaigns
POST /api/marketing/ads
GET /api/marketing/analytics
```

### 2.7 Notification Service
**Mục đích**: Gửi thông báo và nhắc nhở

**Tính năng chính**:
- Email notifications
- Push notifications (mobile)
- SMS notifications
- In-app notifications
- Lịch nhắc nhở tự động

**API Endpoints**:
```
POST /api/notifications/send
POST /api/notifications/schedule
GET /api/notifications/history
PUT /api/notifications/preferences
```

### 2.8 Document Service
**Mục đích**: Quản lý tài liệu và hợp đồng

**Tính năng chính**:
- Tạo hợp đồng tự động
- Quản lý hồ sơ pháp lý
- Công chứng online
- Lưu trữ tài liệu an toàn
- Theo dõi trạng thái hồ sơ

**API Endpoints**:
```
POST /api/documents/contracts
POST /api/documents/legal
GET /api/documents/{id}/status
POST /api/documents/notarize
GET /api/documents/search
```

### 2.9 Analytics Service
**Mục đích**: Phân tích dữ liệu và báo cáo

**Tính năng chính**:
- Báo cáo tổng hợp
- Phân tích hiệu suất
- Dashboard real-time
- Dự báo thị trường
- Phân tích hành vi khách hàng

**API Endpoints**:
```
GET /api/analytics/dashboard
GET /api/analytics/reports
GET /api/analytics/performance
POST /api/analytics/forecast
GET /api/analytics/trends
```

## 3. Thiết kế Database

### 3.1 Sơ đồ Database (Entity Relationship Diagram)

#### 3.1.1 Entity Relationship Diagram (ERD)
```
                                    ┌─────────────────┐
                                    │    OFFICES      │
                                    │                 │
                                    │ id (PK)         │
                                    │ name            │
                                    │ address         │
                                    │ phone           │
                                    │ manager_id (FK) │
                                    │ is_active       │
                                    │ created_at      │
                                    └─────────┬───────┘
                                              │
                                              │ 1:N
                                              │
                                    ┌─────────▼───────┐
                                    │     USERS       │
                                    │                 │
                                    │ id (PK)         │
                                    │ username        │
                                    │ email           │
                                    │ password_hash   │
                                    │ full_name       │
                                    │ phone           │
                                    │ role            │
                                    │ office_id (FK)  │
                                    │ is_active       │
                                    │ created_at      │
                                    │ updated_at      │
                                    └─────────┬───────┘
                                              │
                                              │ 1:N
                                              │
                    ┌─────────────────────────┼─────────────────────────┐
                    │                         │                         │
                    │ 1:N                     │ 1:N                     │ 1:N
                    │                         │                         │
            ┌───────▼──────┐        ┌─────────▼───────┐        ┌───────▼──────┐
            │  PROPERTIES  │        │   CUSTOMERS     │        │ TRANSACTIONS │
            │              │        │                 │        │              │
            │ id (PK)      │        │ id (PK)         │        │ id (PK)      │
            │ title        │        │ name            │        │ property_id  │
            │ description  │        │ phone           │        │ buyer_customer│
            │ property_type│        │ email           │        │ seller_agent │
            │ area         │        │ address         │        │ buyer_agent  │
            │ price        │        │ customer_type   │        │ status       │
            │ address      │        │ preferences     │        │ type         │
            │ district     │        │ status          │        │ price        │
            │ city         │        │ assigned_agent  │        │ commission_  │
            │ legal_status │        │ office_id (FK)  │        │   rate       │
            │ sale_status  │        │ created_at      │        │ commission_  │
            │ posted_by    │        │ updated_at      │        │   amount     │
            │ office_id    │        │                 │        │ start_date   │
            │ is_approved  │        │                 │        │ completion_  │
            │ approved_by  │        │                 │        │   date       │
            │ posted_date  │        │                 │        │ created_at   │
            │ expires_at   │        │                 │        │ updated_at   │
            │ view_count   │        │                 │        │              │
            └───────┬──────┘        └─────────┬───────┘        └───────┬──────┘
                    │                         │                         │
                    │ 1:N                     │ 1:N                     │ 1:N
                    │                         │                         │
            ┌───────▼──────┐        ┌─────────▼───────┐        ┌───────▼──────┐
            │ PROPERTY_    │        │ CUSTOMER_       │        │ TRANSACTION_ │
            │ IMAGES       │        │ INTERACTIONS    │        │ ACTIVITIES   │
            │              │        │                 │        │              │
            │ id (PK)      │        │ id (PK)         │        │ id (PK)      │
            │ property_id  │        │ customer_id     │        │ transaction_ │
            │ image_url    │        │ agent_id        │        │   id         │
            │ image_type   │        │ interaction_    │        │ activity_type│
            │ is_primary   │        │   type          │        │ description  │
            │ created_at   │        │ subject         │        │ performed_by │
            │              │        │ notes           │        │ scheduled_at │
            │              │        │ scheduled_at    │        │ completed_at │
            │              │        │ completed_at    │        │ created_at   │
            │              │        │ created_at      │        │              │
            └──────────────┘        └─────────────────┘        └──────────────┘

            ┌───────┐
            │ PROPERTY_TAGS │
            │               │
            │ id (PK)       │
            │ property_id   │
            │ tag_name      │
            │ tag_type      │
            │ created_at    │
            └───────┘

            ┌───────┐
            │ APPOINTMENTS │
            │              │
            │ id (PK)      │
            │ transaction_ │
            │   id         │
            │ property_id  │
            │ customer_id  │
            │ agent_id     │
            │ appointment_ │
            │   type       │
            │ scheduled_at │
            │ duration     │
            │ status       │
            │ notes        │
            │ created_at   │
            └───────┘

            ┌───────┐
            │ MARKETING_   │
            │ MATERIALS    │
            │              │
            │ id (PK)      │
            │ property_id  │
            │ material_    │
            │   type       │
            │ title        │
            │ content      │
            │ file_url     │
            │ created_by   │
            │ created_at   │
            └───────┘

            ┌───────┐
            │ NOTIFICATIONS │
            │               │
            │ id (PK)       │
            │ user_id       │
            │ notification_ │
            │   type        │
            │ title         │
            │ message       │
            │ is_read       │
            │ scheduled_at  │
            │ sent_at       │
            │ created_at    │
            └───────┘

            ┌───────┐
            │ PROPERTY_VIEWS │
            │                │
            │ id (PK)        │
            │ property_id    │
            │ user_id        │
            │ viewed_at      │
            └───────┘

            ┌───────┐
            │ USER_SESSIONS │
            │               │
            │ id (PK)       │
            │ user_id       │
            │ token         │
            │ expires_at    │
            │ created_at    │
            └───────┘
```

#### 3.1.2 Sơ đồ Quan hệ Chi tiết
```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                              DETAILED RELATIONSHIPS                             │
└─────────────────────────────────────────────────────────────────────────────────┘

                    ┌─────────────────┐
                    │    OFFICES      │
                    │                 │
                    │ • id (PK)       │
                    │ • name          │
                    │ • manager_id    │
                    │ • is_active     │
                    └─────────┬───────┘
                              │ 1:N
                              │
                    ┌─────────▼───────┐
                    │     USERS       │
                    │                 │
                    │ • id (PK)       │
                    │ • office_id (FK)│
                    │ • role          │
                    │ • is_active     │
                    └─────────┬───────┘
                              │ 1:N
                              │
        ┌─────────────────────┼─────────────────────┐
        │                     │                     │
        │ 1:N                 │ 1:N                 │ 1:N
        │                     │                     │
┌───────▼──────┐    ┌─────────▼───────┐    ┌───────▼──────┐
│ PROPERTIES   │    │   CUSTOMERS     │    │ TRANSACTIONS │
│              │    │                 │    │              │
│ • posted_by  │    │ • assigned_agent│    │ • property_id│
│ • office_id  │    │ • office_id     │    │ • buyer_cust │
│ • approved_by│    │                 │    │ • seller_agent│
└───────┬──────┘    └─────────┬───────┘    │ • buyer_agent│
        │                     │            └───────┬──────┘
        │ 1:N                 │ 1:N                │ 1:N
        │                     │                    │
┌───────▼──────┐    ┌─────────▼───────┐    ┌───────▼──────┐
│ PROPERTY_    │    │ CUSTOMER_       │    │ TRANSACTION_ │
│ IMAGES       │    │ INTERACTIONS    │    │ ACTIVITIES   │
│              │    │                 │    │              │
│ • property_id│    │ • customer_id   │    │ • transaction│
└──────────────┘    │ • agent_id      │    │   _id        │
                    └─────────────────┘    └──────────────┘

┌───────┐
│ PROPERTY_TAGS │
│               │
│ • property_id │
└───────┘

┌───────┐
│ APPOINTMENTS │
│              │
│ • transaction│
│   _id        │
│ • property_id│
│ • customer_id│
│ • agent_id   │
└───────┘
```

#### 3.1.3 Sơ đồ Quan hệ theo Business Domain
```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                              BUSINESS DOMAIN RELATIONSHIPS                      │
└─────────────────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────────────────┐
│                              USER MANAGEMENT DOMAIN                             │
└─────────────────────────────────────────────────────────────────────────────────┘

OFFICES (1) ──────┐
                  │ 1:N
                  ▼
USERS (N) ────────┐
                  │ 1:N (Manager)
                  ▼
USER_SESSIONS (N)

┌─────────────────────────────────────────────────────────────────────────────────┐
│                              PROPERTY MANAGEMENT DOMAIN                         │
└─────────────────────────────────────────────────────────────────────────────────┘

USERS (1) ────────┐
                  │ 1:N (Posted By)
                  ▼
PROPERTIES (N) ───┐
                  │ 1:N
                  ├──► PROPERTY_IMAGES (N)
                  ├──► PROPERTY_TAGS (N)
                  └──► PROPERTY_VIEWS (N)

OFFICES (1) ──────┐
                  │ 1:N
                  ▼
PROPERTIES (N) ───┐
                  │ 1:N (Approval)
                  ▼
USERS (1) ────────┘

┌─────────────────────────────────────────────────────────────────────────────────┐
│                              CUSTOMER MANAGEMENT DOMAIN                         │
└─────────────────────────────────────────────────────────────────────────────────┘

USERS (1) ────────┐
                  │ 1:N (Assigned Agent)
                  ▼
CUSTOMERS (N) ────┐
                  │ 1:N
                  ├──► CUSTOMER_INTERACTIONS (N)
                  └──► CUSTOMER_PREFERENCES (N)

OFFICES (1) ──────┐
                  │ 1:N
                  ▼
CUSTOMERS (N)

┌─────────────────────────────────────────────────────────────────────────────────┐
│                              TRANSACTION DOMAIN                                 │
└─────────────────────────────────────────────────────────────────────────────────┘

PROPERTIES (1) ───┐
                  │ 1:N
                  ▼
TRANSACTIONS (N) ─┐
                  │ 1:N
                  ├──► TRANSACTION_ACTIVITIES (N)
                  └──► APPOINTMENTS (N)

CUSTOMERS (1) ────┐
                  │ 1:N (Buyer)
                  ▼
TRANSACTIONS (N)

USERS (1) ────────┐
                  │ 1:N (Seller Agent)
                  ▼
TRANSACTIONS (N)

USERS (1) ────────┐
                  │ 1:N (Buyer Agent)
                  ▼
TRANSACTIONS (N)

┌─────────────────────────────────────────────────────────────────────────────────┐
│                              MARKETING & NOTIFICATION DOMAIN                    │
└─────────────────────────────────────────────────────────────────────────────────┘

PROPERTIES (1) ───┐
                  │ 1:N
                  ▼
MARKETING_MATERIALS (N)

USERS (1) ────────┐
                  │ 1:N
                  ▼
NOTIFICATIONS (N)

┌─────────────────────────────────────────────────────────────────────────────────┐
│                              AUDIT & TRACKING DOMAIN                            │
└─────────────────────────────────────────────────────────────────────────────────┘

PROPERTIES (1) ───┐
                  │ 1:N
                  ▼
PROPERTY_VIEWS (N)

USERS (1) ────────┐
                  │ 1:N
                  ▼
PROPERTY_VIEWS (N)
```

#### 3.1.4 Sơ đồ Indexes và Constraints
```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                              INDEXES & CONSTRAINTS                              │
└─────────────────────────────────────────────────────────────────────────────────┘

PRIMARY KEYS:
• users.id (UUID)
• offices.id (UUID)
• properties.id (UUID)
• customers.id (UUID)
• transactions.id (UUID)
• property_images.id (UUID)
• property_tags.id (UUID)
• customer_interactions.id (UUID)
• transaction_activities.id (UUID)
• appointments.id (UUID)
• marketing_materials.id (UUID)
• notifications.id (UUID)

FOREIGN KEYS:
• users.office_id → offices.id
• offices.manager_id → users.id
• properties.posted_by → users.id
• properties.office_id → offices.id
• properties.approved_by → users.id
• customers.assigned_agent_id → users.id
• customers.office_id → offices.id
• transactions.property_id → properties.id
• transactions.buyer_customer_id → customers.id
• transactions.seller_agent_id → users.id
• transactions.buyer_agent_id → users.id
• property_images.property_id → properties.id
• property_tags.property_id → properties.id
• customer_interactions.customer_id → customers.id
• customer_interactions.agent_id → users.id
• transaction_activities.transaction_id → transactions.id
• transaction_activities.performed_by → users.id
• appointments.transaction_id → transactions.id
• appointments.property_id → properties.id
• appointments.customer_id → customers.id
• appointments.agent_id → users.id
• marketing_materials.property_id → properties.id
• marketing_materials.created_by → users.id
• notifications.user_id → users.id

UNIQUE CONSTRAINTS:
• users.username
• users.email
• offices.name (per organization)

INDEXES:
• users.email_idx (BTREE)
• users.office_id_idx (BTREE)
• properties.posted_by_idx (BTREE)
• properties.office_id_idx (BTREE)
• properties.sale_status_idx (BTREE)
• properties.posted_date_idx (BTREE)
• properties.district_city_idx (BTREE)
• customers.assigned_agent_id_idx (BTREE)
• customers.office_id_idx (BTREE)
• transactions.property_id_idx (BTREE)
• transactions.status_idx (BTREE)
• transactions.start_date_idx (BTREE)
• property_images.property_id_idx (BTREE)
• customer_interactions.customer_id_idx (BTREE)
• customer_interactions.agent_id_idx (BTREE)
• transaction_activities.transaction_id_idx (BTREE)
• appointments.transaction_id_idx (BTREE)
• appointments.scheduled_at_idx (BTREE)
• notifications.user_id_idx (BTREE)
• notifications.scheduled_at_idx (BTREE)

COMPOSITE INDEXES:
• properties(office_id, sale_status, posted_date)
• transactions(property_id, status, start_date)
• customer_interactions(customer_id, created_at)
• appointments(agent_id, scheduled_at)
```

### 3.2 PostgreSQL Schema

#### Users & Authentication
```sql
-- Bảng Users
CREATE TABLE users (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    username VARCHAR(50) UNIQUE NOT NULL,
    email VARCHAR(255) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    full_name VARCHAR(255) NOT NULL,
    phone VARCHAR(20),
    role VARCHAR(20) NOT NULL DEFAULT 'agent',
    office_id UUID REFERENCES offices(id),
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Bảng Offices
CREATE TABLE offices (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(255) NOT NULL,
    address TEXT,
    phone VARCHAR(20),
    manager_id UUID REFERENCES users(id),
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Bảng User Sessions
CREATE TABLE user_sessions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID REFERENCES users(id),
    token VARCHAR(500) NOT NULL,
    expires_at TIMESTAMP NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

#### Inventory Management
```sql
-- Bảng Properties
CREATE TABLE properties (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    title VARCHAR(255) NOT NULL,
    description TEXT,
    property_type VARCHAR(50) NOT NULL,
    area DECIMAL(10,2),
    price DECIMAL(15,2),
    currency VARCHAR(3) DEFAULT 'VND',
    address TEXT NOT NULL,
    district VARCHAR(100),
    city VARCHAR(100),
    legal_status VARCHAR(50),
    sale_status VARCHAR(20) DEFAULT 'available',
    posted_by UUID REFERENCES users(id),
    office_id UUID REFERENCES offices(id),
    is_approved BOOLEAN DEFAULT false,
    approved_by UUID REFERENCES users(id),
    approved_at TIMESTAMP,
    posted_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    last_updated TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    expires_at TIMESTAMP,
    view_count INTEGER DEFAULT 0
);

-- Bảng Property Images
CREATE TABLE property_images (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    property_id UUID REFERENCES properties(id) ON DELETE CASCADE,
    image_url VARCHAR(500) NOT NULL,
    image_type VARCHAR(20) DEFAULT 'photo',
    is_primary BOOLEAN DEFAULT false,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Bảng Property Tags
CREATE TABLE property_tags (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    property_id UUID REFERENCES properties(id) ON DELETE CASCADE,
    tag_name VARCHAR(100) NOT NULL,
    tag_type VARCHAR(50),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Bảng Property Views
CREATE TABLE property_views (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    property_id UUID REFERENCES properties(id),
    user_id UUID REFERENCES users(id),
    viewed_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

#### CRM & Customer Management
```sql
-- Bảng Customers
CREATE TABLE customers (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(255) NOT NULL,
    phone VARCHAR(20),
    email VARCHAR(255),
    address TEXT,
    customer_type VARCHAR(20) DEFAULT 'buyer',
    assigned_agent_id UUID REFERENCES users(id),
    office_id UUID REFERENCES offices(id),
    preferences JSONB,
    status VARCHAR(20) DEFAULT 'active',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Bảng Customer Interactions
CREATE TABLE customer_interactions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    customer_id UUID REFERENCES customers(id),
    agent_id UUID REFERENCES users(id),
    interaction_type VARCHAR(50) NOT NULL,
    subject VARCHAR(255),
    notes TEXT,
    scheduled_at TIMESTAMP,
    completed_at TIMESTAMP,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Bảng Customer Preferences
CREATE TABLE customer_preferences (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    customer_id UUID REFERENCES customers(id),
    property_type VARCHAR(50),
    min_price DECIMAL(15,2),
    max_price DECIMAL(15,2),
    preferred_districts TEXT[],
    min_area DECIMAL(10,2),
    max_area DECIMAL(10,2),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

#### Transaction Management
```sql
-- Bảng Transactions
CREATE TABLE transactions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    property_id UUID REFERENCES properties(id),
    buyer_customer_id UUID REFERENCES customers(id),
    seller_agent_id UUID REFERENCES users(id),
    buyer_agent_id UUID REFERENCES users(id),
    transaction_status VARCHAR(50) DEFAULT 'initiated',
    transaction_type VARCHAR(20) DEFAULT 'sale',
    price DECIMAL(15,2),
    commission_rate DECIMAL(5,2),
    commission_amount DECIMAL(15,2),
    start_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    expected_completion_date TIMESTAMP,
    actual_completion_date TIMESTAMP,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Bảng Transaction Activities
CREATE TABLE transaction_activities (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    transaction_id UUID REFERENCES transactions(id),
    activity_type VARCHAR(50) NOT NULL,
    description TEXT,
    performed_by UUID REFERENCES users(id),
    scheduled_at TIMESTAMP,
    completed_at TIMESTAMP,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Bảng Appointments
CREATE TABLE appointments (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    transaction_id UUID REFERENCES transactions(id),
    property_id UUID REFERENCES properties(id),
    customer_id UUID REFERENCES customers(id),
    agent_id UUID REFERENCES users(id),
    appointment_type VARCHAR(50) DEFAULT 'viewing',
    scheduled_at TIMESTAMP NOT NULL,
    duration_minutes INTEGER DEFAULT 60,
    status VARCHAR(20) DEFAULT 'scheduled',
    notes TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

#### Marketing & Notifications
```sql
-- Bảng Marketing Materials
CREATE TABLE marketing_materials (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    property_id UUID REFERENCES properties(id),
    material_type VARCHAR(50) NOT NULL,
    title VARCHAR(255),
    content TEXT,
    file_url VARCHAR(500),
    created_by UUID REFERENCES users(id),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Bảng Notifications
CREATE TABLE notifications (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID REFERENCES users(id),
    notification_type VARCHAR(50) NOT NULL,
    title VARCHAR(255) NOT NULL,
    message TEXT NOT NULL,
    is_read BOOLEAN DEFAULT false,
    scheduled_at TIMESTAMP,
    sent_at TIMESTAMP,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Bảng Notification Templates
CREATE TABLE notification_templates (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    template_name VARCHAR(100) NOT NULL,
    template_type VARCHAR(50) NOT NULL,
    subject VARCHAR(255),
    body TEXT NOT NULL,
    variables JSONB,
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

### 3.2 Elasticsearch Indexes

#### Properties Index
```json
{
  "mappings": {
    "properties": {
      "id": { "type": "keyword" },
      "title": { "type": "text", "analyzer": "standard" },
      "description": { "type": "text", "analyzer": "standard" },
      "property_type": { "type": "keyword" },
      "area": { "type": "float" },
      "price": { "type": "long" },
      "address": { "type": "text", "analyzer": "standard" },
      "district": { "type": "keyword" },
      "city": { "type": "keyword" },
      "legal_status": { "type": "keyword" },
      "sale_status": { "type": "keyword" },
      "tags": { "type": "keyword" },
      "posted_date": { "type": "date" },
      "location": { "type": "geo_point" }
    }
  }
}
```

#### Customers Index
```json
{
  "mappings": {
    "properties": {
      "id": { "type": "keyword" },
      "name": { "type": "text", "analyzer": "standard" },
      "phone": { "type": "keyword" },
      "email": { "type": "keyword" },
      "customer_type": { "type": "keyword" },
      "preferences": { "type": "object" },
      "created_at": { "type": "date" }
    }
  }
}
```

### 3.3 Redis Keys Structure

#### Session Management
```
session:{session_id} -> {user_id, expires_at, permissions}
user:{user_id}:sessions -> [session_ids]
```

#### Cache
```
property:{property_id} -> {property_data}
user:{user_id}:properties -> [property_ids]
search:properties:{query_hash} -> [property_ids]
```

#### Notifications
```
user:{user_id}:notifications -> [notification_ids]
notification:{notification_id} -> {notification_data}
```

## 4. Event-Driven Architecture

### 4.1 Event Types

#### Property Events
```typescript
interface PropertyCreatedEvent {
  eventType: 'PROPERTY_CREATED';
  propertyId: string;
  postedBy: string;
  officeId: string;
  timestamp: Date;
}

interface PropertyUpdatedEvent {
  eventType: 'PROPERTY_UPDATED';
  propertyId: string;
  updatedBy: string;
  changes: object;
  timestamp: Date;
}

interface PropertyExpiredEvent {
  eventType: 'PROPERTY_EXPIRED';
  propertyId: string;
  timestamp: Date;
}
```

#### Transaction Events
```typescript
interface TransactionInitiatedEvent {
  eventType: 'TRANSACTION_INITIATED';
  transactionId: string;
  propertyId: string;
  buyerId: string;
  agentId: string;
  timestamp: Date;
}

interface AppointmentScheduledEvent {
  eventType: 'APPOINTMENT_SCHEDULED';
  appointmentId: string;
  transactionId: string;
  scheduledAt: Date;
  participants: string[];
  timestamp: Date;
}
```

#### Customer Events
```typescript
interface CustomerCreatedEvent {
  eventType: 'CUSTOMER_CREATED';
  customerId: string;
  assignedAgentId: string;
  timestamp: Date;
}

interface InteractionLoggedEvent {
  eventType: 'INTERACTION_LOGGED';
  interactionId: string;
  customerId: string;
  agentId: string;
  interactionType: string;
  timestamp: Date;
}
```

### 4.2 Event Handlers

#### Notification Service Handlers
```typescript
// Property Events
onPropertyCreated(event: PropertyCreatedEvent) {
  // Notify office manager for approval
  // Notify relevant agents about new property
}

onPropertyExpired(event: PropertyExpiredEvent) {
  // Notify agent about expired property
  // Suggest price adjustment or removal
}

// Transaction Events
onAppointmentScheduled(event: AppointmentScheduledEvent) {
  // Send confirmation to all participants
  // Create calendar events
  // Send reminders before appointment
}
```

#### Analytics Service Handlers
```typescript
onPropertyViewed(event: PropertyViewedEvent) {
  // Update view count
  // Track user behavior
  // Update property popularity score
}

onTransactionCompleted(event: TransactionCompletedEvent) {
  // Update sales statistics
  // Calculate agent performance
  // Update market analytics
}
```

## 5. API Design Patterns

### 5.1 RESTful API Standards
```typescript
// Standard Response Format
interface ApiResponse<T> {
  success: boolean;
  data?: T;
  error?: {
    code: string;
    message: string;
    details?: any;
  };
  pagination?: {
    page: number;
    limit: number;
    total: number;
    totalPages: number;
  };
}

// Standard Error Codes
enum ErrorCodes {
  VALIDATION_ERROR = 'VALIDATION_ERROR',
  NOT_FOUND = 'NOT_FOUND',
  UNAUTHORIZED = 'UNAUTHORIZED',
  FORBIDDEN = 'FORBIDDEN',
  INTERNAL_ERROR = 'INTERNAL_ERROR'
}
```

### 5.2 GraphQL Integration
```graphql
type Property {
  id: ID!
  title: String!
  description: String
  propertyType: PropertyType!
  area: Float
  price: Float!
  address: String!
  district: String
  city: String
  legalStatus: String
  saleStatus: SaleStatus!
  images: [PropertyImage!]!
  tags: [PropertyTag!]!
  postedBy: User!
  office: Office!
  postedDate: DateTime!
  lastUpdated: DateTime!
  viewCount: Int!
}

type Query {
  properties(
    filter: PropertyFilter
    sort: PropertySort
    pagination: Pagination
  ): PropertyConnection!
  
  property(id: ID!): Property
  searchProperties(query: String!): [Property!]!
}

type Mutation {
  createProperty(input: CreatePropertyInput!): Property!
  updateProperty(id: ID!, input: UpdatePropertyInput!): Property!
  deleteProperty(id: ID!): Boolean!
}
```

## 6. Security & Performance

### 6.1 Security Measures
- **Authentication**: JWT tokens với refresh mechanism
- **Authorization**: Role-based access control (RBAC)
- **Data Encryption**: AES-256 cho sensitive data
- **API Rate Limiting**: Redis-based rate limiting
- **Input Validation**: Joi schema validation
- **SQL Injection Prevention**: Parameterized queries
- **XSS Protection**: Content Security Policy (CSP)

### 6.2 Performance Optimization
- **Caching Strategy**: Redis cache với TTL
- **Database Indexing**: Composite indexes cho queries phổ biến
- **CDN**: CloudFront cho static assets
- **Load Balancing**: Application Load Balancer
- **Database Connection Pooling**: pgBouncer
- **Image Optimization**: WebP format, lazy loading
- **API Response Compression**: Gzip compression

### 6.3 Monitoring & Logging
```typescript
// Application Metrics
interface Metrics {
  requestCount: number;
  responseTime: number;
  errorRate: number;
  activeUsers: number;
  databaseConnections: number;
}

// Structured Logging
interface LogEntry {
  timestamp: Date;
  level: 'info' | 'warn' | 'error';
  service: string;
  userId?: string;
  action: string;
  details: object;
  traceId: string;
}
```

## 7. Deployment & DevOps

### 7.1 Docker Configuration
```dockerfile
# Multi-stage build for Node.js service
FROM node:18-alpine AS builder
WORKDIR /app
COPY package*.json ./
RUN npm ci --only=production

FROM node:18-alpine AS runtime
WORKDIR /app
COPY --from=builder /app/node_modules ./node_modules
COPY dist ./dist
EXPOSE 3000
CMD ["node", "dist/index.js"]
```

### 7.2 Kubernetes Deployment
```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: inventory-service
spec:
  replicas: 3
  selector:
    matchLabels:
      app: inventory-service
  template:
    metadata:
      labels:
        app: inventory-service
    spec:
      containers:
      - name: inventory-service
        image: agency/inventory-service:latest
        ports:
        - containerPort: 3000
        env:
        - name: DATABASE_URL
          valueFrom:
            secretKeyRef:
              name: db-secret
              key: url
        resources:
          requests:
            memory: "256Mi"
            cpu: "250m"
          limits:
            memory: "512Mi"
            cpu: "500m"
```

### 7.3 CI/CD Pipeline
```yaml
# GitHub Actions workflow
name: Deploy to Production
on:
  push:
    branches: [main]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
    - uses: actions/checkout@v2
    - name: Run tests
      run: npm test
      
  build:
    needs: test
    runs-on: ubuntu-latest
    steps:
    - name: Build Docker image
      run: docker build -t agency/service:${{ github.sha }} .
      
  deploy:
    needs: build
    runs-on: ubuntu-latest
    steps:
    - name: Deploy to Kubernetes
      run: kubectl apply -f k8s/
```

## 8. Scalability & Future Considerations

### 8.1 Horizontal Scaling
- **Database Sharding**: Shard theo office_id
- **Service Replication**: Auto-scaling groups
- **Load Distribution**: Round-robin load balancing
- **Data Partitioning**: Partition tables theo date

### 8.2 Feature Extensions
- **AI/ML Integration**: Recommendation engine
- **Blockchain**: Smart contracts cho giao dịch
- **IoT Integration**: Smart home features
- **VR/AR**: Virtual property tours
- **Mobile Payments**: Integrated payment gateway

### 8.3 Third-party Integrations
- **Google Maps API**: Location services
- **Facebook/Google Ads**: Marketing automation
- **Zalo/SMS Gateway**: Communication
- **Banking APIs**: Payment processing
- **Government APIs**: Legal verification

## 9. Cost Optimization

### 9.1 Infrastructure Costs
- **Reserved Instances**: 1-3 year commitments
- **Spot Instances**: For non-critical workloads
- **Auto Scaling**: Scale down during off-peak hours
- **Data Transfer**: Use CloudFront for content delivery

### 9.2 Development Costs
- **Open Source**: Leverage existing solutions
- **Code Reuse**: Shared libraries and components
- **Automation**: Reduce manual deployment effort
- **Monitoring**: Proactive issue detection

## 10. Risk Mitigation

### 10.1 Technical Risks
- **Data Loss**: Regular backups and disaster recovery
- **Service Outages**: Multi-AZ deployment
- **Security Breaches**: Regular security audits
- **Performance Issues**: Load testing and monitoring

### 10.2 Business Risks
- **Market Changes**: Flexible architecture
- **Competition**: Continuous feature development
- **Regulatory Changes**: Compliance monitoring
- **User Adoption**: User feedback and iteration

---

*Tài liệu này cung cấp framework kỹ thuật toàn diện cho hệ thống Agency Bất động sản, giải quyết các pain points chính của môi giới đầu chủ và đầu khách, đồng thời đảm bảo khả năng mở rộng và bảo trì trong tương lai.*
