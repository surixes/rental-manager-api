namespace rental_manager.model;

/// <summary>
/// Текстовый файл акта аренды
/// </summary>
public class ActFile
{
    public byte[] Content { get; init; } = [];
    public string ContentType { get; init; } = "text/plain";
    public string FileName { get; init; } = "rental-act.txt";
}
