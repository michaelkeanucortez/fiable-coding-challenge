param(
    [string]$TestCategory = "all",
    [bool]$Headless = $true,
    [int]$SlowMotion = 0,
    [string]$Browser = "chromium",
    [bool]$GenerateReport = $true
)

Write-Host "ABN Lookup Automation Test Execution Script" -ForegroundColor Green
Write-Host "=============================================" -ForegroundColor Green

# Set environment variables
$env:HEADLESS = $Headless.ToString().ToLower()
$env:SLOW_MOTION = $SlowMotion.ToString()
$env:BROWSER_TYPE = $Browser

Write-Host "Configuration:" -ForegroundColor Yellow
Write-Host "  - Test Category: $TestCategory" -ForegroundColor White
Write-Host "  - Headless Mode: $Headless" -ForegroundColor White
Write-Host "  - Slow Motion: $SlowMotion ms" -ForegroundColor White
Write-Host "  - Browser: $Browser" -ForegroundColor White
Write-Host ""

# Check if solution exists
if (-not (Test-Path "ABNLookupAutomation.sln")) {
    Write-Host "Error: ABNLookupAutomation.sln not found in current directory" -ForegroundColor Red
    Write-Host "Please run this script from the root directory of the project" -ForegroundColor Red
    exit 1
}

# Restore packages
Write-Host "Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore ABNLookupAutomation.sln
if ($LASTEXITCODE -ne 0) {
    Write-Host "Failed to restore packages" -ForegroundColor Red
    exit 1
}

# Build solution
Write-Host "Building solution..." -ForegroundColor Yellow
dotnet build ABNLookupAutomation.sln --configuration Release
if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed" -ForegroundColor Red
    exit 1
}

# Install Playwright browsers if needed
Write-Host "Installing Playwright browsers..." -ForegroundColor Yellow
$playwrightPath = "ABNLookupAutomation\bin\Release\net7.0\playwright.ps1"
if (Test-Path $playwrightPath) {
    & $playwrightPath install
} else {
    Write-Host "Installing Playwright globally..." -ForegroundColor Yellow
    dotnet tool install --global Microsoft.Playwright.CLI
    playwright install
}

# Create directories for reports and screenshots
$reportsDir = "ABNLookupAutomation\Reports"
$screenshotsDir = "ABNLookupAutomation\Screenshots"
if (-not (Test-Path $reportsDir)) { New-Item -ItemType Directory -Path $reportsDir -Force }
if (-not (Test-Path $screenshotsDir)) { New-Item -ItemType Directory -Path $screenshotsDir -Force }

# Prepare test filter
$testFilter = ""
switch ($TestCategory.ToLower()) {
    "smoke" { $testFilter = "--filter TestCategory=smoke" }
    "positive" { $testFilter = "--filter TestCategory=positive" }
    "negative" { $testFilter = "--filter TestCategory=negative" }
    "ui" { $testFilter = "--filter TestCategory=ui" }
    "boundary" { $testFilter = "--filter TestCategory=boundary" }
    "accessibility" { $testFilter = "--filter TestCategory=accessibility" }
    "performance" { $testFilter = "--filter TestCategory=performance" }
    "all" { $testFilter = "" }
    default { 
        Write-Host "Unknown test category: $TestCategory" -ForegroundColor Red
        Write-Host "Valid categories: smoke, positive, negative, ui, boundary, accessibility, performance, all" -ForegroundColor Yellow
        exit 1
    }
}

# Run tests
Write-Host "Running tests..." -ForegroundColor Yellow
$testCommand = "dotnet test ABNLookupAutomation.sln --configuration Release --logger `"console;verbosity=normal`" --logger `"trx;LogFileName=TestResults.trx`" $testFilter"

Write-Host "Executing: $testCommand" -ForegroundColor Gray
Invoke-Expression $testCommand

$testExitCode = $LASTEXITCODE

# Display results
Write-Host ""
Write-Host "Test Execution Completed" -ForegroundColor Green
Write-Host "========================" -ForegroundColor Green

if ($testExitCode -eq 0) {
    Write-Host "All tests passed successfully!" -ForegroundColor Green
} else {
    Write-Host "Some tests failed. Exit code: $testExitCode" -ForegroundColor Red
}

# Display report locations
Write-Host ""
Write-Host "Generated Artifacts:" -ForegroundColor Yellow
Write-Host "  - Test Results: ABNLookupAutomation\TestResults\" -ForegroundColor White
Write-Host "  - HTML Reports: ABNLookupAutomation\Reports\" -ForegroundColor White
Write-Host "  - Screenshots: ABNLookupAutomation\Screenshots\" -ForegroundColor White

# Open report if requested
if ($GenerateReport -and (Test-Path "$reportsDir\*.html")) {
    $latestReport = Get-ChildItem "$reportsDir\*.html" | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($latestReport) {
        Write-Host ""
        Write-Host "Opening test report: $($latestReport.Name)" -ForegroundColor Green
        Start-Process $latestReport.FullName
    }
}

Write-Host ""
Write-Host "Script execution completed." -ForegroundColor Green

exit $testExitCode