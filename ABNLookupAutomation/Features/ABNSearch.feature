Feature: ABN Lookup ABN Search
    As a user of the ABN Lookup website
    I want to search for businesses by their ABN
    So that I can verify business details and status

Background:
    Given I am on the ABN Lookup homepage

@smoke @positive
Scenario: Successful business search by valid ABN
    When I search for ABN "53004085616"
    Then I should see the business details page
    And the business details should display the correct ABN "53004085616"
    And the business details should show business name
    And the business details should show business status
    And the business details should show business type

@positive
Scenario: Search with ABN containing spaces
    When I search for ABN "53 004 085 616"
    Then I should see the business details page
    And the ABN should be displayed in standard format

@positive
Scenario: Search with ABN in different formats
    When I search for ABN "53-004-085-616"
    Then I should see the business details page
    And the ABN should be displayed in standard format

@negative
Scenario: Search with invalid ABN format
    When I search for ABN "123456789"
    Then I should see an error message indicating invalid ABN format
    And the error message should provide guidance on correct ABN format

@negative
Scenario: Search with non-existent ABN
    When I search for ABN "99999999999"
    Then I should see a message indicating the ABN was not found
    And the message should suggest verifying the ABN number

@negative
Scenario: Search with empty ABN
    When I attempt to search with empty ABN
    Then I should see a validation message
    And the search should not be executed

@boundary
Scenario: Search with ABN containing letters
    When I search for ABN "53ABC085616"
    Then I should see an error message indicating invalid ABN format
    And the error message should specify that ABN should contain only numbers

@positive
Scenario: View detailed business information
    When I search for ABN "53004085616"
    Then I should see the business details page
    And the page should display business registration date
    And the page should display business address
    And the page should display GST status
    And the page should display DGR status if applicable