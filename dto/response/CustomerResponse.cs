namespace rental_manager.dto.response;

public record CustomerResponse
{
    public Guid Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public int ReliabilityScore { get; init; }
    public int ActiveRentalsCount { get; init; }
    public decimal TotalPenaltyAmount { get; init; }
}
