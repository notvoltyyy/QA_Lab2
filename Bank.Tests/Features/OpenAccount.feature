Feature: Open Account

As a bank manager
I want to open a new account for a customer
So that the customer can start banking

@mytag
Scenario: Open a new account for a customer
    Given I am on the bank manager login page
    When I log in as a bank manager
    And I navigate to the "Open Account" page
    And I select the customer "Hermoine Granger"
    And I select the currency "Pound"
    And I click the "Process" button
    Then I should see a success message containing "Account created successfully"
