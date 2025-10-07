Feature: ABN Lookup Website Navigation and UI
    As a user of the ABN Lookup website
    I want to navigate through different sections of the website
    So that I can access all available features and information

@smoke @ui
Scenario: Homepage elements verification
    Given I am on the ABN Lookup homepage
    Then I should see the main search form
    And I should see the search input field
    And I should see the search button
    And I should see navigation menu items
    And I should see the Australian Government branding

@ui
Scenario: Search form toggle between name and ABN search
    Given I am on the ABN Lookup homepage
    When I select "Search by ABN" option
    Then the search form should switch to ABN search mode
    And the input field should be optimized for ABN entry
    When I select "Search by name" option
    Then the search form should switch to name search mode
    And the input field should be optimized for name entry

@ui
Scenario: Responsive design verification
    Given I am on the ABN Lookup homepage
    When I resize the browser window to mobile size
    Then the page layout should adapt to mobile view
    And all elements should remain accessible
    And the search functionality should work correctly

@accessibility
Scenario: Keyboard navigation support
    Given I am on the ABN Lookup homepage
    When I navigate using only the keyboard
    Then I should be able to reach all interactive elements
    And the tab order should be logical
    And I should be able to perform search using keyboard only

@ui
Scenario: Search suggestions and autocomplete
    Given I am on the ABN Lookup homepage
    When I start typing a business name in the search field
    Then search suggestions should appear if available
    And I should be able to select from suggestions
    And the selected suggestion should populate the search field

@performance
Scenario: Page load time verification
    When I navigate to the ABN Lookup homepage
    Then the page should load within acceptable time limits
    And all critical elements should be visible
    And the search functionality should be immediately available

@ui @negative
Scenario: Error handling for network issues
    Given I am on the ABN Lookup homepage
    When network connectivity is simulated to be poor
    And I perform a search
    Then appropriate error messages should be displayed
    And the user should be informed about the connection issue
    And retry options should be available