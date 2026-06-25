namespace rental_manager.dto.response;

public record RentalResponse
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public DateTime StartsAtUtc { get; init; }
    public DateTime DueAtUtc { get; init; }
    public DateTime? ReturnedAtUtc { get; init; }
    public int PlannedDays { get; init; }
    public int OverdueDays { get; init; }
    public decimal RentalSubtotal { get; init; }
    public decimal DiscountAmount { get; init; }
    public decimal DepositTotal { get; init; }
    public decimal PenaltyAmount { get; init; }
    public decimal DamageFee { get; init; }
    public decimal PlannedAmount { get; init; }
    public decimal FinalAmount { get; init; }
    public string Status { get; init; } = string.Empty;
    public string ReturnComment { get; init; } = string.Empty;
    public List<RentalItemResponse> Items { get; init; } = [];
    public PaymentResponse? Payment { get; init; }
}
