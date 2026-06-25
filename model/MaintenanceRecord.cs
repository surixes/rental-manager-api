namespace rental_manager.model;

/// <summary>
/// Запись обслуживания оборудования
/// </summary>
public class MaintenanceRecord
{
    public Guid Id { get; set; }
    public Guid EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string ResultComment { get; set; } = string.Empty;
    public decimal EstimatedCost { get; set; }
    public decimal ActualCost { get; set; }
    public int Quantity { get; set; } = 1;
    public DateTime StartedAtUtc { get; set; }
    public DateTime? FinishedAtUtc { get; set; }
}
