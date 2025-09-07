# Real Estate Service

## Mô tả
Real Estate Service là domain-specific service chuyên biệt cho lĩnh vực bất động sản. Service này cung cấp các tính năng chuyên sâu về quản lý bất động sản, định giá, và các giao dịch bất động sản.

## Chức năng chính

### 🏠 **Property Management**
- Quản lý danh mục bất động sản
- Property listing và showcase
- Property categorization
- Virtual tour integration

### 💰 **Property Valuation**
- Automated valuation models (AVM)
- Comparative market analysis (CMA)
- Price trend analysis
- Investment ROI calculations

### 📍 **Location Intelligence**
- Geographic information system (GIS)
- Neighborhood analysis
- Amenity mapping
- Transportation accessibility

### 📊 **Market Analytics**
- Market trend analysis
- Price prediction models
- Demand forecasting
- Investment opportunities

## API Endpoints

### Property Management
```http
GET /api/realestate/properties
GET /api/realestate/properties/{id}
POST /api/realestate/properties
PUT /api/realestate/properties/{id}
DELETE /api/realestate/properties/{id}
```

### Property Search
```http
GET /api/realestate/properties/search
POST /api/realestate/properties/advanced-search
GET /api/realestate/properties/nearby
GET /api/realestate/properties/similar/{id}
```

### Valuation
```http
GET /api/realestate/properties/{id}/valuation
POST /api/realestate/valuation/estimate
GET /api/realestate/valuation/history/{id}
GET /api/realestate/market/trends
```

### Analytics
```http
GET /api/realestate/analytics/market-overview
GET /api/realestate/analytics/price-trends
GET /api/realestate/analytics/investment-opportunities
GET /api/realestate/reports/market-report
```

## Data Models

### PropertyEntity
```csharp
public class PropertyEntity : BaseTenantEntity
{
    public string PropertyType { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public decimal Area { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public string Address { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string? Features { get; set; } // JSON
    public string Status { get; set; }
}
```

### Request/Response DTOs
- `CreatePropertyRequest` - Tạo bất động sản mới
- `PropertySearchRequest` - Tìm kiếm nâng cao
- `PropertyDto` - Thông tin bất động sản
- `ValuationDto` - Thông tin định giá
- `MarketAnalysisDto` - Phân tích thị trường

## Business Logic

### Property Types
- **Residential**
  - House (Nhà riêng)
  - Apartment (Căn hộ)
  - Villa (Biệt thự)
  - Townhouse (Nhà phố)
- **Commercial**
  - Office (Văn phòng)
  - Retail (Cửa hàng)
  - Warehouse (Kho bãi)
  - Industrial (Công nghiệp)
- **Land**
  - Residential Land (Đất thổ cư)
  - Commercial Land (Đất thương mại)
  - Agricultural Land (Đất nông nghiệp)

### Property Status
- **Available** - Có sẵn
- **Pending** - Đang chờ
- **Sold** - Đã bán
- **Rented** - Đã cho thuê
- **Off Market** - Ngưng bán

### Valuation Models
```csharp
public class PropertyValuation
{
    public decimal EstimatedValue { get; set; }
    public decimal ConfidenceScore { get; set; }
    public ValuationMethod Method { get; set; }
    public List<ComparableProperty> Comparables { get; set; }
    public Dictionary<string, decimal> FactorWeights { get; set; }
}

public enum ValuationMethod
{
    ComparativeMarketAnalysis,
    CostApproach,
    IncomeApproach,
    AutomatedValuationModel
}
```

## Configuration

### Real Estate Settings
```json
{
  "RealEstate": {
    "DefaultSearchRadius": 5000, // meters
    "MaxSearchResults": 100,
    "EnableValuation": true,
    "EnableMarketAnalysis": true,
    "CacheValuationHours": 24
  },
  "Valuation": {
    "ComparablePropertyCount": 5,
    "MaxComparableDistance": 2000, // meters
    "MaxComparableAge": 365, // days
    "FactorWeights": {
      "Location": 0.4,
      "Size": 0.25,
      "Age": 0.15,
      "Condition": 0.1,
      "Features": 0.1
    }
  },
  "Maps": {
    "GoogleMapsApiKey": "...",
    "EnableStreetView": true,
    "EnableSatelliteView": true
  }
}
```

