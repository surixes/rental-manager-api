namespace rental_manager.dto.response;

public record PaymentResponse
{
    public Guid Id { get; init; }
    public Guid RentalOrderId { get; init; }
    public decimal TotalAmount { get; init; }
    public decimal PaidAmount { get; init; }
    public decimal DebtAmount { get; init; }
    public string Status { get; init; } = string.Empty;
    public string Method { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? PaidAtUtc { get; init; }
}
