using FluentAssertions;

namespace ClaimsProcessor.Test;

public class PolicyTests
{
    [Fact]
    public void GivenPolicyEndDateBeforeClaimDate_WhenEvaluateClaim_ThenPolicyInactive()
    {
        var policy = new Policy("POL123")
        {
            StartDate = new DateOnly(2022, 1, 1),
            EndDate = new DateOnly(2023, 1, 1),
            CoveredIncidents = new List<IncidentType> { IncidentType.Theft },
            Deductible = 100,
            CoverageLimit = 10000
        };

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

        var actual = policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void GivenPolicyEndDateAfterClaimDate_WhenEvaluateClaim_ThenClaimApproved()
    {
        var policy = new Policy("POL123")
        {
            StartDate = new DateOnly(2022, 1, 1),
            EndDate = new DateOnly(2023, 1, 1),
            CoveredIncidents = new List<IncidentType> { IncidentType.Theft },
            Deductible = 100,
            CoverageLimit = 10000
        };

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

        var actual = policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void GivenPolicyEndDateOnClaimDate_WhenEvaluateClaim_ThenClaimApproved()
    {
        var policy = new Policy("POL123")
        {
            StartDate = new DateOnly(2022, 1, 1),
            EndDate = new DateOnly(2023, 1, 1),
            CoveredIncidents = new List<IncidentType> { IncidentType.Theft },
            Deductible = 100,
            CoverageLimit = 10000
        };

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

        var actual = policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void GivenPolicyStartDateAfterClaimDate_WhenEvaluateClaim_ThenPolicyInactive()
    {
        var policy = new Policy("POL123")
        {
            StartDate = new DateOnly(2022, 1, 1),
            EndDate = new DateOnly(2023, 1, 1),
            CoveredIncidents = new List<IncidentType> { IncidentType.Theft },
            Deductible = 100,
            CoverageLimit = 10000
        };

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

        var actual = policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void GivenPolicyStartDateOnClaimDate_WhenEvaluateClaim_ThenClaimApproved()
    {
        var policy = new Policy("POL123")
        {
            StartDate = new DateOnly(2022, 1, 1),
            EndDate = new DateOnly(2023, 1, 1),
            CoveredIncidents = new List<IncidentType> { IncidentType.Theft },
            Deductible = 100,
            CoverageLimit = 10000
        };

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

        var actual = policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void GivenPolicyHasNoCoveredIncidents_WhenEvaluateClaim_ThenClaimNotCovered()
    {
        var policy = new Policy("POL123")
        {
            StartDate = new DateOnly(2022, 1, 1),
            EndDate = new DateOnly(2023, 1, 1),
            Deductible = 100,
            CoverageLimit = 10000
        };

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

        var actual = policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void GivenClaimIncidentNotInCoveredIncidents_WhenEvaluateClaim_ThenClaimNotCovered()
    {
        var policy = new Policy("POL123")
        {
            StartDate = new DateOnly(2022, 1, 1),
            EndDate = new DateOnly(2023, 1, 1),
            Deductible = 100,
            CoverageLimit = 10000,
            CoveredIncidents = new List<IncidentType> { IncidentType.Theft, IncidentType.Accident }
        };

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

        var actual = policy.EvaluateClaim(claim);

        actual.Should().BeEquivalentTo(expected);
    }
}
