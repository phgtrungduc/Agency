# Giải pháp Kỹ thuật Hệ thống Agency Đa Nghiệp Vụ

## Tổng quan

Dựa trên phân tích yêu cầu từ `Agency_Overview.txt` và các vấn đề của môi giới đầu chủ (`Van_de_dau_chu.txt`) và môi giới đầu khách (`Van_de_dau_khach.txt`), hệ thống được thiết kế theo kiến trúc **Microservices** và **Event-Driven Architecture** để giải quyết các pain points chính và tối ưu hóa quy trình làm việc. Hệ thống được thiết kế để hỗ trợ mở rộng sang các nghiệp vụ khác ngoài bất động sản như xuất nhập khẩu trong tương lai.

## 1. Kiến trúc Tổng thể

### 1.1 Sơ đồ Kiến trúc Tổng quan

#### 1.1.1 Kiến trúc Đa Nghiệp Vụ
```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                                PRESENTATION LAYER                               │
└─────────────────────────────────────────────────────────────────────────────────┘
                                        │
┌─────────────────────────────────────────────────────────────────────────────────┐
│                                  API GATEWAY                                    │
└─────────────────────────────────────────────────────────────────────────────────┘
                                        │
┌─────────────────────────────────────────────────────────────────────────────────┐
│                              BUSINESS DOMAIN LAYER                              │
├─────────────────┬─────────────────┬─────────────────┬─────────────────────────┤
│  REAL ESTATE    │  IMPORT/EXPORT  │  FUTURE DOMAIN  │  FUTURE DOMAIN          │
│  DOMAIN         │  DOMAIN         │                 │                         │
└─────────┬───────┴─────────┬───────┴─────────┬───────┴─────────────────────────┘
          │                 │                 │
┌─────────▼─────────────────▼─────────────────▼─────────────────────────────────┐
│                              CORE SERVICES LAYER                              │
├─────────────────┬─────────────────┬─────────────────┬─────────────────────────┤
│   User Service  │  Agency Service │ Generic Inventory│  Transaction Service    │
│                 │                 │    Service       │                         │
└─────────┬───────┴─────────┬───────┴─────────┬───────┴─────────────────────────┘
          │                 │                 │
┌─────────▼───────┬─────────▼───────┬─────────▼───────┬─────────────────────────┐
│   CRM Service   │ Marketing Service│ Notification Svc│  Document Service      │
└─────────┬───────┴─────────┬───────┴─────────┬───────┴─────────────────────────┘
          │                 │                 │
┌─────────▼─────────────────▼─────────────────▼─────────────────────────────────┐
│                         SHARED INFRASTRUCTURE LAYER                           │
├─────────────────┬─────────────────┬─────────────────┬─────────────────────────┤
│ Service Registry│ Config Server   │ API Management  │ Identity Management     │
└─────────────────┴─────────────────┴─────────────────┴─────────────────────────┘
```

#### 1.1.2 Kiến trúc Data Layer
```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                                    DATA LAYER                                   │
├─────────────────┬─────────────────┬─────────────────┬─────────────────────────┤
│   PostgreSQL    │   Elasticsearch │     Redis       │      AWS S3             │
│  • Core Data    │  • Search       │  • Session Mgmt │  • Files & Media        │
│  • Domain Data  │    Engine       │  • Cache        │  • Documents            │
│  • Transactions │  • Analytics    │  • Rate Limiting│  • Marketing Materials  │
│  • Audit Logs   │    Engine       │  • Notifications│                         │
└─────────┬───────┴─────────┬───────┴─────────┬───────┴─────────────────────────┘
          │                 │                 │
┌─────────▼─────────────────▼─────────────────▼─────────────────────────────────┐
│                              MESSAGE QUEUE LAYER                              │
├─────────────────────────────────────────────────────────────────────────────────┤
│  Azure Service Bus / RabbitMQ                                                  │
│  • Event Streaming với MediatR                                                │
│  • Service Communication qua gRPC/HTTP                                        │
│  • Data Pipeline với Azure Functions                                          │
│  • Event Sourcing với SQL Server Event Store                                  │
│  • SignalR cho Real-time Communication                                        │
└─────────────────────────────────────────────────────────────────────────────────┘
```

#### 1.1.3 Kiến trúc Plugin và Extension
```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                              PLUGIN ARCHITECTURE                                │
├─────────────────┬─────────────────┬─────────────────┬─────────────────────────┤
│ Core System     │ Domain-Specific │ Custom Workflow │ Custom Data Models      │
│ Interfaces      │ Extensions      │ Extensions      │                         │
└─────────────────┴─────────────────┴─────────────────┴─────────────────────────┘
```

### 1.2 Công nghệ Stack

#### Frontend
- **Web App**: React.js + TypeScript + Ant Design
- **Mobile App**: React Native + TypeScript
- **Admin Panel**: React.js + Material-UI

#### Backend
- **API Gateway**: Ocelot hoặc YARP (Yet Another Reverse Proxy)
- **Microservices**: .NET 8 + ASP.NET Core Web API + C#
- **Message Queue**: Azure Service Bus hoặc RabbitMQ
- **Event Store**: SQL Server Event Store hoặc EventStoreDB
- **Authentication**: ASP.NET Core Identity + JWT
- **ORM**: Entity Framework Core
- **Patterns**: MediatR (CQRS), AutoMapper, FluentValidation

#### Database
- **Primary DB**: SQL Server 2022 (cho dữ liệu có cấu trúc)
- **Search Engine**: Elasticsearch (cho tìm kiếm)
- **Cache**: Redis (cho session và cache)
- **File Storage**: Azure Blob Storage hoặc AWS S3 (cho hình ảnh, video)

#### Infrastructure
- **Containerization**: Docker + Kubernetes
- **Cloud**: Microsoft Azure (khuyến nghị) hoặc AWS
- **Monitoring**: Application Insights + Prometheus + Grafana
- **Logging**: Serilog + Azure Log Analytics hoặc ELK Stack

