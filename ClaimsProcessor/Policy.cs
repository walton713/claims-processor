namespace ClaimsProcessor;

public record Policy(string PolicyId)
{
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal Deductible { get; set; }
    public decimal CoverageLimit { get; set; }
    public IEnumerable<IncidentType> CoveredIncidents { get; set; } = [];

    public EvaluationResult EvaluateClaim(Claim claim)
    {

        if (!IsClaimCoveredByPolicy(claim))
        {
            return new EvaluationResult
            {
                IsApproved = false,
                Payout = 0,
                ReasonCode = ReasonCode.NotCovered
            };
        }

        if (!IsPolicyActiveForClaimDate(claim.IncidentDate))
        {
            return new EvaluationResult
            {
                IsApproved = false,
                Payout = 0,
                ReasonCode = ReasonCode.PolicyInactive
            };
        }

        var payout = CalculatePayout(claim);

        if (payout == 0)
            return new EvaluationResult
            {
                IsApproved = true,
                Payout = 0,
                ReasonCode = ReasonCode.ZeroPayout
            };

        return new EvaluationResult
        {
            IsApproved = true,
            Payout = payout,
            ReasonCode = ReasonCode.Approved
        };
    }

    private decimal CalculatePayout(Claim claim)
    {
        var claimAmountMinusDeductible = Math.Max(0, claim.ClaimAmount - Deductible);
        return Math.Min(claimAmountMinusDeductible, CoverageLimit);
    }

    private bool IsPolicyActiveForClaimDate(DateOnly claimDate) => claimDate >= StartDate && claimDate <= EndDate;

    private bool IsClaimCoveredByPolicy(Claim claim) => CoveredIncidents.Contains(claim.IncidentType);
}
