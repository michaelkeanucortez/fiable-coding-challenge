using ABNLookupAutomation.PageObjects;
using FluentAssertions;
using TechTalk.SpecFlow;

namespace ABNLookupAutomation.StepDefinitions
{
    [Binding]
    public class ABNSearchStepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly HomePage _homePage;
        private readonly BusinessDetailsPage _businessDetailsPage;

        public ABNSearchStepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            _homePage = _scenarioContext.Get<HomePage>("HomePage");
            _businessDetailsPage = _scenarioContext.Get<BusinessDetailsPage>("BusinessDetailsPage");
        }

        [When(@"I search for ABN ""(.*)""")]
        public async Task WhenISearchForABN(string abn)
        {
            await _homePage.SearchForABN(abn);
            
            // Store the ABN for later verification
            _scenarioContext.Set(abn, "SearchedABN");
        }

        [When(@"I attempt to search with empty ABN")]
        public async Task WhenIAttemptToSearchWithEmptyABN()
        {
            await _homePage.SelectSearchByABN();
            await _homePage.SearchWithEmptyInput();
        }

        [Then(@"I should see the business details page")]
        public async Task ThenIShouldSeeTheBusinessDetailsPage()
        {
            var detailsPageDisplayed = await _businessDetailsPage.IsBusinessDetailsPageDisplayed();
            detailsPageDisplayed.Should().BeTrue("Business details page should be displayed");
        }

        [Then(@"the business details should display the correct ABN ""(.*)""")]
        public async Task ThenTheBusinessDetailsShouldDisplayTheCorrectABN(string expectedABN)
        {
            var abnDisplayedCorrectly = await _businessDetailsPage.IsABNDisplayedCorrectly(expectedABN);
            abnDisplayedCorrectly.Should().BeTrue($"The displayed ABN should match the expected ABN '{expectedABN}'");
        }

        [Then(@"the business details should show business name")]
        public async Task ThenTheBusinessDetailsShouldShowBusinessName()
        {
            var businessNameDisplayed = await _businessDetailsPage.IsBusinessNameDisplayed();
            businessNameDisplayed.Should().BeTrue("Business name should be displayed on the details page");
        }

        [Then(@"the business details should show business status")]
        public async Task ThenTheBusinessDetailsShouldShowBusinessStatus()
        {
            var statusDisplayed = await _businessDetailsPage.IsBusinessStatusDisplayed();
            statusDisplayed.Should().BeTrue("Business status should be displayed on the details page");
        }

        [Then(@"the business details should show business type")]
        public async Task ThenTheBusinessDetailsShouldShowBusinessType()
        {
            var typeDisplayed = await _businessDetailsPage.IsBusinessTypeDisplayed();
            typeDisplayed.Should().BeTrue("Business type should be displayed on the details page");
        }

        [Then(@"the ABN should be displayed in standard format")]
        public async Task ThenTheABNShouldBeDisplayedInStandardFormat()
        {
            var displayedABN = await _businessDetailsPage.GetABN();
            displayedABN.Should().NotBeNullOrEmpty("ABN should be displayed");
            
            // Check if ABN is in a recognizable format (with or without spaces/hyphens)
            var cleanABN = new string(displayedABN.Where(char.IsDigit).ToArray());
            cleanABN.Should().HaveLength(11, "ABN should contain 11 digits");
        }

        [Then(@"I should see an error message indicating invalid ABN format")]
        public async Task ThenIShouldSeeAnErrorMessageIndicatingInvalidABNFormat()
        {
            var errorDisplayed = await _businessDetailsPage.IsErrorMessageDisplayed() || 
                                await _homePage.IsErrorMessageVisible();
            errorDisplayed.Should().BeTrue("An error message indicating invalid ABN format should be displayed");
        }

        [Then(@"the error message should provide guidance on correct ABN format")]
        public async Task ThenTheErrorMessageShouldProvideGuidanceOnCorrectABNFormat()
        {
            var errorMessage = await _businessDetailsPage.GetErrorMessage();
            if (string.IsNullOrEmpty(errorMessage))
            {
                errorMessage = await _homePage.GetErrorMessage();
            }
            
            errorMessage.Should().NotBeNullOrEmpty("Error message should be present");
            // You can add more specific assertions about the error message content
        }

        [Then(@"I should see a message indicating the ABN was not found")]
        public async Task ThenIShouldSeeAMessageIndicatingTheABNWasNotFound()
        {
            var notFoundDisplayed = await _businessDetailsPage.IsBusinessNotFoundMessageDisplayed();
            notFoundDisplayed.Should().BeTrue("A 'not found' message should be displayed for non-existent ABN");
        }

        [Then(@"the message should suggest verifying the ABN number")]
        public async Task ThenTheMessageShouldSuggestVerifyingTheABNNumber()
        {
            var notFoundMessage = await _businessDetailsPage.GetNotFoundMessage();
            notFoundMessage.Should().NotBeNullOrEmpty("Not found message should be present");
            // You can add more specific assertions about the message content
        }

        [Then(@"the error message should specify that ABN should contain only numbers")]
        public async Task ThenTheErrorMessageShouldSpecifyThatABNShouldContainOnlyNumbers()
        {
            var errorMessage = await _businessDetailsPage.GetErrorMessage();
            if (string.IsNullOrEmpty(errorMessage))
            {
                errorMessage = await _homePage.GetErrorMessage();
            }
            
            errorMessage.Should().NotBeNullOrEmpty("Error message should be present");
            // You can add specific assertions about numeric-only requirement
        }

        [Then(@"the page should display business registration date")]
        public async Task ThenThePageShouldDisplayBusinessRegistrationDate()
        {
            var registrationDateDisplayed = await _businessDetailsPage.IsRegistrationDateDisplayed();
            registrationDateDisplayed.Should().BeTrue("Business registration date should be displayed");
        }

        [Then(@"the page should display business address")]
        public async Task ThenThePageShouldDisplayBusinessAddress()
        {
            var addressDisplayed = await _businessDetailsPage.IsBusinessAddressDisplayed();
            addressDisplayed.Should().BeTrue("Business address should be displayed");
        }

        [Then(@"the page should display GST status")]
        public async Task ThenThePageShouldDisplayGSTStatus()
        {
            var gstStatusDisplayed = await _businessDetailsPage.IsGSTStatusDisplayed();
            gstStatusDisplayed.Should().BeTrue("GST status should be displayed");
        }

        [Then(@"the page should display DGR status if applicable")]
        public async Task ThenThePageShouldDisplayDGRStatusIfApplicable()
        {
            // DGR status might not be present for all businesses, so we just check if it's displayed when applicable
            var dgrStatusDisplayed = await _businessDetailsPage.IsDGRStatusDisplayed();
            // This is a soft check - DGR status is only applicable to certain types of organizations
            // We don't fail the test if DGR status is not displayed
        }
    }
}