# PLC Code Generator - Startup Script
# Starts the .NET backend on port 5000

Write-Host "🚀 Starting .NET 8 Backend..." -ForegroundColor Cyan
$env:ASPNETCORE_URLS = "http://localhost:5000"
$env:ASPNETCORE_ENVIRONMENT = "Development"

& ".\.dotnet\dotnet.exe" run --project PlcGenerator.Api.csproj
