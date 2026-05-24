namespace rental_manager.dto.response;

public record RentalItemResponse
{
    public Guid Id { get; init; }
    public Guid EquipmentId { get; init; }
    public string EquipmentName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitDailyRate { get; init; }
    public decimal UnitDepositAmount { get; init; }
    public decimal LineRentalAmount { get; init; }
}
