# Script to create a new microservice
param(
    [Parameter(Mandatory=$true)]
    [string]$ServiceName,
    
    [Parameter(Mandatory=$true)]
    [ValidateSet("Core", "Business", "Domain")]
    [string]$ServiceType,
    
    [Parameter(Mandatory=$true)]
    [int]$Port
)

$ServicePath = "src/Services/$ServiceType/Agency.$ServiceName"
$ProjectName = "Agency.$ServiceName"

Write-Host "Creating service: $ServiceName in $ServiceType category on port $Port" -ForegroundColor Green

# Create directory structure
New-Item -ItemType Directory -Force -Path "$ServicePath/Controllers"
New-Item -ItemType Directory -Force -Path "$ServicePath/Services"
New-Item -ItemType Directory -Force -Path "$ServicePath/DTOs"
New-Item -ItemType Directory -Force -Path "$ServicePath/Extensions"
New-Item -ItemType Directory -Force -Path "$ServicePath/Mappings"

# Create .csproj file
$CsprojContent = @"
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="8.0.0" />
    <PackageReference Include="Swashbuckle.AspNetCore" Version="6.4.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
    <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.0" />
    <PackageReference Include="AutoMapper.Extensions.Microsoft.DependencyInjection" Version="12.0.1" />
    <PackageReference Include="MediatR" Version="12.2.0" />
    <PackageReference Include="FluentValidation.AspNetCore" Version="11.3.0" />
    <PackageReference Include="Serilog.AspNetCore" Version="8.0.0" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\..\..\Shared\Agency.Shared.Domain\Agency.Shared.Domain.csproj" />
    <ProjectReference Include="..\..\..\Shared\Agency.Shared.Contracts\Agency.Shared.Contracts.csproj" />
    <ProjectReference Include="..\..\..\Shared\Agency.Shared.EventBus\Agency.Shared.EventBus.csproj" />
    <ProjectReference Include="..\..\..\Shared\Agency.Shared.Security\Agency.Shared.Security.csproj" />
    <ProjectReference Include="..\..\..\BuildingBlocks\Agency.BuildingBlocks.WebHost\Agency.BuildingBlocks.WebHost.csproj" />
  </ItemGroup>

</Project>
"@

Set-Content -Path "$ServicePath/$ProjectName.csproj" -Value $CsprojContent

# Create Program.cs
$ProgramContent = @"
using Agency.$ServiceName.Extensions;
using Agency.Shared.Domain.Data;
using Agency.BuildingBlocks.WebHost.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add common services
builder.AddCommonServices();

// Add Entity Framework
builder.Services.AddDbContext<AgencyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add application services
builder.Services.Add$($ServiceName)Services(builder.Configuration);

var app = builder.Build();

// Use common middleware
app.UseCommonMiddleware();

// Auto-migrate database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AgencyDbContext>();
    context.Database.Migrate();
}

app.Run();
"@

Set-Content -Path "$ServicePath/Program.cs" -Value $ProgramContent

# Create appsettings.json
$AppsettingsContent = @"
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=AgencyDB;Integrated Security=true;TrustServerCertificate=true;"
  },
  "Jwt": {
    "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!"
  },
  "RabbitMQ": {
    "HostName": "localhost",
    "Port": 5672,
    "UserName": "guest",
    "Password": "guest",
    "VirtualHost": "/",
    "ExchangeName": "agency.events",
    "QueuePrefix": "agency.$($ServiceName.ToLower())"
  },
  "Serilog": {
    "Using": ["Serilog.Sinks.Console", "Serilog.Sinks.File"],
    "MinimumLevel": "Information",
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext} {Message:lj}{NewLine}{Exception}"
        }
      },
      {
        "Name": "File",
        "Args": {
          "path": "logs/$($ServiceName.ToLower())-service-.log",
          "rollingInterval": "Day",
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext} {Message:lj}{NewLine}{Exception}"
        }
      }
    ]
  }
}
"@

Set-Content -Path "$ServicePath/appsettings.json" -Value $AppsettingsContent

# Create Dockerfile
$DockerfileContent = @"
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/$ServiceType/Agency.$ServiceName/Agency.$ServiceName.csproj", "src/Services/$ServiceType/Agency.$ServiceName/"]
COPY ["src/Shared/Agency.Shared.Domain/Agency.Shared.Domain.csproj", "src/Shared/Agency.Shared.Domain/"]
COPY ["src/Shared/Agency.Shared.Contracts/Agency.Shared.Contracts.csproj", "src/Shared/Agency.Shared.Contracts/"]
COPY ["src/Shared/Agency.Shared.EventBus/Agency.Shared.EventBus.csproj", "src/Shared/Agency.Shared.EventBus/"]
COPY ["src/Shared/Agency.Shared.Security/Agency.Shared.Security.csproj", "src/Shared/Agency.Shared.Security/"]
COPY ["src/BuildingBlocks/Agency.BuildingBlocks.WebHost/Agency.BuildingBlocks.WebHost.csproj", "src/BuildingBlocks/Agency.BuildingBlocks.WebHost/"]

RUN dotnet restore "src/Services/$ServiceType/Agency.$ServiceName/Agency.$ServiceName.csproj"
COPY . .
WORKDIR "/src/src/Services/$ServiceType/Agency.$ServiceName"
RUN dotnet build "Agency.$ServiceName.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Agency.$ServiceName.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Agency.$ServiceName.dll"]
"@

Set-Content -Path "$ServicePath/Dockerfile" -Value $DockerfileContent

Write-Host "✅ Service $ServiceName created successfully!" -ForegroundColor Green
Write-Host "📁 Location: $ServicePath" -ForegroundColor Yellow
Write-Host "🚀 Port: $Port" -ForegroundColor Yellow
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "1. Add controllers, services, and DTOs" -ForegroundColor White
Write-Host "2. Update docker-compose.yml with the new service" -ForegroundColor White
Write-Host "3. Update API Gateway routing configuration" -ForegroundColor White
