FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/Business/Agency.NotificationService/Agency.NotificationService.csproj", "src/Services/Business/Agency.NotificationService/"]
COPY ["src/Shared/Agency.Shared.Domain/Agency.Shared.Domain.csproj", "src/Shared/Agency.Shared.Domain/"]
COPY ["src/BuildingBlocks/Agency.BuildingBlocks.WebHost/Agency.BuildingBlocks.WebHost.csproj", "src/BuildingBlocks/Agency.BuildingBlocks.WebHost/"]

RUN dotnet restore "src/Services/Business/Agency.NotificationService/Agency.NotificationService.csproj"
COPY . .
WORKDIR "/src/src/Services/Business/Agency.NotificationService"
RUN dotnet build "Agency.NotificationService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Agency.NotificationService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Agency.NotificationService.dll"]
