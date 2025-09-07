# Kiến trúc Database Tích hợp

## Sơ đồ Tổng quan Hệ thống Database

```
┌────────────────────────────────────────────────────────────────────────────────────────────────────────┐
│                                         HỆ THỐNG CORE                                                  │
├────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│                                                                                                        │
│                             ┌─────────────────┐                                                        │
│                             │    AGENCIES     │                                                        │
│                             │                 │                                                        │
│                             │ id (PK)         │                                                        │
│                             │ name            │                                                        │
│                             │ address         │                                                        │
│                             │ phone           │                                                        │
│                             │ business_domain │                                                        │
│                             │ settings        │                                                        │
│                             │ is_active       │                                                        │
│                             └─────────┬───────┘                                                        │
│                                       │                                                                │
│                                       │ 1:N                                                            │
│                                       │                                                                │
│                             ┌─────────▼───────┐                                                        │
│                             │     USERS       │                                                        │
│                             │                 │                                                        │
│                             │ id (PK)         │                                                        │
│                             │ username        │                                                        │
│                             │ email           │                                                        │
│                             │ password_hash   │                                                        │
│                             │ full_name       │                                                        │
│                             │ phone           │                                                        │
│                             │ role            │                                                        │
│                             │ agency_id (FK)  │                                                        │
│                             │ created_by (FK) │                                                        │
│                             │ is_active       │                                                        │
│                             └─────────┬───────┘                                                        │
│                                       │                                                                │
│                                       │ 1:N                                                            │
│                                       │                                                                │
│             ┌─────────────────────────┼─────────────────────────┐                                      │
│             │                         │                         │                                      │
│             │ 1:N                     │ 1:N                     │ 1:N                                  │
│             │                         │                         │                                      │
│     ┌───────▼──────┐        ┌─────────▼───────┐        ┌───────▼──────┐                                │
│     │  INVENTORY   │        │   CUSTOMERS     │        │ TRANSACTIONS │                                │
│     │              │        │                 │        │              │                                │
│     │ id (PK)      │        │ id (PK)         │        │ id (PK)      │                                │
│     │ agency_id    │        │ agency_id       │        │ agency_id    │                                │
│     │ type         │        │ name            │        │ inventory_id │                                │
│     │ metadata     │        │ contact_info    │        │ customer_id  │                                │
│     │ status       │        │ metadata        │        │ broker_id    │                                │
│     │ posted_by    │        │ assigned_broker │        │ status       │                                │
│     │ domain       │        │ domain          │        │ workflow_id  │                                │
│     │ created_at   │        │ created_at      │        │ metadata     │                                │
│     └───────┬──────┘        └─────────┬───────┘        └───────┬──────┘                                │
│             │                         │                         │                                      │
│             │ 1:N                     │ 1:N                     │ 1:N                                  │
│             │                         │                         │                                      │
│     ┌───────▼──────┐        ┌─────────▼───────┐        ┌───────▼──────┐                                │
│     │  INVENTORY_  │        │ CUSTOMER_       │        │ TRANSACTION_ │                                │
│     │  ATTRIBUTES  │        │ INTERACTIONS    │        │ ACTIVITIES   │                                │
│     │              │        │                 │        │              │                                │
│     │ id (PK)      │        │ id (PK)         │        │ id (PK)      │                                │
│     │ inventory_id │        │ customer_id     │        │ transaction_ │                                │
│     │ key          │        │ broker_id       │        │   id         │                                │
│     │ value        │        │ type            │        │ activity_type│                                │
│     │ type         │        │ metadata        │        │ metadata     │                                │
│     └──────────────┘        └─────────────────┘        └──────────────┘                                │
│                                                                                                        │
└────────────────────────────────────────────────────────────────────────────────────────────────────────┘

┌────────────────────────────────────────────────────────────────────────────────────────────────────────┐
│                                     DỊCH VỤ HỖ TRỢ                                                     │
├────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│                                                                                                        │
│ ┌─────────────────┐        ┌─────────────────┐        ┌─────────────────┐                              │
│ │     CRM         │        │   MARKETING     │        │  NOTIFICATIONS  │                              │
│ │                 │        │                 │        │                 │                              │
│ │ id (PK)         │        │ id (PK)         │        │ id (PK)         │                              │
│ │ agency_id (FK)  │        │ agency_id (FK)  │        │ user_id (FK)    │                              │
│ │ customer_id (FK)│        │ name            │        │ type            │                              │
│ │ lead_status     │        │ type            │        │ title           │                              │
│ │ lead_source     │        │ status          │        │ content         │                              │
│ │ priority        │        │ start_date      │        │ status          │                              │
│ │ notes           │        │ end_date        │        │ created_at      │                              │
│ │ follow_up_date  │        │ budget          │        │ read_at         │                              │
│ └─────────┬───────┘        └─────────┬───────┘        └─────────┬───────┘                              │
│           │                          │                          │                                      │
│           │ 1:N                      │ 1:N                      │ 1:N                                  │
│           │                          │                          │                                      │
│ ┌─────────▼───────┐        ┌─────────▼───────┐        ┌─────────▼───────┐                              │
│ │ CRM_ACTIVITIES  │        │ MARKETING_ITEMS │        │ NOTIFICATION_   │                              │
│ │                 │        │                 │        │ CHANNELS        │                              │
│ │ id (PK)         │        │ id (PK)         │        │                 │                              │
│ │ crm_id (FK)     │        │ campaign_id (FK)│        │ id (PK)         │                              │
│ │ type            │        │ type            │        │ notif_id (FK)   │                              │
│ │ description     │        │ content         │        │ channel         │                              │
│ │ due_date        │        │ status          │        │ status          │                              │
│ │ completed       │        │ metrics         │        │ sent_at         │                              │
│ │ created_at      │        │ created_at      │        │ delivered_at    │                              │
│ └─────────────────┘        └─────────────────┘        └─────────────────┘                              │
│                                                                                                        │
│ ┌─────────────────┐        ┌─────────────────┐        ┌─────────────────┐                              │
│ │   DOCUMENTS     │        │   WORKFLOW      │        │  ANALYTICS      │                              │
│ │                 │        │                 │        │                 │                              │
│ │ id (PK)         │        │ id (PK)         │        │ id (PK)         │                              │
│ │ agency_id (FK)  │        │ agency_id (FK)  │        │ agency_id (FK)  │                              │
│ │ type            │        │ name            │        │ type            │                              │
│ │ title           │        │ description     │        │ metrics         │                              │
│ │ content         │        │ status          │        │ period          │                              │
│ │ file_url        │        │ created_at      │        │ value           │                              │
│ │ version         │        │ updated_at      │        │ created_at      │                              │
│ │ created_at      │        │                 │        │                 │                              │
│ └─────────┬───────┘        └─────────┬───────┘        └─────────────────┘                              │
│           │                          │                                                                 │
│           │ 1:N                      │ 1:N                                                             │
│           │                          │                                                                 │
│ ┌─────────▼───────┐        ┌─────────▼───────┐                                                         │
│ │ DOCUMENT_SIGNS  │        │ WORKFLOW_STAGES │                                                         │
│ │                 │        │                 │                                                         │
│ │ id (PK)         │        │ id (PK)         │                                                         │
│ │ document_id (FK)│        │ workflow_id (FK)│                                                         │
│ │ user_id (FK)    │        │ name            │                                                         │
│ │ status          │        │ order           │                                                         │
│ │ signed_at       │        │ requirements    │                                                         │
│ │ signature_data  │        │ auto_advance    │                                                         │
│ └─────────────────┘        └─────────────────┘                                                         │
│                                                                                                        │
└────────────────────────────────────────────────────────────────────────────────────────────────────────┘

┌────────────────────────────────────────────────────────────────────────────────────────────────────────┐
│                                   LĨNH VỰC BẤT ĐỘNG SẢN                                                │
├────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│                                                                                                        │
│ ┌─────────────────┐        ┌─────────────────┐        ┌─────────────────┐                              │
│ │   PROPERTIES    │        │  PROPERTY_DOCS  │        │ PROPERTY_IMAGES │                              │
│ │                 │        │                 │        │                 │                              │
│ │ id (PK)         │        │ id (PK)         │        │ id (PK)         │                              │
│ │ inventory_id(FK)│───┐    │ property_id(FK) │        │ property_id(FK) │                              │
│ │ address         │   │    │ doc_type        │        │ image_url       │                              │
│ │ location        │   │    │ doc_number      │        │ image_type      │                              │
│ │ area            │   │    │ issue_date      │        │ is_primary      │                              │
│ │ price           │   │    │ expiry_date     │        │ sort_order      │                              │
│ │ bedrooms        │   │    │ issuing_auth    │        │ created_at      │                              │
│ │ bathrooms       │   │    │ status          │        │ metadata        │                              │
│ │ features        │   │    │ file_url        │        │                 │                              │
│ │ legal_status    │   │    │ metadata        │        │                 │                              │
│ └─────────┬───────┘   │    └─────────────────┘        └─────────────────┘                              │
│           │           │                                                                                │
│           │ 1:N       └────────────────────────────────────────────────────────────────────────────┐   │
│           ▼                                                                                        │   │
│ ┌─────────────────┐        ┌─────────────────┐                                                      │   │
│ │  PROPERTY_TRANS │        │  APPOINTMENTS   │                                                      │   │
│ │                 │        │                 │                                                      │   │
│ │ id (PK)         │        │ id (PK)         │                                                      │   │
│ │ transaction_id  │        │ property_id(FK) │                                                      │   │
│ │ property_id(FK) │        │ customer_id(FK) │                                                      │   │
│ │ transaction_type│        │ broker_id(FK)   │                                                      │   │
│ │ deposit_amount  │        │ appointment_time│                                                      │   │
│ │ commission_rate │        │ status          │                                                      │   │
│ │ tax_amount      │        │ notes           │                                                      │   │
│ │ legal_fees      │        │ feedback        │                                                      │   │
│ │ status          │        │ created_at      │                                                      │   │
│ └─────────────────┘        └─────────────────┘                                                      │   │
│                                                                                                    │   │
└────────────────────────────────────────────────────────────────────────────────────────────────────┘   │
                                                                                                         │
┌────────────────────────────────────────────────────────────────────────────────────────────────────────┐
│                                   LĨNH VỰC XUẤT NHẬP KHẨU                                              │
├────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│                                                                                                        │
│ ┌─────────────────┐        ┌─────────────────┐        ┌─────────────────┐                              │
│ │    PRODUCTS     │        │   SUPPLIERS     │        │   SHIPMENTS     │                              │
│ │                 │        │                 │        │                 │                              │
│ │ id (PK)         │        │ id (PK)         │        │ id (PK)         │                              │
│ │ inventory_id(FK)│◄───────┤ name            │        │ product_id(FK)  │                              │
│ │ sku             │        │ contact_person  │        │ supplier_id(FK) │                              │
│ │ origin          │        │ email           │        │ shipment_number │                              │
│ │ specifications  │        │ phone           │        │ origin          │                              │
│ │ unit            │        │ address         │        │ destination     │                              │
│ │ unit_price      │        │ rating          │        │ departure_date  │                              │
│ │ min_order_qty   │        │ category        │        │ arrival_date    │                              │
│ │ lead_time       │        │ payment_terms   │        │ carrier         │                              │
│ │ certifications  │        │ agency_id(FK)   │        │ tracking_number │                              │
│ └────────┬────────┘        └─────────────────┘        └────────┬────────┘                              │
│          │                                                     │                                       │
│          │ 1:N                                                 │ 1:N                                   │
│          ▼                                                     │                                       │
│ ┌─────────────────┐        ┌─────────────────┐        ┌───────▼──────┐                                 │
│ │ PRODUCT_ATTRS   │        │ CUSTOMS_DOCS    │        │   CONTAINERS  │                                │
│ │                 │        │                 │        │               │                                │
│ │ id (PK)         │        │ id (PK)         │        │ id (PK)       │                                │
│ │ product_id(FK)  │        │ shipment_id(FK) │        │ shipment_id(FK)│                               │
│ │ key             │        │ doc_type        │        │ container_number│                              │
│ │ value           │        │ doc_number      │        │ container_type│                                │
│ │ unit            │        │ issue_date      │        │ seal_number   │                                │
│ │ is_searchable   │        │ expiry_date     │        │ gross_weight  │                                │
│ │ is_filterable   │        │ issuing_auth    │        │ net_weight    │                                │
│ │ is_comparable   │        │ status          │        │ volume        │                                │
│ │ sort_order      │        │ file_url        │        │ loading_status│                                │
│ └─────────────────┘        └─────────────────┘        └──────────────┘                                 │
│                                                                                                        │
└────────────────────────────────────────────────────────────────────────────────────────────────────────┘
```

