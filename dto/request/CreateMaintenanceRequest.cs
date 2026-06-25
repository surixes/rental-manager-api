namespace rental_manager.dto.request;

public record CreateMaintenanceRequest
{
    public string Reason { get; init; } = string.Empty;
    public decimal EstimatedCost { get; init; }
    public int Quantity { get; init; } = 1;
}
