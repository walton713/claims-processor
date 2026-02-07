using FluentAssertions;

namespace ClaimsProcessor.Test;

public class PolicyTests
{
    private Policy _policy = new Policy("POL123");

    public PolicyTests()
    {
        _policy.StartDate = new DateOnly(2022, 1, 1);
        _policy.EndDate = new DateOnly(2023, 1, 1);
        _policy.Deductible = 100;
        _policy.CoverageLimit = 10000;
        _policy.CoveredIncidents = new List<IncidentType> { IncidentType.Theft };
    }

    [Fact]
    public void GivenPolicyEndDateBeforeClaimDate_WhenEvaluateClaim_ThenPolicyInactive()
    {
        var claim = new Claim("POL123")
        {
            IncidentDate = new DateOnly(2023, 1, 2),
            IncidentType = IncidentType.Theft,
            ClaimAmount = 1000
        };

        var expected = new EvaluationResult
        {
            IsApproved = false,
            Payout = 0,
            ReasonCode = ReasonCode.PolicyInactive
        };

        var actual = _policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void GivenPolicyEndDateAfterClaimDate_WhenEvaluateClaim_ThenClaimApproved()
    {
        var claim = new Claim("POL123")
        {
            IncidentDate = new DateOnly(2022, 12, 31),
            IncidentType = IncidentType.Theft,
            ClaimAmount = 1000
        };

        var expected = new EvaluationResult
        {
            IsApproved = true,
            Payout = 900,
            ReasonCode = ReasonCode.Approved
        };

        var actual = _policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void GivenPolicyEndDateOnClaimDate_WhenEvaluateClaim_ThenClaimApproved()
    {
        var claim = new Claim("POL123")
        {
            IncidentDate = new DateOnly(2023, 1, 1),
            IncidentType = IncidentType.Theft,
            ClaimAmount = 1000
        };

        var expected = new EvaluationResult
        {
            IsApproved = true,
            Payout = 900,
            ReasonCode = ReasonCode.Approved
        };

        var actual = _policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void GivenPolicyStartDateAfterClaimDate_WhenEvaluateClaim_ThenPolicyInactive()
    {
        var claim = new Claim("POL123")
        {
            IncidentDate = new DateOnly(2021, 12, 31),
            IncidentType = IncidentType.Theft,
            ClaimAmount = 1000
        };

        var expected = new EvaluationResult
        {
            IsApproved = false,
            Payout = 0,
            ReasonCode = ReasonCode.PolicyInactive
        };

        var actual = _policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void GivenPolicyStartDateOnClaimDate_WhenEvaluateClaim_ThenClaimApproved()
    {
        var claim = new Claim("POL123")
        {
            IncidentDate = new DateOnly(2022, 1, 1),
            IncidentType = IncidentType.Theft,
            ClaimAmount = 1000
        };

        var expected = new EvaluationResult
        {
            IsApproved = true,
            Payout = 900,
            ReasonCode = ReasonCode.Approved
        };

        var actual = _policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void GivenPolicyHasNoCoveredIncidents_WhenEvaluateClaim_ThenClaimNotCovered()
    {
        _policy.CoveredIncidents = new List<IncidentType>();

        var claim = new Claim("POL123")
        {
            IncidentDate = new DateOnly(2022, 2, 1),
            IncidentType = IncidentType.Theft,
            ClaimAmount = 1000
        };

        var expected = new EvaluationResult
        {
            IsApproved = false,
            Payout = 0,
            ReasonCode = ReasonCode.NotCovered
        };

        var actual = _policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void GivenClaimIncidentNotInCoveredIncidents_WhenEvaluateClaim_ThenClaimNotCovered()
    {
        _policy.CoveredIncidents = new List<IncidentType> { IncidentType.Theft, IncidentType.Accident };

        var claim = new Claim("POL123")
        {
            IncidentDate = new DateOnly(2022, 2, 1),
            IncidentType = IncidentType.Fire,
            ClaimAmount = 1000
        };

        var expected = new EvaluationResult
        {
            IsApproved = false,
            Payout = 0,
            ReasonCode = ReasonCode.NotCovered
        };

        var actual = _policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void GivenClaimAmountExceedsCoverageLimit_WhenEvaluateClaim_ThenCoverageLimitCovered()
    {
        _policy.CoverageLimit = 1000;

        var claim = new Claim("POL123")
        {
            IncidentDate = new DateOnly(2022, 2, 1),
            IncidentType = IncidentType.Theft,
            ClaimAmount = 2000
        };

        var expected = new EvaluationResult
        {
            IsApproved = true,
            Payout = 1000,
            ReasonCode = ReasonCode.Approved
        };

        var actual = _policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void GivenClaimAmountEqualsDeductible_WhenEvaluateClaim_ThenZeroPayout()
    {
        _policy.CoverageLimit = 1000;

        var claim = new Claim("POL123")
        {
            IncidentDate = new DateOnly(2022, 2, 1),
            IncidentType = IncidentType.Theft,
            ClaimAmount = 100
        };

        var expected = new EvaluationResult
        {
            IsApproved = true,
            Payout = 0,
            ReasonCode = ReasonCode.ZeroPayout
        };

        var actual = _policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void GivenClaimAmountLessThanDeductible_WhenEvaluateClaim_ThenZeroPayout()
    {
        _policy.CoverageLimit = 1000;

        var claim = new Claim("POL123")
        {
            IncidentDate = new DateOnly(2022, 2, 1),
            IncidentType = IncidentType.Theft,
            ClaimAmount = 50
        };

        var expected = new EvaluationResult
        {
            IsApproved = true,
            Payout = 0,
            ReasonCode = ReasonCode.ZeroPayout
        };

        var actual = _policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }
}