## SQL Server Data Types và Indexing Strategy

### Core Tables Data Types

#### AGENCIES Table
```sql
CREATE TABLE AGENCIES (
    id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    name NVARCHAR(255) NOT NULL,
    address NVARCHAR(500),
    phone NVARCHAR(20),
    business_domain NVARCHAR(100),
    settings NVARCHAR(MAX), -- JSON data
    is_active BIT DEFAULT 1,
    created_at DATETIME2 DEFAULT GETUTCDATE(),
    updated_at DATETIME2 DEFAULT GETUTCDATE()
);

-- Indexes
CREATE INDEX IX_AGENCIES_business_domain ON AGENCIES(business_domain);
CREATE INDEX IX_AGENCIES_is_active ON AGENCIES(is_active);
```

#### USERS Table
```sql
CREATE TABLE USERS (
    id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    username NVARCHAR(50) UNIQUE NOT NULL,
    email NVARCHAR(255) UNIQUE NOT NULL,
    password_hash NVARCHAR(MAX) NOT NULL,
    full_name NVARCHAR(255),
    phone NVARCHAR(20),
    role NVARCHAR(50) NOT NULL,
    agency_id UNIQUEIDENTIFIER NOT NULL,
    created_by UNIQUEIDENTIFIER,
    is_active BIT DEFAULT 1,
    created_at DATETIME2 DEFAULT GETUTCDATE(),
    updated_at DATETIME2 DEFAULT GETUTCDATE(),
    
    CONSTRAINT FK_USERS_agency_id FOREIGN KEY (agency_id) REFERENCES AGENCIES(id),
    CONSTRAINT FK_USERS_created_by FOREIGN KEY (created_by) REFERENCES USERS(id)
);

-- Indexes
CREATE INDEX IX_USERS_agency_id ON USERS(agency_id);
CREATE INDEX IX_USERS_role ON USERS(role);
CREATE INDEX IX_USERS_is_active ON USERS(is_active);
```