## 2. Thiết kế Microservices Đa Nghiệp Vụ

### 2.1 Core Services

#### User Service
**Mục đích**: Quản lý người dùng, xác thực, phân quyền trong toàn bộ hệ thống

**Nghiệp vụ chi tiết**:
- **Quản lý người dùng**: Đăng ký cho chủ agency, chủ agency tạo và quản lý tài khoản môi giới viên
- **Xác thực**: Đăng nhập, đăng xuất, quên mật khẩu, xác thực 2 yếu tố
- **Phân quyền**: Quản lý vai trò (agency owner, broker, admin), quyền hạn theo domain nghiệp vụ
- **Quản lý session**: Tạo, xác thực, hủy token, quản lý thời gian sống của session
- **Tích hợp OAuth**: Đăng nhập qua Google, Facebook, Zalo
- **Quản lý thông tin cá nhân**: Cập nhật thông tin profile, avatar, thông tin liên hệ
- **Audit logging**: Ghi lại lịch sử đăng nhập, thay đổi thông tin quan trọng

**Tương tác với các service khác**:
- Gửi thông báo qua Notification Service khi có thay đổi quan trọng
- Cung cấp thông tin người dùng cho tất cả các service khác thông qua gRPC hoặc HTTP API
- Xác thực và phân quyền cho mọi request thông qua API Gateway sử dụng JWT tokens
- Sử dụng ASP.NET Core Identity cho quản lý user và role-based authorization

#### Agency Service
**Mục đích**: Quản lý agency (văn phòng môi giới), cơ cấu tổ chức và quy trình xét duyệt

**Nghiệp vụ chi tiết**:
- **Quản lý agency**: Tạo, cập nhật thông tin agency, chi nhánh
- **Quản lý nhân sự**: Phân công môi giới viên vào agency, quản lý cấu trúc tổ chức
- **Báo cáo hiệu suất**: Thống kê hiệu suất của agency, môi giới viên
- **Quản lý KPI**: Thiết lập và theo dõi KPI cho nhân viên, agency
- **Phân quyền nội bộ**: Phân quyền chi tiết trong phạm vi agency

**Tương tác với các service khác**:
- Lấy thông tin người dùng từ User Service thông qua gRPC calls
- Cung cấp thông tin agency cho các service khác qua RESTful API
- Gửi events qua Azure Service Bus để trigger notifications
- Cung cấp dữ liệu cho Analytics Service thông qua Entity Framework Core projections

#### Generic Inventory Service
**Mục đích**: Quản lý kho hàng, tài sản với khả năng mở rộng cho nhiều loại nghiệp vụ

**Nghiệp vụ chi tiết**:
- **Quản lý tài sản chung**: Tạo, cập nhật, xóa các loại tài sản/hàng hóa
- **Metadata linh hoạt**: Hỗ trợ các thuộc tính động theo từng loại tài sản
- **Phân loại tự động**: Sử dụng AI/ML để phân loại tài sản dựa trên mô tả
- **Quản lý hình ảnh/video**: Lưu trữ và quản lý media cho tài sản
- **Tìm kiếm nâng cao**: Full-text search, lọc theo nhiều tiêu chí
- **Cảnh báo hàng tồn**: Theo dõi thời gian tồn kho, gửi cảnh báo
- **Quản lý trạng thái**: Theo dõi vòng đời của tài sản (mới, đang bán, đã bán...)
- **Gắn nhãn và phân loại**: Hỗ trợ gắn tag và phân loại linh hoạt

**Domain-specific Extensions**:
- **Real Estate Extension**:
  - Quản lý thông tin BĐS: Vị trí, diện tích, pháp lý
  - Quản lý giấy tờ pháp lý: Sổ đỏ, sổ hồng, GPXD
  - Định giá BĐS: Công cụ định giá tự động dựa trên dữ liệu thị trường
  - Phân tích khu vực: Thông tin về tiện ích, hạ tầng xung quanh

- **Import/Export Extension** (tương lai):
  - Quản lý sản phẩm: Mã SKU, xuất xứ, thông số kỹ thuật
  - Quản lý kho: Số lượng, vị trí kho, đơn vị tính
  - Quản lý giấy tờ hải quan: CO/CQ, C/O, packing list
  - Theo dõi lô hàng: Mã lô, ngày sản xuất, hạn sử dụng

**Tương tác với các service khác**:
- Lấy thông tin người dùng từ User Service thông qua HTTP clients với Polly retry policies
- Lấy thông tin agency từ Agency Service sử dụng dependency injection
- Cung cấp dữ liệu cho Transaction Service qua Entity Framework Core navigation properties
- Publish events qua MediatR notifications và Azure Service Bus
- Cung cấp dữ liệu cho Marketing Service thông qua AutoMapper projections

#### Transaction Service
**Mục đích**: Quản lý giao dịch và quy trình làm việc có thể tùy chỉnh theo nghiệp vụ

**Nghiệp vụ chi tiết**:
- **Quản lý giao dịch**: Tạo, cập nhật, theo dõi giao dịch
- **Workflow động**: Thiết lập quy trình làm việc tùy chỉnh theo loại giao dịch sử dụng Workflow Foundation hoặc custom state machine 
- **Theo dõi tiến độ**: Giám sát các bước trong quy trình giao dịch
- **Quản lý hợp đồng**: Tạo hợp đồng, theo dõi trạng thái ký kết
- **Quản lý thanh toán**: Theo dõi lịch thanh toán, xác nhận thanh toán
- **Quản lý hoa hồng**: Tính toán, phân chia hoa hồng giữa các bên

**Domain-specific Extensions**:
- **Real Estate Transaction Extension**:
  - Quy trình môi giới BĐS: Xem nhà, đặt cọc, ký hợp đồng, công chứng
  - Quản lý thủ tục pháp lý: Công chứng, sang tên, nộp thuế
  - Tính toán thuế, phí: Thuế TNCN, phí công chứng, phí sang tên

