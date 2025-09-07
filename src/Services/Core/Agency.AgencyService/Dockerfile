FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/Core/Agency.AgencyService/Agency.AgencyService.csproj", "src/Services/Core/Agency.AgencyService/"]
COPY ["src/Shared/Agency.Shared.Domain/Agency.Shared.Domain.csproj", "src/Shared/Agency.Shared.Domain/"]
COPY ["src/Shared/Agency.Shared.Contracts/Agency.Shared.Contracts.csproj", "src/Shared/Agency.Shared.Contracts/"]
COPY ["src/Shared/Agency.Shared.EventBus/Agency.Shared.EventBus.csproj", "src/Shared/Agency.Shared.EventBus/"]
COPY ["src/Shared/Agency.Shared.Security/Agency.Shared.Security.csproj", "src/Shared/Agency.Shared.Security/"]
COPY ["src/BuildingBlocks/Agency.BuildingBlocks.WebHost/Agency.BuildingBlocks.WebHost.csproj", "src/BuildingBlocks/Agency.BuildingBlocks.WebHost/"]

RUN dotnet restore "src/Services/Core/Agency.AgencyService/Agency.AgencyService.csproj"
COPY . .
WORKDIR "/src/src/Services/Core/Agency.AgencyService"
RUN dotnet build "Agency.AgencyService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Agency.AgencyService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Agency.AgencyService.dll"]
