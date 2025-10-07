using Microsoft.Playwright;

namespace ABNLookupAutomation.PageObjects
{
    public class BasePage
    {
        protected readonly IPage _page;

        public BasePage(IPage page)
        {
            _page = page;
        }

        public async Task<string> GetPageTitle()
        {
            return await _page.TitleAsync();
        }

        public string GetCurrentUrl()
        {
            return _page.Url;
        }

        public async Task WaitForPageLoad()
        {
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task TakeScreenshot(string fileName)
        {
            var screenshotsPath = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots");
            Directory.CreateDirectory(screenshotsPath);
            
            var filePath = Path.Combine(screenshotsPath, $"{fileName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
            await _page.ScreenshotAsync(new PageScreenshotOptions { Path = filePath, FullPage = true });
        }

        public async Task WaitForElement(string selector, int timeoutMs = 30000)
        {
            await _page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions 
            { 
                Timeout = timeoutMs 
            });
        }

        public async Task WaitForElementToBeVisible(string selector, int timeoutMs = 30000)
        {
            await _page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions 
            { 
                State = WaitForSelectorState.Visible,
                Timeout = timeoutMs 
            });
        }

        public async Task ScrollToElement(string selector)
        {
            await _page.Locator(selector).ScrollIntoViewIfNeededAsync();
        }

        public async Task<bool> IsElementVisible(string selector)
        {
            try
            {
                return await _page.Locator(selector).IsVisibleAsync();
            }
            catch
            {
                return false;
            }
        }

        public async Task<string> GetElementText(string selector)
        {
            return await _page.Locator(selector).TextContentAsync() ?? string.Empty;
        }

        public async Task<int> GetElementCount(string selector)
        {
            return await _page.Locator(selector).CountAsync();
        }
    }
}