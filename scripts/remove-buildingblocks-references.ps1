#!/usr/bin/env pwsh

# Script to remove all BuildingBlocks references from projects

Write-Host "🔧 Removing BuildingBlocks references from all services..." -ForegroundColor Yellow

# Get all .csproj files that reference BuildingBlocks
$projectFiles = Get-ChildItem -Path "src/Services" -Filter "*.csproj" -Recurse

foreach ($projectFile in $projectFiles) {
    Write-Host "Processing: $($projectFile.Name)" -ForegroundColor Cyan
    
    $content = Get-Content $projectFile.FullName
    
    # Remove BuildingBlocks project references
    $newContent = $content | Where-Object { 
        $_ -notmatch "Agency\.BuildingBlocks" 
    }
    
    if ($content.Count -ne $newContent.Count) {
        $newContent | Set-Content $projectFile.FullName
        Write-Host "  ✅ Removed BuildingBlocks references from $($projectFile.Name)" -ForegroundColor Green
    } else {
        Write-Host "  ➡️  No BuildingBlocks references found in $($projectFile.Name)" -ForegroundColor Gray
    }
}

# Get all Program.cs files that import BuildingBlocks
$programFiles = Get-ChildItem -Path "src/Services" -Filter "Program.cs" -Recurse

foreach ($programFile in $programFiles) {
    Write-Host "Processing: $($programFile.FullName)" -ForegroundColor Cyan
    
    $content = Get-Content $programFile.FullName
    
    # Remove BuildingBlocks using statements
    $newContent = $content | Where-Object { 
        $_ -notmatch "using Agency\.BuildingBlocks" 
    }
    
    # Remove BuildingBlocks method calls
    $newContent = $newContent | ForEach-Object {
        $line = $_
        # Replace BuildingBlocks extension methods with standard ones
        $line = $line -replace "\.AddCommonServices\(\)", ".AddControllers().AddEndpointsApiExplorer().AddSwaggerGen().AddHealthChecks()"
        $line = $line -replace "\.UseCommonMiddleware\(\)", ".UseSwagger().UseSwaggerUI().UseAuthentication().UseAuthorization().MapControllers().MapHealthChecks(""/health"")"
        return $line
    }
    
    if (($content -join "`n") -ne ($newContent -join "`n")) {
        $newContent | Set-Content $programFile.FullName
        Write-Host "  ✅ Updated BuildingBlocks imports in $($programFile.Name)" -ForegroundColor Green
    } else {
        Write-Host "  ➡️  No BuildingBlocks imports found in $($programFile.Name)" -ForegroundColor Gray
    }
}

# Also check Dockerfiles
$dockerFiles = Get-ChildItem -Path "src/Services" -Filter "Dockerfile" -Recurse

foreach ($dockerFile in $dockerFiles) {
    $content = Get-Content $dockerFile.FullName
    
    # Remove BuildingBlocks copy statements
    $newContent = $content | Where-Object { 
        $_ -notmatch "BuildingBlocks" 
    }
    
    if ($content.Count -ne $newContent.Count) {
        $newContent | Set-Content $dockerFile.FullName
        Write-Host "  ✅ Updated $($dockerFile.Name)" -ForegroundColor Green
    }
}

Write-Host "🎉 BuildingBlocks cleanup completed!" -ForegroundColor Green
