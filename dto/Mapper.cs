using rental_manager.dto.response;
using rental_manager.model;

namespace rental_manager.dto;

public class Mapper : IMapper
{
    public CustomerResponse Map(Customer customer) => new()
    {
        Id = customer.Id,
        FullName = customer.FullName,
        Email = customer.Email,
        Phone = customer.Phone,
        ReliabilityScore = customer.ReliabilityScore,
        ActiveRentalsCount = customer.ActiveRentalsCount,
        TotalPenaltyAmount = customer.TotalPenaltyAmount
    };

    public EquipmentResponse Map(Equipment equipment) => new()
    {
        Id = equipment.Id,
        Name = equipment.Name,
        Category = equipment.Category,
        SerialNumber = equipment.SerialNumber,
        DailyRate = equipment.DailyRate,
        DepositAmount = equipment.DepositAmount,
        TotalQuantity = equipment.TotalQuantity,
        AvailableQuantity = equipment.AvailableQuantity,
        Status = equipment.Status.ToString()
    };

    public RentalResponse Map(RentalOrder rental) => new()
    {
        Id = rental.Id,
        CustomerId = rental.CustomerId,
        CustomerName = rental.CustomerName,
        CreatedAtUtc = rental.CreatedAtUtc,
        StartsAtUtc = rental.StartsAtUtc,
        DueAtUtc = rental.DueAtUtc,
        ReturnedAtUtc = rental.ReturnedAtUtc,
        PlannedDays = rental.PlannedDays,
        OverdueDays = rental.OverdueDays,
        RentalSubtotal = rental.RentalSubtotal,
        DiscountAmount = rental.DiscountAmount,
        DepositTotal = rental.DepositTotal,
        PenaltyAmount = rental.PenaltyAmount,
        DamageFee = rental.DamageFee,
        PlannedAmount = rental.PlannedAmount,
        FinalAmount = rental.FinalAmount,
        Status = rental.Status.ToString(),
        ReturnComment = rental.ReturnComment,
        Items = rental.Items.Select(Map).ToList(),
        Payment = rental.Payment is null ? null : Map(rental.Payment)
    };

    public RentalItemResponse Map(RentalItem item) => new()
    {
        Id = item.Id,
        EquipmentId = item.EquipmentId,
        EquipmentName = item.EquipmentName,
        Quantity = item.Quantity,
        UnitDailyRate = item.UnitDailyRate,
        UnitDepositAmount = item.UnitDepositAmount,
        LineRentalAmount = item.LineRentalAmount
    };

    public PaymentResponse Map(Payment payment) => new()
    {
        Id = payment.Id,
        RentalOrderId = payment.RentalOrderId,
        TotalAmount = payment.TotalAmount,
        PaidAmount = payment.PaidAmount,
        DebtAmount = Math.Max(0, payment.TotalAmount - payment.PaidAmount),
        Status = payment.Status.ToString(),
        Method = payment.Method,
        CreatedAtUtc = payment.CreatedAtUtc,
        PaidAtUtc = payment.PaidAtUtc
    };

    public MaintenanceResponse Map(MaintenanceRecord maintenance) => new()
    {
        Id = maintenance.Id,
        EquipmentId = maintenance.EquipmentId,
        EquipmentName = maintenance.EquipmentName,
        Reason = maintenance.Reason,
        ResultComment = maintenance.ResultComment,
        EstimatedCost = maintenance.EstimatedCost,
        ActualCost = maintenance.ActualCost,
        Quantity = maintenance.Quantity,
        StartedAtUtc = maintenance.StartedAtUtc,
        FinishedAtUtc = maintenance.FinishedAtUtc,
        IsActive = maintenance.FinishedAtUtc is null
    };
}