#### INVENTORY Table
```sql
CREATE TABLE INVENTORY (
    id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    agency_id UNIQUEIDENTIFIER NOT NULL,
    type NVARCHAR(100) NOT NULL,
    metadata NVARCHAR(MAX), -- JSON data for flexible attributes
    status NVARCHAR(50) DEFAULT 'active',
    posted_by UNIQUEIDENTIFIER NOT NULL,
    domain NVARCHAR(100) NOT NULL, -- 'real_estate', 'import_export', etc.
    created_at DATETIME2 DEFAULT GETUTCDATE(),
    updated_at DATETIME2 DEFAULT GETUTCDATE(),
    
    CONSTRAINT FK_INVENTORY_agency_id FOREIGN KEY (agency_id) REFERENCES AGENCIES(id),
    CONSTRAINT FK_INVENTORY_posted_by FOREIGN KEY (posted_by) REFERENCES USERS(id)
);

-- Indexes
CREATE INDEX IX_INVENTORY_agency_id ON INVENTORY(agency_id);
CREATE INDEX IX_INVENTORY_domain ON INVENTORY(domain);
CREATE INDEX IX_INVENTORY_status ON INVENTORY(status);
CREATE INDEX IX_INVENTORY_posted_by ON INVENTORY(posted_by);
CREATE INDEX IX_INVENTORY_created_at ON INVENTORY(created_at DESC);
```

