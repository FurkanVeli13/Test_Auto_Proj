Feature: Login Functionality
  As a user of the system
  I want to be able to login with valid and invalid credentials
  So that I can access my account securely

  Scenario: Successful login with valid credentials
    Given I navigate to the login page
    When I login with username "standard_user" and password "secret_sauce"
    Then I should be redirected to the inventory page

  Scenario: Unsuccessful login with locked user
    Given I navigate to the login page
    When I login with username "locked_out_user" and password "secret_sauce"
    Then I should see an error message containing "locked out"