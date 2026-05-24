namespace rental_manager.model;

/// <summary>
/// Арендатор
/// </summary>
public class Customer
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int ReliabilityScore { get; set; } = 100;
    public int ActiveRentalsCount { get; set; }
    public decimal TotalPenaltyAmount { get; set; }
}