### Performance Optimization

#### Partitioning Strategy
```sql
-- Partition INVENTORY table by agency_id for better performance
CREATE PARTITION FUNCTION pf_agency_inventory (UNIQUEIDENTIFIER)
AS RANGE RIGHT FOR VALUES (/* agency GUIDs */);

CREATE PARTITION SCHEME ps_agency_inventory
AS PARTITION pf_agency_inventory
ALL TO ([PRIMARY]);
```

#### Full-Text Search
```sql
-- Enable full-text search for metadata JSON fields
CREATE FULLTEXT CATALOG ft_catalog AS DEFAULT;

CREATE FULLTEXT INDEX ON INVENTORY(metadata)
KEY INDEX PK_INVENTORY;
```

## Mô tả Quan hệ Chính

### Hệ thống Core

1. **AGENCIES** - Đơn vị cơ bản của hệ thống, mỗi agency là một văn phòng môi giới độc lập
   - Quan hệ 1:N với USERS (một agency có nhiều người dùng)

2. **USERS** - Người dùng hệ thống (chủ agency, môi giới viên, admin)
   - Quan hệ N:1 với AGENCIES (nhiều người dùng thuộc về một agency)
   - Quan hệ 1:N với INVENTORY, CUSTOMERS, TRANSACTIONS (một người dùng quản lý nhiều tài sản, khách hàng, giao dịch)

