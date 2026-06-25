namespace rental_manager.model;

/// <summary>
/// какое оборудование и в каком количестве выдано
/// </summary>
public class RentalItem
{
    public Guid Id { get; set; }
    public Guid RentalOrderId { get; set; }
    public Guid EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitDailyRate { get; set; }
    public decimal UnitDepositAmount { get; set; }
    public decimal LineRentalAmount { get; set; }

    public RentalOrder? RentalOrder { get; set; }
}
