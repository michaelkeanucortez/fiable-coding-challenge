#!/bin/bash

# ABN Lookup Automation Test Execution Script for Linux/macOS

# Default parameters
TEST_CATEGORY="all"
HEADLESS="true"
SLOW_MOTION="0"
BROWSER="chromium"
GENERATE_REPORT="true"

# Parse command line arguments
while [[ $# -gt 0 ]]; do
    case $1 in
        --category)
            TEST_CATEGORY="$2"
            shift 2
            ;;
        --headless)
            HEADLESS="$2"
            shift 2
            ;;
        --slow-motion)
            SLOW_MOTION="$2"
            shift 2
            ;;
        --browser)
            BROWSER="$2"
            shift 2
            ;;
        --no-report)
            GENERATE_REPORT="false"
            shift
            ;;
        *)
            echo "Unknown option $1"
            echo "Usage: $0 [--category <category>] [--headless <true|false>] [--slow-motion <ms>] [--browser <browser>] [--no-report]"
            exit 1
            ;;
    esac
done

echo "ABN Lookup Automation Test Execution Script"
echo "============================================="

# Set environment variables
export HEADLESS="$HEADLESS"
export SLOW_MOTION="$SLOW_MOTION"
export BROWSER_TYPE="$BROWSER"

echo "Configuration:"
echo "  - Test Category: $TEST_CATEGORY"
echo "  - Headless Mode: $HEADLESS"
echo "  - Slow Motion: $SLOW_MOTION ms"
echo "  - Browser: $BROWSER"
echo ""

# Check if solution exists
if [ ! -f "ABNLookupAutomation.sln" ]; then
    echo "Error: ABNLookupAutomation.sln not found in current directory"
    echo "Please run this script from the root directory of the project"
    exit 1
fi

# Restore packages
echo "Restoring NuGet packages..."
dotnet restore ABNLookupAutomation.sln
if [ $? -ne 0 ]; then
    echo "Failed to restore packages"
    exit 1
fi

# Build solution
echo "Building solution..."
dotnet build ABNLookupAutomation.sln --configuration Release
if [ $? -ne 0 ]; then
    echo "Build failed"
    exit 1
fi

# Install Playwright browsers
echo "Installing Playwright browsers..."
PLAYWRIGHT_PATH="ABNLookupAutomation/bin/Release/net7.0/playwright.sh"
if [ -f "$PLAYWRIGHT_PATH" ]; then
    chmod +x "$PLAYWRIGHT_PATH"
    "$PLAYWRIGHT_PATH" install
else
    echo "Installing Playwright globally..."
    dotnet tool install --global Microsoft.Playwright.CLI
    playwright install
fi

# Create directories for reports and screenshots
mkdir -p "ABNLookupAutomation/Reports"
mkdir -p "ABNLookupAutomation/Screenshots"

# Prepare test filter
TEST_FILTER=""
case "$TEST_CATEGORY" in
    "smoke")
        TEST_FILTER="--filter TestCategory=smoke"
        ;;
    "positive")
        TEST_FILTER="--filter TestCategory=positive"
        ;;
    "negative")
        TEST_FILTER="--filter TestCategory=negative"
        ;;
    "ui")
        TEST_FILTER="--filter TestCategory=ui"
        ;;
    "boundary")
        TEST_FILTER="--filter TestCategory=boundary"
        ;;
    "accessibility")
        TEST_FILTER="--filter TestCategory=accessibility"
        ;;
    "performance")
        TEST_FILTER="--filter TestCategory=performance"
        ;;
    "all")
        TEST_FILTER=""
        ;;
    *)
        echo "Unknown test category: $TEST_CATEGORY"
        echo "Valid categories: smoke, positive, negative, ui, boundary, accessibility, performance, all"
        exit 1
        ;;
esac

# Run tests
echo "Running tests..."
TEST_COMMAND="dotnet test ABNLookupAutomation.sln --configuration Release --logger \"console;verbosity=normal\" --logger \"trx;LogFileName=TestResults.trx\" $TEST_FILTER"

echo "Executing: $TEST_COMMAND"
eval $TEST_COMMAND

TEST_EXIT_CODE=$?

# Display results
echo ""
echo "Test Execution Completed"
echo "========================"

if [ $TEST_EXIT_CODE -eq 0 ]; then
    echo "All tests passed successfully!"
else
    echo "Some tests failed. Exit code: $TEST_EXIT_CODE"
fi

# Display report locations
echo ""
echo "Generated Artifacts:"
echo "  - Test Results: ABNLookupAutomation/TestResults/"
echo "  - HTML Reports: ABNLookupAutomation/Reports/"
echo "  - Screenshots: ABNLookupAutomation/Screenshots/"

# Open report if requested (Linux with xdg-open, macOS with open)
if [ "$GENERATE_REPORT" = "true" ]; then
    LATEST_REPORT=$(find ABNLookupAutomation/Reports -name "*.html" -type f -exec ls -lt {} + | head -n 1 | awk '{print $NF}')
    if [ -n "$LATEST_REPORT" ] && [ -f "$LATEST_REPORT" ]; then
        echo ""
        echo "Opening test report: $(basename "$LATEST_REPORT")"
        if command -v xdg-open > /dev/null; then
            xdg-open "$LATEST_REPORT"
        elif command -v open > /dev/null; then
            open "$LATEST_REPORT"
        else
            echo "Please open the report manually: $LATEST_REPORT"
        fi
    fi
fi

echo ""
echo "Script execution completed."

exit $TEST_EXIT_CODE