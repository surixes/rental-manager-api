namespace rental_manager.model;

/// <summary>
/// Оборудование, которое можно сдавать в аренду
/// </summary>
public class Equipment
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public decimal DailyRate { get; set; }
    public decimal DepositAmount { get; set; }
    public int TotalQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public EquipmentStatus Status { get; set; } = EquipmentStatus.Available;
}
