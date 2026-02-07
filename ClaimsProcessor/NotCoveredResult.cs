namespace ClaimsProcessor;

public record NotCoveredResult : EvaluationResult
{
    public NotCoveredResult()
    {
        IsApproved = false;
        Payout = 0;
        ReasonCode = ReasonCode.NotCovered;
    }
}