- **Import/Export Transaction Extension** (tương lai):
  - Quy trình xuất nhập khẩu: Đặt hàng, vận chuyển, thông quan, giao hàng
  - Quản lý vận đơn: B/L, AWB, tracking
  - Quản lý thuế xuất nhập khẩu: Thuế VAT, thuế nhập khẩu

**Tương tác với các service khác**:
- Lấy thông tin người dùng từ User Service sử dụng HttpClientFactory với circuit breaker pattern
- Lấy thông tin tài sản từ Inventory Service thông qua Entity Framework Core Include() statements
- Lấy thông tin khách hàng từ CRM Service qua gRPC với streaming support
- Tạo và quản lý tài liệu qua Document Service sử dụng Azure Blob Storage integration
- Gửi real-time notifications qua SignalR hubs và Azure Service Bus messages

### 2.2 Business Domain Services

#### CRM Service
**Mục đích**: Quản lý khách hàng và mối quan hệ trong mọi nghiệp vụ

**Nghiệp vụ chi tiết**:
- **Quản lý khách hàng**: Tạo, cập nhật thông tin khách hàng
- **Phân loại khách hàng**: Phân loại theo tiềm năng, nhu cầu
- **Quản lý tương tác**: Ghi lại lịch sử tương tác với khách hàng

**Domain-specific Extensions**:
- **Real Estate CRM Extension**:
  - Quản lý khách mua/bán BĐS: Nhu cầu về vị trí, giá, diện tích
  - Matching nhu cầu: Ghép khách mua với BĐS phù hợp
  - Theo dõi lịch sử giao dịch BĐS của khách hàng

- **Import/Export CRM Extension** (tương lai):
  - Quản lý nhà cung cấp/đối tác: Thông tin, đánh giá, xếp hạng
  - Quản lý khách hàng doanh nghiệp: Thông tin công ty, người liên hệ
  - Theo dõi lịch sử đặt hàng, thanh toán

**Tương tác với các service khác**:
- Lấy thông tin người dùng từ User Service
- Cung cấp thông tin khách hàng cho Transaction Service
- Gửi thông báo qua Notification Service
- Cung cấp dữ liệu cho Marketing Service

#### Marketing Service
**Mục đích**: Hỗ trợ các hoạt động marketing và quảng bá

**Nghiệp vụ chi tiết**:
- **Tạo tài liệu marketing**: Brochure, flyer, bài đăng
- **Đăng bài đa nền tảng**: Đăng tin lên nhiều kênh (website, mạng xã hội) sử dụng ML.NET cho content optimization
- **Social media integration**: Tích hợp với các nền tảng mạng xã hội sử dụng Azure Cognitive Services 

**Domain-specific Extensions**:
- **Real Estate Marketing Extension**:
  - Tạo listing BĐS tự động: Sinh mô tả, tiêu đề hấp dẫn
  - Quảng cáo BĐS: Tạo quảng cáo trên các nền tảng BĐS
  - Virtual tour: Tạo tour 3D, hình ảnh 360 độ

- **Import/Export Marketing Extension** (tương lai):
  - Catalog sản phẩm: Tạo catalog điện tử
  - Trade show management: Quản lý tham gia hội chợ triển lãm
  - B2B marketing: Chiến dịch marketing B2B

**Tương tác với các service khác**:
- Lấy thông tin tài sản từ Inventory Service
- Lấy thông tin khách hàng từ CRM Service
- Gửi thông báo qua Notification Service
- Lưu trữ tài liệu qua Document Service

#### Notification Service
**Mục đích**: Quản lý và gửi thông báo đa kênh trong toàn hệ thống

**Nghiệp vụ chi tiết**:
- **Quản lý thông báo**: Tạo, lên lịch, gửi thông báo
- **Đa kênh thông báo**: Email, SMS, push notification, in-app

**Domain-specific Extensions**:
- **Real Estate Notification Extension**:
  - Thông báo BĐS mới: Gửi thông báo khi có BĐS mới phù hợp
  - Nhắc nhở lịch xem nhà: Gửi nhắc nhở trước lịch hẹn
  - Thông báo thay đổi giá: Thông báo khi BĐS thay đổi giá

- **Import/Export Notification Extension** (tương lai):
  - Thông báo trạng thái lô hàng: Cập nhật khi lô hàng di chuyển
  - Thông báo thông quan: Thông báo khi hàng đã thông quan
  - Cảnh báo hết hàng: Thông báo khi sắp hết hàng

**Tương tác với các service khác**:
- Lấy thông tin người dùng từ User Service
- Nhận yêu cầu gửi thông báo từ tất cả các service khác
- Cung cấp trạng thái gửi thông báo cho các service

#### Document Service
**Mục đích**: Quản lý tài liệu, hợp đồng và quy trình pháp lý

**Nghiệp vụ chi tiết**:
- **Quản lý tài liệu**: Tạo, lưu trữ, phân loại tài liệu
- **Tạo hợp đồng tự động**: Sinh hợp đồng từ template với dữ liệu động
- **Quản lý phiên bản**: Theo dõi các phiên bản của tài liệu

**Domain-specific Extensions**:
- **Real Estate Document Extension**:
  - Hợp đồng BĐS: Hợp đồng đặt cọc, mua bán, cho thuê
  - Hồ sơ pháp lý: Quản lý giấy tờ sổ đỏ, sổ hồng, GPXD
  - Quy trình công chứng: Hỗ trợ quy trình công chứng BĐS

- **Import/Export Document Extension** (tương lai):
  - Chứng từ xuất nhập khẩu: Invoice, packing list, C/O
  - Hợp đồng thương mại: Hợp đồng mua bán quốc tế
  - Tờ khai hải quan: Quản lý tờ khai xuất nhập khẩu

