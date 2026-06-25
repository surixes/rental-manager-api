namespace rental_manager.model;

/// <summary>
/// Платеж по аренде
/// </summary>
public class Payment
{
    public Guid Id { get; set; }
    public Guid RentalOrderId { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string Method { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? PaidAtUtc { get; set; }

    public RentalOrder? RentalOrder { get; set; }
}
