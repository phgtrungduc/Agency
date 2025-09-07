# Build and Run Agency System
# This script builds all services and starts them using Docker Compose

Write-Host "🏗️  Building Agency System..." -ForegroundColor Green

# Check if Docker is running
try {
    docker version | Out-Null
    Write-Host "✅ Docker is running" -ForegroundColor Green
}
catch {
    Write-Host "❌ Docker is not running. Please start Docker Desktop." -ForegroundColor Red
    exit 1
}

# Check if .NET 8 SDK is installed
try {
    $dotnetVersion = dotnet --version
    Write-Host "✅ .NET SDK version: $dotnetVersion" -ForegroundColor Green
}
catch {
    Write-Host "❌ .NET 8 SDK is not installed. Please install .NET 8 SDK." -ForegroundColor Red
    exit 1
}

# Build the solution
Write-Host "🔨 Building .NET solution..." -ForegroundColor Yellow
dotnet build Agency.sln --configuration Release

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Build failed!" -ForegroundColor Red
    exit 1
}

Write-Host "✅ Build successful!" -ForegroundColor Green

# Create necessary directories
Write-Host "📁 Creating directories..." -ForegroundColor Yellow
New-Item -ItemType Directory -Force -Path "logs"
New-Item -ItemType Directory -Force -Path "data"

# Stop any existing containers
Write-Host "🛑 Stopping existing containers..." -ForegroundColor Yellow
docker-compose down

# Start infrastructure services first
Write-Host "🚀 Starting infrastructure services..." -ForegroundColor Yellow
docker-compose up -d sqlserver redis rabbitmq elasticsearch

# Wait for SQL Server to be ready
Write-Host "⏳ Waiting for SQL Server to be ready..." -ForegroundColor Yellow
$maxAttempts = 30
$attempt = 0
do {
    Start-Sleep -Seconds 2
    $attempt++
    try {
        # Test SQL Server connection
        $result = docker exec agency-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "YourStrong@Passw0rd" -Q "SELECT 1" 2>$null
        if ($result -match "1") {
            Write-Host "✅ SQL Server is ready!" -ForegroundColor Green
            break
        }
    }
    catch {
        # Continue waiting
    }
    
    if ($attempt -eq $maxAttempts) {
        Write-Host "❌ SQL Server failed to start within timeout" -ForegroundColor Red
        exit 1
    }
    
    Write-Host "⏳ Attempt $attempt/$maxAttempts - SQL Server not ready yet..." -ForegroundColor Yellow
} while ($true)

# Wait for RabbitMQ to be ready
Write-Host "⏳ Waiting for RabbitMQ to be ready..." -ForegroundColor Yellow
$maxAttempts = 30
$attempt = 0
do {
    Start-Sleep -Seconds 2
    $attempt++
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:15672" -TimeoutSec 5 -ErrorAction SilentlyContinue
        if ($response.StatusCode -eq 200) {
            Write-Host "✅ RabbitMQ is ready!" -ForegroundColor Green
            break
        }
    }
    catch {
        # Continue waiting
    }
    
    if ($attempt -eq $maxAttempts) {
        Write-Host "❌ RabbitMQ failed to start within timeout" -ForegroundColor Red
        exit 1
    }
    
    Write-Host "⏳ Attempt $attempt/$maxAttempts - RabbitMQ not ready yet..." -ForegroundColor Yellow
} while ($true)

# Start all services
Write-Host "🚀 Starting all services..." -ForegroundColor Yellow
docker-compose up -d

# Wait for services to be healthy
Write-Host "⏳ Waiting for services to be healthy..." -ForegroundColor Yellow
Start-Sleep -Seconds 30

# Check service health
Write-Host "🔍 Checking service health..." -ForegroundColor Yellow

$services = @(
    @{ Name = "API Gateway"; Url = "http://localhost:5000/health" },
    @{ Name = "User Service"; Url = "http://localhost:5101/health" }
)

foreach ($service in $services) {
    try {
        $response = Invoke-WebRequest -Uri $service.Url -TimeoutSec 10
        if ($response.StatusCode -eq 200) {
            Write-Host "✅ $($service.Name) is healthy" -ForegroundColor Green
        } else {
            Write-Host "⚠️  $($service.Name) returned status $($response.StatusCode)" -ForegroundColor Yellow
        }
    }
    catch {
        Write-Host "❌ $($service.Name) is not responding" -ForegroundColor Red
    }
}

Write-Host ""
Write-Host "🎉 Agency System is running!" -ForegroundColor Green
Write-Host ""
Write-Host "📋 Service URLs:" -ForegroundColor Cyan
Write-Host "   • API Gateway: http://localhost:5000" -ForegroundColor White
Write-Host "   • API Gateway (HTTPS): https://localhost:5001" -ForegroundColor White
Write-Host "   • User Service: http://localhost:5101" -ForegroundColor White
Write-Host "   • Swagger UI: http://localhost:5101/swagger" -ForegroundColor White
Write-Host ""
Write-Host "🔧 Management URLs:" -ForegroundColor Cyan
Write-Host "   • RabbitMQ Management: http://localhost:15672 (admin/admin123)" -ForegroundColor White
Write-Host "   • Elasticsearch: http://localhost:9200" -ForegroundColor White
Write-Host ""
Write-Host "📊 Database:" -ForegroundColor Cyan
Write-Host "   • SQL Server: localhost:1433 (sa/YourStrong@Passw0rd)" -ForegroundColor White
Write-Host "   • Redis: localhost:6379" -ForegroundColor White
Write-Host ""
Write-Host "📝 Logs:" -ForegroundColor Cyan
Write-Host "   • View logs: docker-compose logs -f [service-name]" -ForegroundColor White
Write-Host "   • View all logs: docker-compose logs -f" -ForegroundColor White
Write-Host ""
Write-Host "🛑 To stop all services: docker-compose down" -ForegroundColor Yellow