## Business Rules

### Property Validation
- Required fields validation
- Price range validation
- Geographic coordinate validation
- Property type specific rules

### Search Logic
- Distance-based search
- Price range filtering
- Feature-based matching
- Availability filtering

### Valuation Rules
- Minimum comparable properties required
- Maximum distance for comparables
- Age adjustment factors
- Condition adjustment factors

## Events Published

### Real Estate Events
```csharp
public record PropertyListedEvent(Guid PropertyId, string PropertyType, decimal Price);
public record PropertySoldEvent(Guid PropertyId, decimal SoldPrice, DateTime SoldDate);
public record PropertyValuationUpdatedEvent(Guid PropertyId, decimal NewValuation);
public record MarketTrendUpdatedEvent(string Area, decimal PriceChange, DateTime UpdatedAt);
```

## Integration Points

### Inventory Service
- Property inventory management
- Status synchronization
- Availability updates

### Transaction Service
- Property transaction processing
- Sale/rental agreements
- Commission calculations

### CRM Service
- Property inquiry management
- Customer property preferences
- Lead property matching

### Marketing Service
- Property listing campaigns
- Targeted property marketing
- Market analysis reports

## Dependencies
- Entity Framework Core
- AutoMapper
- MediatR
- FluentValidation
- NetTopologySuite (GIS operations)
- ML.NET (valuation models)

## Chạy Service

```bash
# Development
dotnet run --urls="https://localhost:5301"

# Production
dotnet run --environment Production

# Docker
docker build -t agency-realestateservice .
docker run -p 5301:80 agency-realestateservice
```

## Database
- **Primary**: SQL Server with spatial extensions
- **Tables**: Properties, PropertyTransactions, PropertyValuations, MarketData
- **Spatial Indexes**: Location-based queries
- **Indexes**: PropertyType, Price, Area, Status

## Advanced Features

### Geographic Intelligence
- Spatial queries for nearby properties
- Polygon-based area searches
- Distance calculations
- Map integration

### Machine Learning
- Price prediction models
- Market trend analysis
- Investment scoring
- Demand forecasting

### Virtual Tours
- 360° photo integration
- Virtual reality support
- Floor plan visualization
- Interactive property tours

## Market Analysis

### Price Trends
- Historical price analysis
- Seasonal trend detection
- Market cycle identification
- Price prediction algorithms

### Investment Analysis
- ROI calculations
- Cash flow projections
- Market appreciation rates
- Risk assessment

### Comparative Analysis
- Property comparison tools
- Market segment analysis
- Competitive pricing
- Value proposition analysis

## Search Capabilities

### Advanced Search
- Multi-criteria filtering
- Geographic boundary search
- Commute time search
- School district search

### AI-Powered Search
- Natural language queries
- Image-based search
- Recommendation engine
- Similar property suggestions

## Reporting Features

### Market Reports
- Monthly market summaries
- Price trend reports
- Inventory analysis
- Demand/supply metrics

### Property Reports
- Individual property analysis
- Valuation reports
- Investment projections
- Market positioning

## Third-party Integrations

### Map Services
- Google Maps integration
- Mapbox support
- OpenStreetMap compatibility
- Satellite imagery

### Data Sources
- MLS integration
- Government property records
- Market data providers
- Economic indicators

### Valuation Services
- Third-party AVM integration
- Professional appraisal services
- Market data validation
- Comparable sales data

## Monitoring
- Health checks: Database + external APIs
- Metrics: Search performance, valuation accuracy
- Logging: Property operations, search queries
- Alerts: Data quality issues, valuation discrepancies

## Security
- Property data privacy
- Location data protection
- Financial information security
- Access control for sensitive data
- Audit logging for all property operations
