namespace rental_manager.dto.request;

public record CreateEquipmentRequest
{
    public Guid? Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string SerialNumber { get; init; } = string.Empty;
    public decimal DailyRate { get; init; }
    public decimal DepositAmount { get; init; }
    public int TotalQuantity { get; init; }
}
