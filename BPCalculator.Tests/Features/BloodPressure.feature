Feature: Blood pressure classification

  As a user
  I want to enter my blood pressure readings
  So that I can identify my blood pressure category

  Scenario Outline: Calculate blood pressure category
    Given my systolic pressure is <systolic>
    And my diastolic pressure is <diastolic>
    When my blood pressure category is calculated
    Then my blood pressure category should be "<category>"

    Examples:
      | systolic | diastolic | category |
      | 80       | 50        | Low      |
      | 110      | 70        | Ideal    |
      | 130      | 85        | PreHigh  |
      | 150      | 95        | High     |
      | 140      | 70        | High     |
      | 110      | 90        | High     |
      | 120      | 70        | PreHigh  |
      | 110      | 80        | PreHigh  |
      | 90       | 50        | Ideal    |
      | 80       | 60        | Ideal    |

  Scenario Outline: Reject invalid blood pressure readings
    Given my systolic pressure is <systolic>
    And my diastolic pressure is <diastolic>
    When my blood pressure readings are validated
    Then the readings should be invalid

    Examples:
      | systolic | diastolic |
      | 69       | 50        |
      | 191      | 80        |
      | 120      | 39        |
      | 120      | 101       |
      | 80       | 80        |
      | 80       | 90        |

        Scenario Outline: Calculate pulse pressure
    Given my systolic pressure is <systolic>
    And my diastolic pressure is <diastolic>
    When my pulse pressure is calculated
    Then my pulse pressure should be <expected> mmHg

    Examples:
      | systolic | diastolic | expected |
      | 120      | 80        | 40       |
      | 150      | 95        | 55       |
      | 80       | 50        | 30       |