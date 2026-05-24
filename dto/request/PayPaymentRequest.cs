namespace rental_manager.dto.request;

public record PayPaymentRequest
{
    public decimal Amount { get; init; }
    public string Method { get; init; } = "cash";
}
