using ABNLookupAutomation.PageObjects;
using FluentAssertions;
using Microsoft.Playwright;
using NUnit.Framework;

namespace ABNLookupAutomation.Tests
{
    [TestFixture]
    [Category("Setup")]
    public class SetupVerificationTests
    {
        private IPlaywright? _playwright;
        private IBrowser? _browser;
        private IPage? _page;
        private HomePage? _homePage;

        [OneTimeSetUp]
        public async Task OneTimeSetUp()
        {
            // Install browsers programmatically
            var exitCode = Microsoft.Playwright.Program.Main(new[] { "install" });
            if (exitCode != 0)
            {
                Assert.Fail("Failed to install Playwright browsers");
            }

            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false, // Set to true for CI/CD
                SlowMo = 1000 // Remove for faster execution
            });
        }

        [SetUp]
        public async Task SetUp()
        {
            _page = await _browser!.NewPageAsync(new BrowserNewPageOptions
            {
                ViewportSize = new ViewportSize { Width = 1920, Height = 1080 }
            });

            _homePage = new HomePage(_page);
        }

        [Test]
        [Category("Smoke")]
        public async Task VerifyHomepageLoads()
        {
            // Arrange & Act
            await _homePage!.NavigateToHomepage();

            // Assert
            var isOnHomepage = await _homePage.IsOnHomepage();
            isOnHomepage.Should().BeTrue("Should be able to navigate to ABN Lookup homepage");

            var pageTitle = await _homePage.GetPageTitle();
            pageTitle.Should().NotBeNullOrEmpty("Page should have a title");

            Console.WriteLine($"Successfully loaded page: {pageTitle}");
        }

        [Test]
        [Category("Smoke")]
        public async Task VerifyPageElements()
        {
            // Arrange
            await _homePage!.NavigateToHomepage();

            // Act & Assert
            var searchFormVisible = await _homePage.IsSearchFormVisible();
            searchFormVisible.Should().BeTrue("Search form should be visible");

            var searchInputVisible = await _homePage.IsSearchInputVisible();
            searchInputVisible.Should().BeTrue("Search input should be visible");

            var searchButtonVisible = await _homePage.IsSearchButtonVisible();
            searchButtonVisible.Should().BeTrue("Search button should be visible");

            Console.WriteLine("All essential page elements are present and visible");
        }

        [Test]
        [Category("Positive")]
        public async Task PerformBasicSearch()
        {
            // Arrange
            await _homePage!.NavigateToHomepage();

            // Act
            await _homePage.SearchForBusinessName("Microsoft");

            // Basic verification that we can interact with the page
            var currentUrl = _homePage.GetCurrentUrl();
            currentUrl.Should().NotBeNullOrEmpty("Should have a URL after search");

            Console.WriteLine($"Search executed successfully. Current URL: {currentUrl}");
        }

        [TearDown]
        public async Task TearDown()
        {
            if (_page != null)
            {
                await _page.CloseAsync();
            }
        }

        [OneTimeTearDown]
        public async Task OneTimeTearDown()
        {
            if (_browser != null)
            {
                await _browser.CloseAsync();
            }

            _playwright?.Dispose();
        }
    }
}