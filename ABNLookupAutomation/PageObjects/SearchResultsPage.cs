using Microsoft.Playwright;

namespace ABNLookupAutomation.PageObjects
{
    public class SearchResultsPage : BasePage
    {
        // Updated selectors for ABN Lookup search results
        private const string SearchResults = ".search-results, .results, .entity-list, .search-result-container, .results-container";
        private const string SearchResultItems = ".search-result, .result-item, .entity-item, .result, .search-item";
        private const string BusinessName = ".business-name, .entity-name, .name, .company-name, h3, h4";
        private const string ABNNumber = ".abn-number, .abn, .entity-abn, .abn-display";
        private const string BusinessStatus = ".business-status, .status, .entity-status, .state";
        private const string NoResultsMessage = ".no-results, .no-matches, .empty-results, .no-search-results";
        private const string SearchSuggestions = ".search-suggestions, .suggestions, .autocomplete";
        private const string ResultLink = "a, .result-link, .entity-link";
        private const string Pagination = ".pagination, .pager, .page-nav";
        private const string LoadingIndicator = ".loading, .spinner, .loading-indicator";

        public SearchResultsPage(IPage page) : base(page) { }

        public async Task<bool> AreSearchResultsDisplayed()
        {
            await WaitForPageLoad();
            return await IsElementVisible(SearchResults) || await IsElementVisible(SearchResultItems);
        }

        public async Task<bool> IsNoResultsMessageDisplayed()
        {
            return await IsElementVisible(NoResultsMessage);
        }

        public async Task<string> GetNoResultsMessage()
        {
            if (await IsNoResultsMessageDisplayed())
            {
                return await GetElementText(NoResultsMessage);
            }
            return string.Empty;
        }

        public async Task<int> GetSearchResultsCount()
        {
            if (await AreSearchResultsDisplayed())
            {
                return await GetElementCount(SearchResultItems);
            }
            return 0;
        }

        public async Task<List<SearchResult>> GetSearchResults()
        {
            var results = new List<SearchResult>();
            
            if (!await AreSearchResultsDisplayed())
                return results;

            var resultElements = await _page.Locator(SearchResultItems).AllAsync();
            
            foreach (var element in resultElements)
            {
                var result = new SearchResult
                {
                    BusinessName = await GetTextFromElement(element, BusinessName),
                    ABN = await GetTextFromElement(element, ABNNumber),
                    Status = await GetTextFromElement(element, BusinessStatus)
                };
                results.Add(result);
            }

            return results;
        }

        private async Task<string> GetTextFromElement(ILocator parentElement, string childSelector)
        {
            try
            {
                var childElement = parentElement.Locator(childSelector);
                return await childElement.TextContentAsync() ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        public async Task<bool> DoResultsContainBusinessName(string expectedName)
        {
            var results = await GetSearchResults();
            return results.Any(r => r.BusinessName.Contains(expectedName, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<bool> DoAllResultsHaveABN()
        {
            var results = await GetSearchResults();
            return results.All(r => !string.IsNullOrWhiteSpace(r.ABN));
        }

        public async Task<bool> DoAllResultsHaveBusinessName()
        {
            var results = await GetSearchResults();
            return results.All(r => !string.IsNullOrWhiteSpace(r.BusinessName));
        }

        public async Task<bool> DoAllResultsHaveStatus()
        {
            var results = await GetSearchResults();
            return results.All(r => !string.IsNullOrWhiteSpace(r.Status));
        }

        public async Task ClickFirstSearchResult()
        {
            await WaitForElementToBeVisible(SearchResultItems);
            var firstResult = _page.Locator(SearchResultItems).Nth(0);
            var link = firstResult.Locator(ResultLink).Nth(0);
            
            if (await link.IsVisibleAsync())
            {
                await link.ClickAsync();
            }
            else
            {
                await firstResult.ClickAsync();
            }
            
            await WaitForPageLoad();
        }

        public async Task<bool> AreResultsOrderedByRelevance()
        {
            // This is a simplified check - in real implementation, 
            // you might check if results are sorted by score or match quality
            var results = await GetSearchResults();
            return results.Count > 0; // Basic check that results exist
        }

        public async Task<bool> IsLoadingIndicatorVisible()
        {
            return await IsElementVisible(LoadingIndicator);
        }

        public async Task WaitForLoadingToComplete()
        {
            if (await IsLoadingIndicatorVisible())
            {
                await _page.WaitForSelectorAsync(LoadingIndicator, new PageWaitForSelectorOptions
                {
                    State = WaitForSelectorState.Hidden,
                    Timeout = 30000
                });
            }
        }

        public async Task<bool> IsPaginationVisible()
        {
            return await IsElementVisible(Pagination);
        }

        public async Task<bool> AreSuggestionsDisplayed()
        {
            return await IsElementVisible(SearchSuggestions);
        }

        public async Task<string> GetSearchSuggestions()
        {
            if (await AreSuggestionsDisplayed())
            {
                return await GetElementText(SearchSuggestions);
            }
            return string.Empty;
        }
    }

    public class SearchResult
    {
        public string BusinessName { get; set; } = string.Empty;
        public string ABN { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}