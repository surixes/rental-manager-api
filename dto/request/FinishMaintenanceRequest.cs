namespace rental_manager.dto.request;

public record FinishMaintenanceRequest
{
    public string ResultComment { get; init; } = string.Empty;
    public decimal ActualCost { get; init; }
    public int Quantity { get; init; } = 1;
}
