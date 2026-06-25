namespace rental_manager.dto.request;

public record ChangeEquipmentQuantityRequest
{
    public int Quantity { get; init; } = 1;
}
