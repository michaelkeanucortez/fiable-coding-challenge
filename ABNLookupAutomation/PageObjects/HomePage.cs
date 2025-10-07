using Microsoft.Playwright;

namespace ABNLookupAutomation.PageObjects
{
    public class HomePage : BasePage
    {
        // Updated selectors based on actual ABN Lookup website
        private const string SearchInput = "#SearchText, input[id*='SearchText'], input[name*='search'], .search-input";
        private const string SearchButton = "button[type='submit'], input[type='submit'], .search-button, .btn-search";
        private const string SearchTypeRadioName = "input[type='radio'][value*='name'], #SearchType_Name";
        private const string SearchTypeRadioABN = "input[type='radio'][value*='abn'], #SearchType_ABN";
        private const string NavigationMenu = "nav, .navigation, .nav, .menu";
        private const string GovernmentBranding = ".gov-branding, .australian-government, .govt-brand, .brand";
        private const string SearchForm = "form, .search-form, .form";
        private const string ErrorMessage = ".error, .alert-error, .validation-error, .field-validation-error";
        private const string ValidationMessage = ".validation-message, .field-validation-error, .error-message";

        public HomePage(IPage page) : base(page) { }

        public async Task NavigateToHomepage()
        {
            await _page.GotoAsync("https://abr.business.gov.au/");
            await WaitForPageLoad();
        }

        public async Task<bool> IsOnHomepage()
        {
            await WaitForPageLoad();
            var title = await GetPageTitle();
            var url = GetCurrentUrl();
            
            return title.Contains("ABN Lookup", StringComparison.OrdinalIgnoreCase) ||
                   url.Contains("abr.business.gov.au", StringComparison.OrdinalIgnoreCase);
        }

        public async Task<bool> IsSearchFormVisible()
        {
            return await IsElementVisible(SearchForm);
        }

        public async Task<bool> IsSearchInputVisible()
        {
            // Try multiple common selectors for search input
            var selectors = new[]
            {
                "#SearchText",
                "input[id*='SearchText']",
                "input[name*='search']",
                "input[type='text']",
                ".search-input",
                "input[placeholder*='search']",
                "input[placeholder*='ABN']",
                "input[placeholder*='name']"
            };

            foreach (var selector in selectors)
            {
                if (await IsElementVisible(selector))
                {
                    return true;
                }
            }
            return false;
        }

        public async Task<bool> IsSearchButtonVisible()
        {
            // Try multiple common selectors for search button
            var selectors = new[]
            {
                "button[type='submit']",
                "input[type='submit']",
                ".search-button",
                ".btn-search",
                "button:has-text('Search')",
                "input[value*='Search']",
                ".btn:has-text('Search')"
            };

            foreach (var selector in selectors)
            {
                if (await IsElementVisible(selector))
                {
                    return true;
                }
            }
            return false;
        }

        public async Task<bool> IsNavigationMenuVisible()
        {
            return await IsElementVisible(NavigationMenu);
        }

        public async Task<bool> IsGovernmentBrandingVisible()
        {
            return await IsElementVisible(GovernmentBranding);
        }

        public async Task SelectSearchByName()
        {
            if (await IsElementVisible(SearchTypeRadioName))
            {
                await _page.Locator(SearchTypeRadioName).CheckAsync();
            }
        }

        public async Task SelectSearchByABN()
        {
            if (await IsElementVisible(SearchTypeRadioABN))
            {
                await _page.Locator(SearchTypeRadioABN).CheckAsync();
            }
        }

        public async Task EnterSearchText(string searchText)
        {
            // Try multiple selectors to find the search input
            var selectors = new[]
            {
                "#SearchText",
                "input[id*='SearchText']",
                "input[name*='search']",
                "input[type='text']",
                ".search-input",
                "input[placeholder*='search']",
                "input[placeholder*='ABN']",
                "input[placeholder*='name']"
            };

            foreach (var selector in selectors)
            {
                if (await IsElementVisible(selector))
                {
                    await _page.Locator(selector).ClearAsync();
                    await _page.Locator(selector).FillAsync(searchText);
                    return;
                }
            }
            
            throw new InvalidOperationException("Could not find search input field on the page");
        }

        public async Task ClickSearchButton()
        {
            // Try multiple selectors to find the search button
            var selectors = new[]
            {
                "button[type='submit']",
                "input[type='submit']",
                ".search-button",
                ".btn-search",
                "button:has-text('Search')",
                "input[value*='Search']",
                ".btn:has-text('Search')"
            };

            foreach (var selector in selectors)
            {
                if (await IsElementVisible(selector))
                {
                    await _page.Locator(selector).ClickAsync();
                    return;
                }
            }
            
            throw new InvalidOperationException("Could not find search button on the page");
        }

        public async Task SearchForBusinessName(string businessName)
        {
            await SelectSearchByName();
            await EnterSearchText(businessName);
            await ClickSearchButton();
            await WaitForPageLoad();
        }

        public async Task SearchForABN(string abn)
        {
            await SelectSearchByABN();
            await EnterSearchText(abn);
            await ClickSearchButton();
            await WaitForPageLoad();
        }

        public async Task SearchWithEmptyInput()
        {
            await WaitForElementToBeVisible(SearchInput);
            await _page.Locator(SearchInput).ClearAsync();
            await ClickSearchButton();
        }

        public async Task<bool> IsErrorMessageVisible()
        {
            return await IsElementVisible(ErrorMessage);
        }

        public async Task<bool> IsValidationMessageVisible()
        {
            return await IsElementVisible(ValidationMessage);
        }

        public async Task<string> GetErrorMessage()
        {
            if (await IsErrorMessageVisible())
            {
                return await GetElementText(ErrorMessage);
            }
            return string.Empty;
        }

        public async Task<string> GetValidationMessage()
        {
            if (await IsValidationMessageVisible())
            {
                return await GetElementText(ValidationMessage);
            }
            return string.Empty;
        }

        public async Task TypeInSearchField(string text)
        {
            await WaitForElementToBeVisible(SearchInput);
            await _page.Locator(SearchInput).FillAsync(text);
        }

        public async Task<bool> AreSuggestionsVisible()
        {
            const string suggestionsSelector = ".suggestions, .autocomplete, .dropdown-menu";
            return await IsElementVisible(suggestionsSelector);
        }

        public async Task ResizeBrowserWindow(int width, int height)
        {
            await _page.SetViewportSizeAsync(width, height);
        }

        public async Task SimulateSlowNetwork()
        {
            await _page.RouteAsync("**/*", async route =>
            {
                await Task.Delay(2000); // Simulate slow network
                await route.ContinueAsync();
            });
        }
    }
}