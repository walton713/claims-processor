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
        return new EvaluationResult
        {
            IsApproved = false,
            Payout = 0,
            ReasonCode = ReasonCode.PolicyInactive
        };
    }
}
