# Stop Agency System Services
Write-Host "🛑 Stopping Agency System services..." -ForegroundColor Yellow

# Stop and remove containers
docker-compose down

# Remove unused volumes (optional)
$removeVolumes = Read-Host "Do you want to remove data volumes? (y/N)"
if ($removeVolumes -eq "y" -or $removeVolumes -eq "Y") {
    Write-Host "🗑️  Removing volumes..." -ForegroundColor Yellow
    docker-compose down -v
    Write-Host "✅ Volumes removed" -ForegroundColor Green
}

# Clean up unused Docker resources
Write-Host "🧹 Cleaning up unused Docker resources..." -ForegroundColor Yellow
docker system prune -f

Write-Host "✅ Agency System stopped successfully!" -ForegroundColor Green
