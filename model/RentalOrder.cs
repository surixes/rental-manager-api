namespace rental_manager.model;

/// <summary>
/// Заказ аренды
/// </summary>
public class RentalOrder
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime StartsAtUtc { get; set; }
    public DateTime DueAtUtc { get; set; }
    public DateTime? ReturnedAtUtc { get; set; }
    public int PlannedDays { get; set; }
    public int OverdueDays { get; set; }
    public decimal RentalSubtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal DepositTotal { get; set; }
    public decimal PenaltyAmount { get; set; }
    public decimal DamageFee { get; set; }
    public decimal PlannedAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public string ReturnComment { get; set; } = string.Empty;
    public RentalStatus Status { get; set; } = RentalStatus.Active;

    public List<RentalItem> Items { get; set; } = [];
    public Payment? Payment { get; set; }
}
