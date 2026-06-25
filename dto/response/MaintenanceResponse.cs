namespace rental_manager.dto.response;

public record MaintenanceResponse
{
    public Guid Id { get; init; }
    public Guid EquipmentId { get; init; }
    public string EquipmentName { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public string ResultComment { get; init; } = string.Empty;
    public decimal EstimatedCost { get; init; }
    public decimal ActualCost { get; init; }
    public int Quantity { get; init; }
    public DateTime StartedAtUtc { get; init; }
    public DateTime? FinishedAtUtc { get; init; }
    public bool IsActive { get; init; }
}
