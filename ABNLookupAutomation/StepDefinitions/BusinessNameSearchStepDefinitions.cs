using ABNLookupAutomation.PageObjects;
using FluentAssertions;
using TechTalk.SpecFlow;

namespace ABNLookupAutomation.StepDefinitions
{
    [Binding]
    public class BusinessNameSearchStepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly HomePage _homePage;
        private readonly SearchResultsPage _searchResultsPage;

        public BusinessNameSearchStepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            _homePage = _scenarioContext.Get<HomePage>("HomePage");
            _searchResultsPage = _scenarioContext.Get<SearchResultsPage>("SearchResultsPage");
        }

        [When(@"I search for business name ""(.*)""")]
        public async Task WhenISearchForBusinessName(string businessName)
        {
            await _homePage.SearchForBusinessName(businessName);
            
            // Store the search term for later verification
            _scenarioContext.Set(businessName, "SearchTerm");
        }

        [When(@"I attempt to search with empty business name")]
        public async Task WhenIAttemptToSearchWithEmptyBusinessName()
        {
            await _homePage.SelectSearchByName();
            await _homePage.SearchWithEmptyInput();
        }

        [When(@"I search for business name with 200 characters")]
        public async Task WhenISearchForBusinessNameWithCharacters()
        {
            var longBusinessName = new string('A', 200);
            await _homePage.SearchForBusinessName(longBusinessName);
            
            _scenarioContext.Set(longBusinessName, "SearchTerm");
        }

        [Then(@"the results should contain businesses with name containing ""(.*)"" regardless of case")]
        public async Task ThenTheResultsShouldContainBusinessesWithNameContainingRegardlessOfCase(string expectedName)
        {
            var results = await _searchResultsPage.GetSearchResults();
            
            var containsExpectedName = results.Any(result => 
                result.BusinessName.Contains(expectedName, StringComparison.OrdinalIgnoreCase));
            
            containsExpectedName.Should().BeTrue(
                $"Search results should contain businesses with name containing '{expectedName}' (case insensitive)");
        }
    }
}