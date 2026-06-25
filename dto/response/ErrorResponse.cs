namespace rental_manager.dto.response;

public record ErrorResponse
{
    public string Message { get; init; } = string.Empty;
}
