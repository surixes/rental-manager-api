namespace rental_manager.dto.request;

public record CreateCustomerRequest
{
    public Guid? Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public int ReliabilityScore { get; init; } = 100;
}