**Tương tác với các service khác**:
- Lấy thông tin người dùng từ User Service
- Lấy thông tin giao dịch từ Transaction Service
- Lấy thông tin tài sản từ Inventory Service
- Gửi thông báo qua Notification Service

### 2.3 Domain-specific Services

#### Real Estate Domain
**Mục đích**: Cung cấp các dịch vụ và nghiệp vụ đặc thù cho lĩnh vực bất động sản

**Nghiệp vụ chi tiết**:
- **Property Management**:
  - Quản lý thông tin BĐS chi tiết
  - Quản lý giấy tờ pháp lý BĐS
  - Quản lý hình ảnh, video, virtual tour
  - Phân tích giá và xu hướng thị trường

- **Agent Workflow**:
  - Quy trình làm việc của môi giới đầu chủ
  - Quy trình làm việc của môi giới đầu khách
  - Quản lý nguồn hàng độc quyền
  - Quản lý hiệu suất môi giới

- **Real Estate Transactions**:
  - Quy trình giao dịch BĐS đầy đủ
  - Quản lý đặt cọc, hợp đồng
  - Quản lý công chứng, sang tên
  - Tính toán thuế, phí, hoa hồng

**Tương tác với Core Services**:
- Mở rộng Generic Inventory Service với thuộc tính BĐS
- Mở rộng Transaction Service với quy trình giao dịch BĐS
- Mở rộng CRM Service với thông tin khách hàng BĐS
- Mở rộng Document Service với mẫu hợp đồng BĐS

#### Import/Export Domain (Tương lai)
**Mục đích**: Cung cấp các dịch vụ và nghiệp vụ đặc thù cho lĩnh vực xuất nhập khẩu

**Nghiệp vụ chi tiết**:
- **Product Catalog**:
  - Quản lý danh mục sản phẩm
  - Quản lý thông số kỹ thuật
  - Quản lý giá và chiết khấu
  - Quản lý xuất xứ, nhà sản xuất

- **Supplier Management**:
  - Quản lý nhà cung cấp
  - Đánh giá, xếp hạng nhà cung cấp
  - Quản lý hợp đồng cung cấp
  - Quản lý đơn đặt hàng

- **Shipping & Logistics**:
  - Quản lý vận đơn
  - Theo dõi lộ trình vận chuyển
  - Quản lý container, lô hàng
  - Tính toán chi phí vận chuyển

- **Customs Processing**:
  - Quản lý tờ khai hải quan
  - Quản lý giấy phép xuất nhập khẩu
  - Tính toán thuế xuất nhập khẩu
  - Quản lý C/O, CQ và chứng từ khác

**Tương tác với Core Services**:
- Mở rộng Generic Inventory Service với thuộc tính sản phẩm XNK
- Mở rộng Transaction Service với quy trình giao dịch XNK
- Mở rộng CRM Service với thông tin đối tác XNK
- Mở rộng Document Service với mẫu chứng từ XNK

## 3. Thiết kế Database

### 3.1 Kiến trúc Database Tích hợp

Để có cái nhìn tổng quan về cấu trúc database của hệ thống, vui lòng tham khảo file [db_integrated_schema.md](db_integrated_schema.md) với sơ đồ tích hợp đầy đủ.

Kiến trúc database được tổ chức thành 3 phần chính:

1. **Hệ thống Core**:
   - AGENCIES: Quản lý thông tin về các agency (văn phòng môi giới)
   - USERS: Quản lý người dùng (chủ agency, môi giới viên)
   - INVENTORY: Quản lý kho tài sản/hàng hóa
   - CUSTOMERS: Quản lý thông tin khách hàng
   - TRANSACTIONS: Quản lý giao dịch

2. **Dịch vụ Hỗ trợ**:
   - CRM: Quản lý quan hệ khách hàng
   - MARKETING: Quản lý chiến dịch marketing
   - NOTIFICATIONS: Hệ thống thông báo
   - DOCUMENTS: Quản lý tài liệu và hợp đồng
   - WORKFLOW: Quản lý quy trình làm việc
   - ANALYTICS: Phân tích dữ liệu

3. **Lĩnh vực Nghiệp vụ**:
   - Bất động sản: PROPERTIES, PROPERTY_DOCS, PROPERTY_IMAGES, APPOINTMENTS
   - Xuất nhập khẩu: PRODUCTS, SUPPLIERS, SHIPMENTS, CUSTOMS_DOCS, CONTAINERS

### 3.2 Core Entity Relationship Diagram
```
                                    ┌─────────────────┐
                                    │    AGENCIES     │
                                    │                 │
                                    │ id (PK)         │
                                    │ name            │
                                    │ address         │
                                    │ phone           │
                                    │ business_domain │
                                    │ settings        │
                                    │ is_active       │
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
                                    │ agency_id (FK)  │
                                    │ created_by (FK) │
                                    │ is_active       │
                                    └─────────┬───────┘
                                              │
                                              │ 1:N
                                              │
                    ┌─────────────────────────┼─────────────────────────┐
                    │                         │                         │
                    │ 1:N                     │ 1:N                     │ 1:N
                    │                         │                         │
            ┌───────▼──────┐        ┌─────────▼───────┐        ┌───────▼──────┐
            │  INVENTORY   │        │   CUSTOMERS     │        │ TRANSACTIONS │
            │              │        │                 │        │              │
            │ id (PK)      │        │ id (PK)         │        │ id (PK)      │
            │ agency_id    │        │ agency_id       │        │ agency_id    │
            │ type         │        │ name            │        │ inventory_id │
            │ metadata     │        │ contact_info    │        │ customer_id  │
            │ status       │        │ metadata        │        │ broker_id    │
            │ posted_by    │        │ assigned_broker │        │ status       │
            │ domain       │        │ domain          │        │ workflow_id  │
            │ created_at   │        │ created_at      │        │ metadata     │
            └───────┬──────┘        └─────────┬───────┘        └───────┬──────┘
                    │                         │                         │
                    │ 1:N                     │ 1:N                     │ 1:N
                    │                         │                         │
            ┌───────▼──────┐        ┌─────────▼───────┐        ┌───────▼──────┐
            │  INVENTORY_  │        │ CUSTOMER_       │        │ TRANSACTION_ │
            │  ATTRIBUTES  │        │ INTERACTIONS    │        │ ACTIVITIES   │
            │              │        │                 │        │              │
            │ id (PK)      │        │ id (PK)         │        │ id (PK)      │
            │ inventory_id │        │ customer_id     │        │ transaction_ │
            │ key          │        │ broker_id       │        │   id         │
            │ value        │        │ type            │        │ activity_type│
            │ type         │        │ metadata        │        │ metadata     │
            └──────────────┘        └─────────────────┘        └──────────────┘
```

