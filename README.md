# Claims Processor #

This repository contains a simple solution for a claims processing kata. It demonstrates the use of Test Driven Development in creating easily understandable and explainable code.

In this kata, a claim is evaluated against a policy to determine whether it is approved or denied. The requirements are as follows:

* The policy must be active on the date of the claim.
* The IncidentType must be one that is covered by the policy.
* The deductible is subtracted from the claim amount to determine the approved amount paid.
* If the claim is not more than the deductible, there is no payout.
* The payout must not exceed the coverage limit of the policy.

## Running The Tests ##

As this is just a class library, the only way to run the code is through the unit tests.
The project uses the .NET 10.0 SDK which can be downloaded from [here](https://dotnet.microsoft.com/download/dotnet/10).
Once installed, simply run `dotnet test` from the repository root to verify that all tests pass.

If you are using an IDE such as Visual Studio or Rider, you can also run the tests from there using the built-in test runner.

## Assumptions Made ##

1. Policy Start/End Dates are inclusive. Meaning that a claim made on the start date or the end date of a policy is a valid claim.
2. Claims are only evaluated for the policy they relate to. There is currently no check that a claim is being made for a given policy.
3. Claims that do not meet the deductible (zero payout claims) are considered approved.

## Future Extensions/Improvements ##

1. Handle evaluation of a claim that is not for the given policy. Include a new ReasonCode (PolicyMismatch) for such a case.
2. Add a specific ReasonCode (CoverageLimitMet) for claims that exceed the coverage limit.
3. Convert the functionality within the EvaluateClaim method to utilize a Rules Engine. This would make future improvements easier to implement.
4. Surface this logic through an API to allow for external clients to integrate with the claims processing system.
5. Extend the single policy function to be able to handle multiple policies. Think of the possibility where multiple policies might be appropriate and would further reduce the cost to the policy owner.
