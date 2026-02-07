namespace ClaimsProcessor;

public record ZeroPayoutResult : EvaluationResult
{
    public ZeroPayoutResult()
    {
        IsApproved = true;
        Payout = 0;
        ReasonCode = ReasonCode.ZeroPayout;
    }
}