### 3.3 CRM & Marketing Database Schema
```
┌─────────────────┐        ┌─────────────────┐        ┌─────────────────┐
│     CRM         │        │   MARKETING     │        │  NOTIFICATIONS  │
│                 │        │                 │        │                 │
│ customer_lists  │        │ campaigns       │        │ notification    │
│ leads           │◄───────┤ email_templates │◄───────┤ templates       │
│ follow_ups      │        │ content         │        │ channels        │
│ interactions    │        │ analytics       │        │ preferences     │
│ preferences     │        │ social_media    │        │ deliveries      │
└────────┬────────┘        └────────┬────────┘        └────────┬────────┘
         │                          │                          │
         │                          │                          │
         ▼                          ▼                          ▼
┌─────────────────┐        ┌─────────────────┐        ┌─────────────────┐
│   DOCUMENTS     │        │   WORKFLOW      │        │  ANALYTICS      │
│                 │        │                 │        │                 │
│ templates       │        │ workflow_defs   │        │ reports         │
│ contracts       │        │ stages          │        │ dashboards      │
│ versions        │        │ transitions     │        │ metrics         │
│ signatures      │        │ conditions      │        │ kpis            │
│ ocr_data        │        │ actions         │        │ forecasts       │
└─────────────────┘        └─────────────────┘        └─────────────────┘
```

### 3.4 Domain-specific Data Models

#### Real Estate Schema
```
┌─────────────────┐        ┌─────────────────┐        ┌─────────────────┐
│   PROPERTIES    │        │  PROPERTY_DOCS  │        │ PROPERTY_IMAGES │
│                 │        │                 │        │                 │
│ id (PK)         │        │ id (PK)         │        │ id (PK)         │
│ inventory_id(FK)│        │ property_id(FK) │        │ property_id(FK) │
│ address         │        │ doc_type        │        │ image_url       │
│ location        │        │ doc_number      │        │ image_type      │
│ area            │        │ issue_date      │        │ is_primary      │
│ price           │        │ expiry_date     │        │ sort_order      │
│ bedrooms        │        │ issuing_auth    │        │ created_at      │
│ bathrooms       │        │ status          │        │ metadata        │
│ features        │        │ file_url        │        │                 │
│ legal_status    │        │ metadata        │        │                 │
└────────┬────────┘        └─────────────────┘        └─────────────────┘
         │
         │ 1:N
         ▼
┌─────────────────┐        ┌─────────────────┐        ┌─────────────────┐
│  PROPERTY_TRANS │        │  VALUATIONS     │        │  APPOINTMENTS   │
│                 │        │                 │        │                 │
│ id (PK)         │        │ id (PK)         │        │ id (PK)         │
│ transaction_id  │        │ property_id(FK) │        │ property_id(FK) │
│ property_id(FK) │        │ valuation_date  │        │ customer_id(FK) │
│ transaction_type│        │ market_value    │        │ broker_id(FK)   │
│ deposit_amount  │        │ valuation_method│        │ appointment_time│
│ commission_rate │        │ appraiser       │        │ status          │
│ tax_amount      │        │ factors         │        │ notes           │
│ legal_fees      │        │ comparable_props│        │ feedback        │
│ status          │        │ confidence_score│        │ created_at      │
└─────────────────┘        └─────────────────┘        └─────────────────┘
```

#### Import/Export Schema (Future)
```
┌─────────────────┐        ┌─────────────────┐        ┌─────────────────┐
│    PRODUCTS     │        │   SUPPLIERS     │        │   SHIPMENTS     │
│                 │        │                 │        │                 │
│ id (PK)         │        │ id (PK)         │        │ id (PK)         │
│ inventory_id(FK)│        │ name            │        │ product_id(FK)  │
│ sku             │        │ contact_person  │        │ supplier_id(FK) │
│ origin          │        │ email           │        │ shipment_number │
│ specifications  │        │ phone           │        │ origin          │
│ unit            │        │ address         │        │ destination     │
│ unit_price      │        │ rating          │        │ departure_date  │
│ min_order_qty   │        │ category        │        │ arrival_date    │
│ lead_time       │        │ payment_terms   │        │ carrier         │
│ certifications  │        │ office_id(FK)   │        │ tracking_number │
└────────┬────────┘        └─────────────────┘        └────────┬────────┘
         │                                                     │
         │ 1:N                                                 │ 1:N
         ▼                                                     ▼
┌─────────────────┐        ┌─────────────────┐        ┌─────────────────┐
│ PRODUCT_ATTRS   │        │ CUSTOMS_DOCS    │        │   CONTAINERS    │
│                 │        │                 │        │                 │
│ id (PK)         │        │ id (PK)         │        │ id (PK)         │
│ product_id(FK)  │        │ shipment_id(FK) │        │ shipment_id(FK) │
│ key             │        │ doc_type        │        │ container_number│
│ value           │        │ doc_number      │        │ container_type  │
│ unit            │        │ issue_date      │        │ seal_number     │
│ is_searchable   │        │ expiry_date     │        │ gross_weight    │
│ is_filterable   │        │ issuing_auth    │        │ net_weight      │
│ is_comparable   │        │ status          │        │ volume          │
│ sort_order      │        │ file_url        │        │ loading_status  │
└─────────────────┘        └─────────────────┘        └─────────────────┘
```

