# generate-coverage.ps1
param(
    [string]$OutputPath = "CoverageReports",
    [switch]$OpenReport
)

Write-Host "🔍 Starting Test Coverage Analysis..." -ForegroundColor Green

# Clean previous coverage data
if (Test-Path "TestResults") {
    Remove-Item "TestResults" -Recurse -Force
}
if (Test-Path $OutputPath) {
    Remove-Item $OutputPath -Recurse -Force
}

# Build the solution first
Write-Host "🔨 Building solution..." -ForegroundColor Cyan
dotnet build --configuration Debug
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Build failed!" -ForegroundColor Red
    exit 1
}

# Run tests with coverage for all test projects
Write-Host "🧪 Running all tests with coverage..." -ForegroundColor Cyan
dotnet test --no-build --configuration Debug `
    --collect:"XPlat Code Coverage" `
    --results-directory:./TestResults `
    --settings:coverlet.runsettings `
    --logger:"console;verbosity=normal"

# Find all coverage files
$coverageFiles = Get-ChildItem -Path "./TestResults" -Filter "coverage.cobertura.xml" -Recurse | ForEach-Object { $_.FullName }

if ($coverageFiles.Count -eq 0) {
    Write-Host "❌ No coverage files found!" -ForegroundColor Red
    exit 1
}

Write-Host "📈 Found $($coverageFiles.Count) coverage file(s)" -ForegroundColor Green

# Generate consolidated report using ReportGenerator
Write-Host "📋 Generating Coverage Report..." -ForegroundColor Magenta

$coverageFilesString = $coverageFiles -join ";"

# Install ReportGenerator tool if not present
dotnet tool install -g dotnet-reportgenerator-globaltool

# Generate the report
dotnet reportgenerator `
    "-reports:$coverageFilesString" `
    "-targetdir:$OutputPath" `
    "-reporttypes:Html;TextSummary" `
    "-title:Shop Management System - Test Coverage Report"

if (Test-Path "$OutputPath/index.html") {
    Write-Host "✅ Coverage Report Generated Successfully!" -ForegroundColor Green
    Write-Host "📂 Report Location: $OutputPath/index.html" -ForegroundColor White

    # Display summary
    if (Test-Path "$OutputPath/Summary.txt") {
        Write-Host "`n📊 COVERAGE SUMMARY:" -ForegroundColor Yellow
        Get-Content "$OutputPath/Summary.txt"
    }

    if ($OpenReport) {
        Write-Host "🌐 Opening report in browser..." -ForegroundColor Cyan
        Start-Process "$OutputPath/index.html"
    }
} else {
    Write-Host "❌ Failed to generate coverage report!" -ForegroundColor Red
    exit 1
}
