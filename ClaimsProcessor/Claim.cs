namespace ClaimsProcessor;

public record Claim(string PolicyId)
{
    public DateOnly IncidentDate { get; set; }
    public IncidentType IncidentType { get; set; }
    public decimal ClaimAmount { get; set; }
}