## 4. Event-Driven Architecture

### 4.1 Core Event Types
```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                              CORE EVENT TYPES                                   │
├─────────────────┬─────────────────┬─────────────────┬─────────────────────────┤
│ User Events     │ Inventory Events│ Transaction     │ Customer Events         │
│ • OwnerCreated  │ • ItemCreated   │  Events         │ • CustomerCreated       │
│ • BrokerCreated │ • ItemUpdated   │ • TxInitiated   │ • CustomerUpdated       │
│ • UserUpdated   │ • ItemExpired   │ • TxProgressed  │ • InteractionLogged     │
│ • UserActivated │ • ItemApproved  │ • TxCompleted   │ • PreferenceUpdated     │
│ • UserDeactivated│                │                 │                         │
└─────────────────┴─────────────────┴─────────────────┴─────────────────────────┘
```

### 4.2 Domain-specific Events
```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                         REAL ESTATE DOMAIN EVENTS                               │
├─────────────────────────────────────────────────────────────────────────────────┤
│ • PropertyListed                                                                │
│ • PropertyPriceChanged                                                          │
│ • PropertyViewed                                                                │
│ • AppointmentScheduled                                                          │
└─────────────────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────────────────┐
│                         IMPORT/EXPORT DOMAIN EVENTS                             │
├─────────────────────────────────────────────────────────────────────────────────┤
│ • ProductImported                                                               │
│ • ShipmentCreated                                                               │
│ • CustomsClearanceCompleted                                                     │
│ • DeliveryScheduled                                                             │
└─────────────────────────────────────────────────────────────────────────────────┘
```

## 5. Mô hình Domain-Driven Design

### 5.1 Bounded Contexts
```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                              BOUNDED CONTEXTS                                   │
├─────────────────────────┬─────────────────────────┬─────────────────────────────┤
│   Real Estate Context   │   Import/Export Context │   Future Domain Context     │
├─────────────────────────┼─────────────────────────┼─────────────────────────────┤
│ • Property Aggregate    │ • Product Aggregate     │ • [Domain-specific          │
│ • Transaction Aggregate │ • Shipment Aggregate    │    Aggregates]              │
│ • Agency Aggregate      │ • Supplier Aggregate    │                             │
│ • Broker Aggregate      │                         │                             │
└─────────────────────────┴─────────────────────────┴─────────────────────────────┘
```

### 5.2 Context Maps
```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                              CONTEXT MAPPING                                    │
└─────────────────────────────────────────────────────────────────────────────────┘

┌─────────────┐                    ┌─────────────┐                 ┌─────────────┐
│ User        │◄── Shared Kernel ──┤ Identity    │◄── Partnership ─┤ Permission  │
│ Context     │                    │ Context     │                 │ Context     │
└─────────────┘                    └─────────────┘                 └─────────────┘
      │                                  │                               │
      │                                  │                               │
      │                                  │                               │
      ▼                                  ▼                               ▼
┌─────────────┐                    ┌─────────────┐                 ┌─────────────┐
│ Real Estate │◄── Customer/       │ Transaction │◄── Customer/    │ Import/     │
│ Context     │    Supplier        │ Context     │    Supplier     │ Export      │
└─────────────┘                    └─────────────┘                 │ Context     │
                                                                   └─────────────┘
```

## 6. Security & Performance

### 6.1 Security
- **Agency Isolation**: Separate data access per agency
- **Role-based Access Control**: Chủ agency quản lý quyền truy cập của môi giới viên
- **Data Encryption**: Per-agency encryption keys
- **Audit Logging**: Comprehensive activity tracking của cả chủ agency và môi giới viên
- **Domain-based Permissions**: Quyền hạn theo lĩnh vực kinh doanh (bất động sản, xuất nhập khẩu)

### 6.2 Performance Considerations
- **Query Optimization**: Agency-aware indexing strategies
- **Cache Partitioning**: Per-agency cache spaces
- **Resource Allocation**: Fair usage policies
- **Scaling Strategy**: Agency-based sharding

## 7. Scalability & Future Considerations với .NET Core

### 7.1 Horizontal Scaling
- **Microservice Replication**: Per-domain scaling với Kubernetes và Docker containers
- **Database Sharding**: Agency-based sharding strategy sử dụng Entity Framework Core
- **Event Sourcing**: Scalable event processing với Azure Service Bus và MediatR
- **Load Balancing**: YARP reverse proxy với health checks và circuit breakers

### 7.2 Adding New Business Domains
- **Domain Registration Process**: Configuration-driven domain setup với .NET Configuration API
- **Extension Points**: Well-defined interfaces sử dụng dependency injection và plugin architecture
- **Migration Tools**: Entity Framework Core migrations cho data import/export
- **Domain-specific UI**: Component-based UI architecture với Blazor Server/WASM

### 7.3 Integration Framework
- **API Gateway**: YARP với domain-aware routing và middleware pipeline
- **Event Bus**: Cross-domain communication qua Azure Service Bus và SignalR
- **Shared Services**: Common functionality với .NET Standard libraries và NuGet packages
- **Service Discovery**: Dynamic service registration với Consul hoặc Azure Service Fabric

### 7.4 .NET Core Deployment Strategy

#### Container Strategy
```dockerfile
# Multi-stage Dockerfile cho .NET 8
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Agency.API/Agency.API.csproj", "Agency.API/"]
RUN dotnet restore "Agency.API/Agency.API.csproj"
COPY . .
WORKDIR "/src/Agency.API"
RUN dotnet build "Agency.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Agency.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Agency.API.dll"]
```