3. **INVENTORY** - Kho tài sản/hàng hóa chung cho mọi lĩnh vực
   - Mở rộng thành PROPERTIES trong lĩnh vực bất động sản
   - Mở rộng thành PRODUCTS trong lĩnh vực xuất nhập khẩu

4. **CUSTOMERS** - Khách hàng chung cho mọi lĩnh vực
   - Quan hệ với CRM để quản lý tương tác khách hàng

5. **TRANSACTIONS** - Giao dịch chung cho mọi lĩnh vực
   - Mở rộng thành PROPERTY_TRANS trong lĩnh vực bất động sản
   - Liên kết với WORKFLOW để quản lý quy trình giao dịch

### Dịch vụ Hỗ trợ

1. **CRM** - Quản lý khách hàng và mối quan hệ
   - Liên kết với CUSTOMERS từ hệ thống core
   - Quản lý leads, follow-ups và tương tác

2. **MARKETING** - Quản lý chiến dịch marketing
   - Liên kết với AGENCIES để phân biệt chiến dịch theo agency
   - Quản lý nội dung, kênh và hiệu quả marketing

3. **NOTIFICATIONS** - Hệ thống thông báo đa kênh
   - Liên kết với USERS để gửi thông báo tới người dùng
   - Hỗ trợ nhiều kênh thông báo (email, SMS, in-app)

4. **DOCUMENTS** - Quản lý tài liệu và hợp đồng
   - Liên kết với TRANSACTIONS để quản lý hợp đồng giao dịch
   - Hỗ trợ ký điện tử và quản lý phiên bản

5. **WORKFLOW** - Quản lý quy trình làm việc
   - Liên kết với TRANSACTIONS để định nghĩa và theo dõi quy trình giao dịch
   - Hỗ trợ nhiều giai đoạn và điều kiện chuyển tiếp

### Lĩnh vực Bất động sản

1. **PROPERTIES** - Thông tin chi tiết về bất động sản
   - Mở rộng từ INVENTORY trong hệ thống core
   - Liên kết với PROPERTY_DOCS, PROPERTY_IMAGES để quản lý tài liệu và hình ảnh

2. **PROPERTY_TRANS** - Giao dịch bất động sản
   - Mở rộng từ TRANSACTIONS trong hệ thống core
   - Bổ sung thông tin đặc thù về giao dịch bất động sản

3. **APPOINTMENTS** - Lịch hẹn xem nhà
   - Liên kết với PROPERTIES, CUSTOMERS, USERS (broker) để quản lý lịch hẹn

### Lĩnh vực Xuất nhập khẩu

1. **PRODUCTS** - Thông tin chi tiết về sản phẩm xuất nhập khẩu
   - Mở rộng từ INVENTORY trong hệ thống core
   - Liên kết với PRODUCT_ATTRS để lưu thuộc tính sản phẩm

2. **SUPPLIERS** - Thông tin về nhà cung cấp
   - Liên kết với AGENCIES để phân biệt nhà cung cấp theo agency

3. **SHIPMENTS** - Thông tin về lô hàng
   - Liên kết với PRODUCTS, SUPPLIERS để quản lý vận chuyển
   - Liên kết với CUSTOMS_DOCS, CONTAINERS để quản lý chứng từ và container

## Chiến lược Mở rộng

Kiến trúc database này được thiết kế để dễ dàng mở rộng:

1. **Thêm lĩnh vực mới**: Tạo schema mới cho lĩnh vực, mở rộng từ các bảng core
2. **Thêm tính năng mới**: Bổ sung bảng vào nhóm dịch vụ hỗ trợ tương ứng
3. **Tùy biến theo agency**: Sử dụng trường metadata và các bảng attributes để lưu thông tin tùy biến

## Chiến lược Sharding

Database có thể được sharding theo agency_id để tối ưu hiệu năng khi số lượng agency tăng lên, đồng thời vẫn đảm bảo tính cô lập dữ liệu giữa các agency.
