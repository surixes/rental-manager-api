namespace rental_manager.dto.request;

public record CreateRentalItemRequest
{
    public Guid EquipmentId { get; init; }
    public int Quantity { get; init; }
}
