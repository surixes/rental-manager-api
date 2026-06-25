using Microsoft.EntityFrameworkCore;
using rental_manager.model;

namespace rental_manager.database;

/// <summary>
/// Тестовые данные для проекта
/// </summary>
public static class SeedData
{
    public static async Task InitializeAsync(RentalDbContext db)
    {
        if (await db.Customers.AnyAsync() || await db.Equipment.AnyAsync())
        {
            return;
        }

        var now = DateTime.UtcNow;

        var customers = new List<Customer>
        {
            new()
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"),
                FullName = "Иван Петров",
                Email = "ivan.petrov@example.com",
                Phone = "+7 900 111-22-33",
                ReliabilityScore = 95,
                ActiveRentalsCount = 1,
                TotalPenaltyAmount = 0
            },
            new()
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2"),
                FullName = "Анна Смирнова",
                Email = "anna.smirnova@example.com",
                Phone = "+7 900 222-33-44",
                ReliabilityScore = 86,
                ActiveRentalsCount = 0,
                TotalPenaltyAmount = 900
            },
            new()
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb3"),
                FullName = "Павел Орлов",
                Email = "pavel.orlov@example.com",
                Phone = "+7 900 333-44-55",
                ReliabilityScore = 100,
                ActiveRentalsCount = 0,
                TotalPenaltyAmount = 0
            }
        };

        var equipment = new List<Equipment>
        {
            new()
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"),
                Name = "Ноутбук Lenovo ThinkPad T14",
                Category = "Ноутбуки",
                SerialNumber = "NB-T14-001",
                DailyRate = 1500,
                DepositAmount = 10000,
                TotalQuantity = 5,
                AvailableQuantity = 3,
                Status = EquipmentStatus.Available
            },
            new()
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2"),
                Name = "Проектор Epson EB-X49",
                Category = "Проекторы",
                SerialNumber = "PR-EPSON-001",
                DailyRate = 900,
                DepositAmount = 5000,
                TotalQuantity = 2,
                AvailableQuantity = 2,
                Status = EquipmentStatus.Available
            },
            new()
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa3"),
                Name = "Камера Sony Alpha A6400",
                Category = "Фото и видео",
                SerialNumber = "CAM-SONY-001",
                DailyRate = 2200,
                DepositAmount = 18000,
                TotalQuantity = 2,
                AvailableQuantity = 0,
                Status = EquipmentStatus.Maintenance
            },
            new()
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa4"),
                Name = "Шуруповерт Bosch GSR 18V",
                Category = "Инструменты",
                SerialNumber = "TOOL-BOSCH-001",
                DailyRate = 500,
                DepositAmount = 3000,
                TotalQuantity = 10,
                AvailableQuantity = 10,
                Status = EquipmentStatus.Available
            },
            new()
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa5"),
                Name = "Аудиосистема JBL PartyBox",
                Category = "Звук",
                SerialNumber = "SND-JBL-001",
                DailyRate = 1300,
                DepositAmount = 8000,
                TotalQuantity = 3,
                AvailableQuantity = 3,
                Status = EquipmentStatus.Available
            }
        };

        var activeRental = new RentalOrder
        {
            Id = Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc1"),
            CustomerId = customers[0].Id,
            CustomerName = customers[0].FullName,
            CreatedAtUtc = now.AddDays(-1),
            StartsAtUtc = now.Date,
            DueAtUtc = now.Date.AddDays(4),
            PlannedDays = 4,
            RentalSubtotal = 12000,
            DiscountAmount = 600,
            DepositTotal = 20000,
            PenaltyAmount = 0,
            DamageFee = 0,
            PlannedAmount = 31400,
            FinalAmount = 31400,
            Status = RentalStatus.Active,
            Items =
            [
                new RentalItem
                {
                    Id = Guid.Parse("dddddddd-dddd-dddd-dddd-ddddddddddd1"),
                    EquipmentId = equipment[0].Id,
                    EquipmentName = equipment[0].Name,
                    Quantity = 2,
                    UnitDailyRate = equipment[0].DailyRate,
                    UnitDepositAmount = equipment[0].DepositAmount,
                    LineRentalAmount = 12000
                }
            ],
            Payment = new Payment
            {
                Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee1"),
                CreatedAtUtc = now.AddDays(-1),
                TotalAmount = 31400,
                PaidAmount = 15000,
                Status = PaymentStatus.PartiallyPaid,
                Method = "card"
            }
        };

        var returnedRental = new RentalOrder
        {
            Id = Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc2"),
            CustomerId = customers[1].Id,
            CustomerName = customers[1].FullName,
            CreatedAtUtc = now.AddDays(-12),
            StartsAtUtc = now.Date.AddDays(-10),
            DueAtUtc = now.Date.AddDays(-8),
            ReturnedAtUtc = now.Date.AddDays(-6),
            PlannedDays = 2,
            OverdueDays = 2,
            RentalSubtotal = 1800,
            DiscountAmount = 0,
            DepositTotal = 5000,
            PenaltyAmount = 900,
            DamageFee = 0,
            PlannedAmount = 6800,
            FinalAmount = 7700,
            ReturnComment = "Оборудование возвращено с просрочкой на 2 дня.",
            Status = RentalStatus.Returned,
            Items =
            [
                new RentalItem
                {
                    Id = Guid.Parse("dddddddd-dddd-dddd-dddd-ddddddddddd2"),
                    EquipmentId = equipment[1].Id,
                    EquipmentName = equipment[1].Name,
                    Quantity = 1,
                    UnitDailyRate = equipment[1].DailyRate,
                    UnitDepositAmount = equipment[1].DepositAmount,
                    LineRentalAmount = 1800
                }
            ],
            Payment = new Payment
            {
                Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee2"),
                CreatedAtUtc = now.AddDays(-12),
                TotalAmount = 7700,
                PaidAmount = 7700,
                Status = PaymentStatus.Paid,
                Method = "cash",
                PaidAtUtc = now.AddDays(-6)
            }
        };

        var maintenance = new MaintenanceRecord
        {
            Id = Guid.Parse("ffffffff-ffff-ffff-ffff-fffffffffff1"),
            EquipmentId = equipment[2].Id,
            EquipmentName = equipment[2].Name,
            Reason = "Проверка матрицы и чистка объектива после интенсивной аренды.",
            EstimatedCost = 4500,
            ActualCost = 0,
            Quantity = 2,
            StartedAtUtc = now.AddDays(-2),
            FinishedAtUtc = null
        };

        db.Customers.AddRange(customers);
        db.Equipment.AddRange(equipment);
        db.RentalOrders.AddRange(activeRental, returnedRental);
        db.MaintenanceRecords.Add(maintenance);

        await db.SaveChangesAsync();
    }
}