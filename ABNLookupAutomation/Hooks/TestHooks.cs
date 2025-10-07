using ABNLookupAutomation.PageObjects;
using ABNLookupAutomation.Utilities;
using Microsoft.Playwright;
using TechTalk.SpecFlow;

namespace ABNLookupAutomation.Hooks
{
    [Binding]
    public class TestHooks
    {
        private static IPlaywright? _playwright;
        private static IBrowser? _browser;
        private IPage? _page;
        private readonly ScenarioContext _scenarioContext;

        public TestHooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [BeforeTestRun]
        public static async Task BeforeTestRun()
        {
            // Install Playwright browsers if needed
            var exitCode = Microsoft.Playwright.Program.Main(new[] { "install" });
            if (exitCode != 0)
            {
                throw new Exception($"Playwright browser installation failed with exit code {exitCode}");
            }

            _playwright = await Playwright.CreateAsync();
            
            // Configure browser launch options
            var launchOptions = new BrowserTypeLaunchOptions
            {
                Headless = TestConfiguration.IsHeadless,
                SlowMo = TestConfiguration.SlowMotion,
                Timeout = TestConfiguration.BrowserTimeout
            };

            _browser = await _playwright.Chromium.LaunchAsync(launchOptions);
        }

        [BeforeScenario]
        public async Task BeforeScenario()
        {
            if (_browser == null)
                throw new InvalidOperationException("Browser is not initialized");

            // Create a new page for each scenario
            _page = await _browser.NewPageAsync(new BrowserNewPageOptions
            {
                ViewportSize = new ViewportSize
                {
                    Width = TestConfiguration.ViewportWidth,
                    Height = TestConfiguration.ViewportHeight
                }
            });

            // Set default timeout
            _page.SetDefaultTimeout(TestConfiguration.DefaultTimeout);

            // Initialize page objects and store them in scenario context
            var homePage = new HomePage(_page);
            var searchResultsPage = new SearchResultsPage(_page);
            var businessDetailsPage = new BusinessDetailsPage(_page);

            _scenarioContext.Set(homePage, "HomePage");
            _scenarioContext.Set(searchResultsPage, "SearchResultsPage");
            _scenarioContext.Set(businessDetailsPage, "BusinessDetailsPage");
            _scenarioContext.Set(_page, "Page");

            // Initialize reporting
            ReportManager.StartTest(_scenarioContext.ScenarioInfo.Title);
        }

        [AfterScenario]
        public async Task AfterScenario()
        {
            try
            {
                if (_page != null)
                {
                    // Take screenshot for failed scenarios
                    if (_scenarioContext.TestError != null)
                    {
                        var screenshotPath = await TakeScreenshot("Failed_" + _scenarioContext.ScenarioInfo.Title);
                        ReportManager.AddScreenshot(screenshotPath);
                        ReportManager.LogFail($"Scenario failed: {_scenarioContext.TestError.Message}");
                    }
                    else
                    {
                        ReportManager.LogPass("Scenario passed successfully");
                    }

                    await _page.CloseAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AfterScenario: {ex.Message}");
            }
            finally
            {
                ReportManager.EndTest();
            }
        }

        [AfterTestRun]
        public static async Task AfterTestRun()
        {
            try
            {
                if (_browser != null)
                {
                    await _browser.CloseAsync();
                }

                _playwright?.Dispose();
                ReportManager.FlushReports();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AfterTestRun: {ex.Message}");
            }
        }

        private async Task<string> TakeScreenshot(string testName)
        {
            if (_page == null) return string.Empty;

            try
            {
                var screenshotsDir = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots");
                Directory.CreateDirectory(screenshotsDir);

                var fileName = $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                var filePath = Path.Combine(screenshotsDir, fileName);

                await _page.ScreenshotAsync(new PageScreenshotOptions
                {
                    Path = filePath,
                    FullPage = true
                });

                return filePath;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to take screenshot: {ex.Message}");
                return string.Empty;
            }
        }
    }
}