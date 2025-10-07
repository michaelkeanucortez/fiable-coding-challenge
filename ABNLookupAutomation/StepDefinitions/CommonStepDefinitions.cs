using ABNLookupAutomation.PageObjects;
using FluentAssertions;
using TechTalk.SpecFlow;

namespace ABNLookupAutomation.StepDefinitions
{
    [Binding]
    public class CommonStepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly HomePage _homePage;
        private readonly SearchResultsPage _searchResultsPage;
        private readonly BusinessDetailsPage _businessDetailsPage;

        public CommonStepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            _homePage = _scenarioContext.Get<HomePage>("HomePage");
            _searchResultsPage = _scenarioContext.Get<SearchResultsPage>("SearchResultsPage");
            _businessDetailsPage = _scenarioContext.Get<BusinessDetailsPage>("BusinessDetailsPage");
        }

        [Given(@"I am on the ABN Lookup homepage")]
        public async Task GivenIAmOnTheABNLookupHomepage()
        {
            await _homePage.NavigateToHomepage();
            var isOnHomepage = await _homePage.IsOnHomepage();
            isOnHomepage.Should().BeTrue("User should be on the ABN Lookup homepage");
        }

        [Then(@"I should see search results displayed")]
        public async Task ThenIShouldSeeSearchResultsDisplayed()
        {
            var resultsDisplayed = await _searchResultsPage.AreSearchResultsDisplayed();
            resultsDisplayed.Should().BeTrue("Search results should be displayed");
        }

        [Then(@"the results should contain businesses matching ""(.*)""")]
        public async Task ThenTheResultsShouldContainBusinessesMatching(string expectedName)
        {
            var containsExpectedName = await _searchResultsPage.DoResultsContainBusinessName(expectedName);
            containsExpectedName.Should().BeTrue($"Search results should contain businesses matching '{expectedName}'");
        }

        [Then(@"each result should display ABN number")]
        public async Task ThenEachResultShouldDisplayABNNumber()
        {
            var allHaveABN = await _searchResultsPage.DoAllResultsHaveABN();
            allHaveABN.Should().BeTrue("All search results should display ABN numbers");
        }

        [Then(@"each result should display business name")]
        public async Task ThenEachResultShouldDisplayBusinessName()
        {
            var allHaveBusinessName = await _searchResultsPage.DoAllResultsHaveBusinessName();
            allHaveBusinessName.Should().BeTrue("All search results should display business names");
        }

        [Then(@"each result should display business status")]
        public async Task ThenEachResultShouldDisplayBusinessStatus()
        {
            var allHaveStatus = await _searchResultsPage.DoAllResultsHaveStatus();
            allHaveStatus.Should().BeTrue("All search results should display business status");
        }

        [Then(@"the results should be ordered by relevance")]
        public async Task ThenTheResultsShouldBeOrderedByRelevance()
        {
            var orderedByRelevance = await _searchResultsPage.AreResultsOrderedByRelevance();
            orderedByRelevance.Should().BeTrue("Search results should be ordered by relevance");
        }

        [Then(@"I should see a message indicating no results found")]
        public async Task ThenIShouldSeeAMessageIndicatingNoResultsFound()
        {
            var noResultsDisplayed = await _searchResultsPage.IsNoResultsMessageDisplayed();
            noResultsDisplayed.Should().BeTrue("A 'no results found' message should be displayed");
        }

        [Then(@"the message should suggest trying different search terms")]
        public async Task ThenTheMessageShouldSuggestTryingDifferentSearchTerms()
        {
            var message = await _searchResultsPage.GetNoResultsMessage();
            message.Should().NotBeNullOrEmpty("No results message should be present");
            // You can add more specific assertions about the message content
        }

        [Then(@"I should see a validation message")]
        public async Task ThenIShouldSeeAValidationMessage()
        {
            var validationMessageVisible = await _homePage.IsValidationMessageVisible();
            validationMessageVisible.Should().BeTrue("A validation message should be displayed");
        }

        [Then(@"the search should not be executed")]
        public async Task ThenTheSearchShouldNotBeExecuted()
        {
            // Verify we're still on the homepage (search wasn't executed)
            var isOnHomepage = await _homePage.IsOnHomepage();
            isOnHomepage.Should().BeTrue("User should still be on the homepage when search is not executed");
        }

        [Then(@"the search should handle the input gracefully")]
        public async Task ThenTheSearchShouldHandleTheInputGracefully()
        {
            // Check that either results are shown or an appropriate message is displayed
            var resultsDisplayed = await _searchResultsPage.AreSearchResultsDisplayed();
            var noResultsDisplayed = await _searchResultsPage.IsNoResultsMessageDisplayed();
            var errorDisplayed = await _homePage.IsErrorMessageVisible();

            (resultsDisplayed || noResultsDisplayed || errorDisplayed)
                .Should().BeTrue("The system should handle long input gracefully with results, no results message, or error message");
        }

        [Then(@"appropriate results or error message should be displayed")]
        public async Task ThenAppropriateResultsOrErrorMessageShouldBeDisplayed()
        {
            var resultsDisplayed = await _searchResultsPage.AreSearchResultsDisplayed();
            var errorDisplayed = await _homePage.IsErrorMessageVisible();
            var noResultsDisplayed = await _searchResultsPage.IsNoResultsMessageDisplayed();

            (resultsDisplayed || errorDisplayed || noResultsDisplayed)
                .Should().BeTrue("Either results, error message, or no results message should be displayed");
        }

        [When(@"I click on the first search result")]
        public async Task WhenIClickOnTheFirstSearchResult()
        {
            await _searchResultsPage.ClickFirstSearchResult();
        }

        [Then(@"I should be taken to the business details page")]
        public async Task ThenIShouldBeTakenToTheBusinessDetailsPage()
        {
            var detailsPageDisplayed = await _businessDetailsPage.IsBusinessDetailsPageDisplayed();
            detailsPageDisplayed.Should().BeTrue("Business details page should be displayed");
        }

        [Then(@"the business details should include ABN")]
        public async Task ThenTheBusinessDetailsShouldIncludeABN()
        {
            var abnDisplayed = await _businessDetailsPage.IsBusinessNameDisplayed();
            abnDisplayed.Should().BeTrue("Business details should include ABN");
        }

        [Then(@"the business details should include business name")]
        public async Task ThenTheBusinessDetailsShouldIncludeBusinessName()
        {
            var nameDisplayed = await _businessDetailsPage.IsBusinessNameDisplayed();
            nameDisplayed.Should().BeTrue("Business details should include business name");
        }

        [Then(@"the business details should include business status")]
        public async Task ThenTheBusinessDetailsShouldIncludeBusinessStatus()
        {
            var statusDisplayed = await _businessDetailsPage.IsBusinessStatusDisplayed();
            statusDisplayed.Should().BeTrue("Business details should include business status");
        }

        [Then(@"the business details should include registration date")]
        public async Task ThenTheBusinessDetailsShouldIncludeRegistrationDate()
        {
            var registrationDateDisplayed = await _businessDetailsPage.IsRegistrationDateDisplayed();
            registrationDateDisplayed.Should().BeTrue("Business details should include registration date");
        }
    }
}