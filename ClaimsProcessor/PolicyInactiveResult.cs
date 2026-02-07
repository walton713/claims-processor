namespace ClaimsProcessor;

public record PolicyInactiveResult : EvaluationResult
{
    public PolicyInactiveResult()
    {
        IsApproved = false;
        Payout = 0;
        ReasonCode = ReasonCode.PolicyInactive;
    }
}
