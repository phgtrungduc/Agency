FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/Business/Agency.CrmService/Agency.CrmService.csproj", "src/Services/Business/Agency.CrmService/"]
COPY ["src/Shared/Agency.Shared.Domain/Agency.Shared.Domain.csproj", "src/Shared/Agency.Shared.Domain/"]
COPY ["src/Shared/Agency.Shared.Contracts/Agency.Shared.Contracts.csproj", "src/Shared/Agency.Shared.Contracts/"]
COPY ["src/Shared/Agency.Shared.EventBus/Agency.Shared.EventBus.csproj", "src/Shared/Agency.Shared.EventBus/"]
COPY ["src/BuildingBlocks/Agency.BuildingBlocks.WebHost/Agency.BuildingBlocks.WebHost.csproj", "src/BuildingBlocks/Agency.BuildingBlocks.WebHost/"]

RUN dotnet restore "src/Services/Business/Agency.CrmService/Agency.CrmService.csproj"
COPY . .
WORKDIR "/src/src/Services/Business/Agency.CrmService"
RUN dotnet build "Agency.CrmService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Agency.CrmService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Agency.CrmService.dll"]
