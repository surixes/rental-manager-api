namespace rental_manager.dto.request;

public record CreateRentalRequest
{
    public Guid? Id { get; init; }
    public Guid CustomerId { get; init; }
    public DateTime StartsAtUtc { get; init; }
    public DateTime DueAtUtc { get; init; }
    public List<CreateRentalItemRequest> Items { get; init; } = [];
}
