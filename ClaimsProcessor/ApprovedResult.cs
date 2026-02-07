namespace ClaimsProcessor;

public record ApprovedResult : EvaluationResult
{
    public ApprovedResult(decimal payout)
    {
        IsApproved = true;
        Payout = payout;
        ReasonCode = ReasonCode.Approved;
    }
}
