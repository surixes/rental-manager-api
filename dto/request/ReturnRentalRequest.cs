namespace rental_manager.dto.request;

public record ReturnRentalRequest
{
    public DateTime? ReturnedAtUtc { get; init; }
    public decimal DamageFee { get; init; }
    public string ReturnComment { get; init; } = string.Empty;
}
