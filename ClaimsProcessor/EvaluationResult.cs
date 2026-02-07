namespace ClaimsProcessor;

public record EvaluationResult
{
    public bool IsApproved { get; set; }
    public decimal Payout { get; set; }
    public ReasonCode ReasonCode { get; set; }
}