#### Kubernetes Deployment
```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: agency-api
spec:
  replicas: 3
  selector:
    matchLabels:
      app: agency-api
  template:
    metadata:
      labels:
        app: agency-api
    spec:
      containers:
      - name: agency-api
        image: agency-api:latest
        ports:
        - containerPort: 80
        env:
        - name: ConnectionStrings__DefaultConnection
          valueFrom:
            secretKeyRef:
              name: db-secret
              key: connection-string
        - name: ASPNETCORE_ENVIRONMENT
          value: "Production"
        resources:
          requests:
            memory: "256Mi"
            cpu: "250m"
          limits:
            memory: "512Mi"
            cpu: "500m"
        livenessProbe:
          httpGet:
            path: /health
            port: 80
          initialDelaySeconds: 30
          periodSeconds: 10
        readinessProbe:
          httpGet:
            path: /health/ready
            port: 80
          initialDelaySeconds: 5
          periodSeconds: 5
```

#### Azure DevOps CI/CD Pipeline
```yaml
trigger:
- main

pool:
  vmImage: 'ubuntu-latest'

variables:
  buildConfiguration: 'Release'
  dockerRegistryServiceConnection: 'ACR-Connection'
  imageRepository: 'agency-api'
  containerRegistry: 'agencyacr.azurecr.io'
  dockerfilePath: '$(Build.SourcesDirectory)/Agency.API/Dockerfile'
  tag: '$(Build.BuildId)'

stages:
- stage: Build
  displayName: Build and Test
  jobs:
  - job: Build
    displayName: Build
    steps:
    - task: DotNetCoreCLI@2
      displayName: Restore
      inputs:
        command: 'restore'
        projects: '**/*.csproj'

    - task: DotNetCoreCLI@2
      displayName: Build
      inputs:
        command: 'build'
        projects: '**/*.csproj'
        arguments: '--configuration $(buildConfiguration)'

    - task: DotNetCoreCLI@2
      displayName: Test
      inputs:
        command: 'test'
        projects: '**/*Tests/*.csproj'
        arguments: '--configuration $(buildConfiguration) --collect "Code coverage"'

    - task: Docker@2
      displayName: Build and push Docker image
      inputs:
        command: buildAndPush
        repository: $(imageRepository)
        dockerfile: $(dockerfilePath)
        containerRegistry: $(dockerRegistryServiceConnection)
        tags: |
          $(tag)
          latest

- stage: Deploy
  displayName: Deploy to AKS
  dependsOn: Build
  jobs:
  - deployment: Deploy
    displayName: Deploy
    environment: 'production'
    strategy:
      runOnce:
        deploy:
          steps:
          - task: KubernetesManifest@0
            displayName: Deploy to Kubernetes cluster
            inputs:
              action: deploy
              manifests: |
                $(Pipeline.Workspace)/manifests/deployment.yml
                $(Pipeline.Workspace)/manifests/service.yml
              containers: |
                $(containerRegistry)/$(imageRepository):$(tag)
```

## 8. Shared Infrastructure Services

### 8.1 Service Registry
**Mục đích**: Quản lý và khám phá các service trong hệ thống

**Nghiệp vụ chi tiết**:
- Đăng ký service mới
- Khám phá service
- Health checking
- Load balancing

### 8.2 Config Server
**Mục đích**: Quản lý cấu hình tập trung cho các service

**Nghiệp vụ chi tiết**:
- Quản lý cấu hình theo môi trường
- Cập nhật cấu hình động
- Quản lý bí mật, khóa
- Phân phối cấu hình

### 8.3 API Management
**Mục đích**: Quản lý và giám sát các API trong hệ thống

**Nghiệp vụ chi tiết**:
- Quản lý API gateway
- Rate limiting
- API versioning
- API documentation
- API analytics

### 8.4 Identity Management
**Mục đích**: Quản lý danh tính và xác thực tập trung

**Nghiệp vụ chi tiết**:
- Single Sign-On (SSO)
- Multi-factor Authentication
- OAuth/OIDC provider
- Identity federation
- Access token management

---

## 9. Tích hợp AI/ML với .NET Ecosystem

### 9.1 Kiến trúc AI/ML Services

```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                              AI/ML SERVICES LAYER                               │
├─────────────────┬─────────────────┬─────────────────┬─────────────────────────┤
│ Document AI     │ Content AI      │ Analytics AI    │ Business Intelligence   │
│ Service         │ Service         │ Service         │ Service                 │
└─────────────────┴─────────────────┴─────────────────┴─────────────────────────┘
```

### 9.2 Core AI/ML Components

#### Document AI Service (.NET 8)
**Công nghệ**: Azure Form Recognizer + ML.NET + Azure Cognitive Services

**Nghiệp vụ chi tiết**:
- **OCR & Tiền xử lý**: Azure Computer Vision API cho OCR tiếng Việt, ImageSharp cho xử lý ảnh
- **Phân loại tài liệu**: ML.NET Classification models với custom training data
- **Trích xuất thông tin**: Azure Form Recognizer cho structured data extraction
- **Bóc bảng/biểu mẫu**: Azure Document Intelligence API

**Implementation**:
```csharp
// Document AI Service với ML.NET
public class DocumentAIService
{
    private readonly MLContext _mlContext;
    private readonly FormRecognizerClient _formClient;
    private readonly ComputerVisionClient _visionClient;
    
    public async Task<DocumentClassification> ClassifyDocumentAsync(Stream document)
    {
        // ML.NET model prediction
    }
    
    public async Task<ExtractedData> ExtractDataAsync(Stream document, DocumentType type)
    {
        // Azure Form Recognizer integration
    }
}
```

#### Content AI Service (.NET 8)
**Công nghệ**: Azure OpenAI + ML.NET + Azure Cognitive Services

