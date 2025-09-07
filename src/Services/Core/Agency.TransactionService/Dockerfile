FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/Core/Agency.TransactionService/Agency.TransactionService.csproj", "src/Services/Core/Agency.TransactionService/"]
COPY ["src/Shared/Agency.Shared.Domain/Agency.Shared.Domain.csproj", "src/Shared/Agency.Shared.Domain/"]
COPY ["src/BuildingBlocks/Agency.BuildingBlocks.WebHost/Agency.BuildingBlocks.WebHost.csproj", "src/BuildingBlocks/Agency.BuildingBlocks.WebHost/"]

RUN dotnet restore "src/Services/Core/Agency.TransactionService/Agency.TransactionService.csproj"
COPY . .
WORKDIR "/src/src/Services/Core/Agency.TransactionService"
RUN dotnet build "Agency.TransactionService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Agency.TransactionService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Agency.TransactionService.dll"]
