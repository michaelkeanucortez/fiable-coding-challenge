Feature: ABN Lookup Business Search
    As a user of the ABN Lookup website
    I want to search for businesses by name
    So that I can find their ABN and business details

Background:
    Given I am on the ABN Lookup homepage

@smoke @positive
Scenario: Successful business search by exact company name
    When I search for business name "Microsoft Corporation"
    Then I should see search results displayed
    And the results should contain businesses matching "Microsoft"
    And each result should display ABN number
    And each result should display business name
    And each result should display business status

@positive
Scenario: Search with partial business name
    When I search for business name "Commonwealth Bank"
    Then I should see search results displayed
    And the results should contain businesses matching "Commonwealth Bank"
    And the results should be ordered by relevance

@positive
Scenario: Case insensitive search
    When I search for business name "WOOLWORTHS"
    Then I should see search results displayed
    And the results should contain businesses with name containing "Woolworths" regardless of case

@negative
Scenario: Search with invalid business name
    When I search for business name "xyz123invalidcompany456"
    Then I should see a message indicating no results found
    And the message should suggest trying different search terms

@negative
Scenario: Search with empty business name
    When I attempt to search with empty business name
    Then I should see a validation message
    And the search should not be executed

@boundary
Scenario: Search with very long business name
    When I search for business name with 200 characters
    Then the search should handle the input gracefully
    And appropriate results or error message should be displayed

@positive
Scenario: Navigate to business details from search results
    When I search for business name "Telstra Corporation"
    And I click on the first search result
    Then I should be taken to the business details page
    And the business details should include ABN
    And the business details should include business name
    And the business details should include business status
    And the business details should include registration date