**Nghiệp vụ chi tiết**:
- **Content Generation**: Azure OpenAI GPT models cho tạo mô tả BĐS, marketing content
- **Sentiment Analysis**: ML.NET sentiment analysis cho customer feedback
- **Language Translation**: Azure Translator cho đa ngôn ngữ
- **Content Optimization**: ML.NET recommendation system

**Implementation**:
```csharp
// Content AI Service với Azure OpenAI
public class ContentAIService
{
    private readonly OpenAIClient _openAIClient;
    private readonly MLContext _mlContext;
    
    public async Task<string> GeneratePropertyDescriptionAsync(PropertyData property)
    {
        // Azure OpenAI integration
    }
    
    public async Task<ContentRecommendation> OptimizeContentAsync(string content)
    {
        // ML.NET recommendation
    }
}
```

#### Analytics AI Service (.NET 8)
**Công nghệ**: ML.NET + Azure Machine Learning + Power BI

**Nghiệp vụ chi tiết**:
- **Price Prediction**: ML.NET regression models cho dự đoán giá BĐS
- **Market Analysis**: Time series forecasting với ML.NET
- **Customer Segmentation**: ML.NET clustering algorithms
- **Performance Analytics**: Real-time analytics với SignalR

#### Business Rules Engine (.NET 8)
**Công nghệ**: Microsoft Rules Engine + Azure Logic Apps

**Nghiệp vụ chi tiết**:
- **Legal Compliance**: Microsoft Rules Engine cho business rules
- **Workflow Automation**: Azure Logic Apps integration
- **Decision Support**: RAG system với Azure Cognitive Search
- **Regulatory Updates**: Automated rule updates từ legal databases

### 9.3 RAG (Retrieval-Augmented Generation) System

#### Knowledge Base Service (.NET 8)
**Công nghệ**: Azure Cognitive Search + Azure OpenAI + SQL Server

**Implementation**:
```csharp
public class RAGService
{
    private readonly SearchClient _searchClient;
    private readonly OpenAIClient _openAIClient;
    private readonly ApplicationDbContext _dbContext;
    
    public async Task<string> QueryLegalKnowledgeAsync(string query)
    {
        // 1. Vector search trong Azure Cognitive Search
        var searchResults = await _searchClient.SearchAsync<LegalDocument>(query);
        
        // 2. Retrieve relevant documents
        var context = BuildContext(searchResults);
        
        // 3. Generate response với Azure OpenAI
        var response = await _openAIClient.GetCompletionsAsync(context + query);
        
        return response;
    }
}
```

### 9.4 MLOps Pipeline với .NET

#### Model Management
**Công nghệ**: Azure Machine Learning + Azure DevOps + ML.NET

**Pipeline**:
```yaml
# Azure DevOps Pipeline cho ML.NET models
trigger:
- main

pool:
  vmImage: 'windows-latest'

steps:
- task: DotNetCoreCLI@2
  displayName: 'Train ML.NET Model'
  inputs:
    command: 'run'
    projects: 'src/ML.Training/ML.Training.csproj'

- task: AzureMLPublishModels@1
  displayName: 'Deploy Model to Azure ML'
  inputs:
    azureSubscription: '$(AzureSubscription)'
    modelPath: '$(Build.ArtifactStagingDirectory)/model.zip'
```

#### Model Serving
**Công nghệ**: ASP.NET Core + Azure Container Instances

```csharp
[ApiController]
[Route("api/[controller]")]
public class PredictionController : ControllerBase
{
    private readonly PredictionEnginePool<PropertyData, PropertyPricePrediction> _predictionEngine;
    
    [HttpPost("property-price")]
    public async Task<PropertyPricePrediction> PredictPropertyPrice([FromBody] PropertyData data)
    {
        return _predictionEngine.Predict(data);
    }
}
```

### 9.5 AI Integration Architecture

```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                              FRONTEND APPLICATIONS                              │
└─────────────────────────────┬───────────────────────────────────────────────────┘
                              │
┌─────────────────────────────▼───────────────────────────────────────────────────┐
│                              API GATEWAY (YARP)                                 │
└─────────────────────────────┬───────────────────────────────────────────────────┘
                              │
┌─────────────────────────────▼───────────────────────────────────────────────────┐
│                           .NET CORE SERVICES                                   │
├─────────────────┬─────────────────┬─────────────────┬─────────────────────────┤
│ Document AI     │ Content AI      │ Analytics AI    │ Business Rules          │
│ Service         │ Service         │ Service         │ Engine                  │
└─────────┬───────┴─────────┬───────┴─────────┬───────┴─────────────────────────┘
          │                 │                 │
┌─────────▼─────────────────▼─────────────────▼─────────────────────────────────┐
│                         AZURE AI SERVICES                                    │
├─────────────────┬─────────────────┬─────────────────┬─────────────────────────┤
│ Form Recognizer │ OpenAI GPT      │ Cognitive Search│ Machine Learning        │
│ Computer Vision │ Translator      │ Language        │ AutoML                  │
└─────────────────┴─────────────────┴─────────────────┴─────────────────────────┘
```

### 9.6 Performance & Monitoring

#### AI Model Monitoring
**Công nghệ**: Application Insights + Azure Monitor + ML.NET

```csharp
public class ModelMonitoringService
{
    private readonly TelemetryClient _telemetryClient;
    
    public void TrackPrediction(string modelName, double confidence, TimeSpan responseTime)
    {
        _telemetryClient.TrackMetric($"{modelName}.Confidence", confidence);
        _telemetryClient.TrackMetric($"{modelName}.ResponseTime", responseTime.TotalMilliseconds);
    }
    
    public void TrackModelDrift(string modelName, double driftScore)
    {
        if (driftScore > 0.8)
        {
            _telemetryClient.TrackEvent($"{modelName}.DriftAlert", 
                new Dictionary<string, string> { ["DriftScore"] = driftScore.ToString() });
        }
    }
}
```