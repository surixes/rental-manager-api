using Microsoft.EntityFrameworkCore;
using rental_manager.database;
using rental_manager.dto.request;
using rental_manager.interfaces;
using rental_manager.model;

namespace rental_manager.services;

/// <summary>
/// выдача и возврат оборудования
/// </summary>
public class RentalService(RentalDbContext db) : IRentalService
{
    public async Task<IReadOnlyList<RentalOrder>> GetAllAsync()
        => await db.RentalOrders
            .AsNoTracking()
            .Include(x => x.Items)
            .Include(x => x.Payment)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync();

    public async Task<RentalOrder?> GetByIdAsync(Guid id)
        => await db.RentalOrders
            .AsNoTracking()
            .Include(x => x.Items)
            .Include(x => x.Payment)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<IReadOnlyList<RentalOrder>> GetCustomerHistoryAsync(Guid customerId)
        => await db.RentalOrders
            .AsNoTracking()
            .Include(x => x.Items)
            .Include(x => x.Payment)
            .Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync();

    public async Task<RentalOrder> CreateAsync(CreateRentalRequest request)
    {
        if (request.Items.Count == 0)
        {
            throw new ArgumentException("Список оборудования в аренде не должен быть пустым.");
        }

        var startsAt = request.StartsAtUtc == default ? DateTime.UtcNow : request.StartsAtUtc;
        var dueAt = request.DueAtUtc;

        if (dueAt <= startsAt)
        {
            throw new ArgumentException("Дата возврата должна быть позже даты начала аренды.");
        }

        var plannedDays = Math.Max(1, (int)Math.Ceiling((dueAt - startsAt).TotalDays));
        if (plannedDays > 30)
        {
            throw new InvalidOperationException("Нельзя создать аренду дольше 30 дней без отдельного договора.");
        }

        var customer = await db.Customers.FirstOrDefaultAsync(x => x.Id == request.CustomerId);
        if (customer is null)
        {
            throw new InvalidOperationException("Арендатор не найден.");
        }

        if (customer.ReliabilityScore < 20)
        {
            throw new InvalidOperationException("Арендатор заблокирован для новой аренды из-за низкого рейтинга надежности.");
        }

        if (customer.ActiveRentalsCount >= 3)
        {
            throw new InvalidOperationException("У арендатора уже есть 3 активные аренды. Новую аренду создать нельзя.");
        }

        var groupedItems = request.Items
            .GroupBy(x => x.EquipmentId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

        foreach (var pair in groupedItems)
        {
            if (pair.Value <= 0)
            {
                throw new ArgumentException("Количество оборудования в позиции должно быть больше нуля.");
            }
        }

        var equipment = await db.Equipment
            .Where(x => groupedItems.Keys.Contains(x.Id))
            .ToListAsync();

        foreach (var pair in groupedItems)
        {
            var item = equipment.FirstOrDefault(x => x.Id == pair.Key);
            if (item is null)
            {
                throw new InvalidOperationException($"Оборудование {pair.Key} не найдено.");
            }

            if (item.Status == EquipmentStatus.Maintenance && item.AvailableQuantity <= 0)
            {
                throw new InvalidOperationException($"Оборудование \"{item.Name}\" находится на обслуживании и недоступно для аренды.");
            }

            if (item.Status == EquipmentStatus.Retired)
            {
                throw new InvalidOperationException($"Оборудование \"{item.Name}\" списано и недоступно для аренды.");
            }

            if (item.AvailableQuantity < pair.Value)
            {
                throw new InvalidOperationException(
                    $"Недостаточно оборудования \"{item.Name}\". Доступно: {item.AvailableQuantity}, запрошено: {pair.Value}.");
            }
        }

        foreach (var pair in groupedItems)
        {
            var item = equipment.First(x => x.Id == pair.Key);
            item.AvailableQuantity -= pair.Value;
        }

        var rentalItems = new List<RentalItem>();
        foreach (var pair in groupedItems)
        {
            var item = equipment.First(x => x.Id == pair.Key);
            var lineAmount = item.DailyRate * pair.Value * plannedDays;

            rentalItems.Add(new RentalItem
            {
                Id = Guid.NewGuid(),
                EquipmentId = item.Id,
                EquipmentName = item.Name,
                Quantity = pair.Value,
                UnitDailyRate = item.DailyRate,
                UnitDepositAmount = item.DepositAmount,
                LineRentalAmount = lineAmount
            });
        }

        var rentalSubtotal = rentalItems.Sum(x => x.LineRentalAmount);
        var discountAmount = CalculateDiscount(rentalSubtotal, plannedDays);
        var depositTotal = rentalItems.Sum(x => x.UnitDepositAmount * x.Quantity);
        var plannedAmount = rentalSubtotal - discountAmount + depositTotal;

        customer.ActiveRentalsCount += 1;

        var rental = new RentalOrder
        {
            Id = request.Id ?? Guid.NewGuid(),
            CustomerId = customer.Id,
            CustomerName = customer.FullName,
            CreatedAtUtc = DateTime.UtcNow,
            StartsAtUtc = startsAt,
            DueAtUtc = dueAt,
            PlannedDays = plannedDays,
            RentalSubtotal = rentalSubtotal,
            DiscountAmount = discountAmount,
            DepositTotal = depositTotal,
            PlannedAmount = plannedAmount,
            FinalAmount = plannedAmount,
            Status = RentalStatus.Active,
            Items = rentalItems,
            Payment = new Payment
            {
                Id = Guid.NewGuid(),
                CreatedAtUtc = DateTime.UtcNow,
                TotalAmount = plannedAmount,
                PaidAmount = 0,
                Status = PaymentStatus.Pending
            }
        };

        if (await db.RentalOrders.AnyAsync(x => x.Id == rental.Id))
        {
            throw new InvalidOperationException("Аренда с таким id уже существует.");
        }

        db.RentalOrders.Add(rental);
        await db.SaveChangesAsync();

        return await db.RentalOrders
            .AsNoTracking()
            .Include(x => x.Items)
            .Include(x => x.Payment)
            .FirstAsync(x => x.Id == rental.Id);
    }

    public async Task<RentalOrder?> ReturnAsync(Guid id, ReturnRentalRequest request)
    {
        if (request.DamageFee < 0)
        {
            throw new ArgumentException("Стоимость повреждений не может быть отрицательной.");
        }

        var rental = await db.RentalOrders
            .Include(x => x.Items)
            .Include(x => x.Payment)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (rental is null)
        {
            return null;
        }

        if (rental.Status != RentalStatus.Active)
        {
            throw new InvalidOperationException("Вернуть можно только активную аренду.");
        }

        var returnedAt = request.ReturnedAtUtc ?? DateTime.UtcNow;
        if (returnedAt < rental.StartsAtUtc)
        {
            throw new ArgumentException("Дата возврата не может быть раньше даты начала аренды.");
        }

        var equipmentIds = rental.Items.Select(x => x.EquipmentId).Distinct().ToList();
        var equipment = await db.Equipment
            .Where(x => equipmentIds.Contains(x.Id))
            .ToListAsync();

        foreach (var rentalItem in rental.Items)
        {
            var item = equipment.FirstOrDefault(x => x.Id == rentalItem.EquipmentId);
            if (item is null)
            {
                throw new InvalidOperationException($"Оборудование {rentalItem.EquipmentId} не найдено. Возврат невозможен.");
            }

            item.AvailableQuantity = Math.Min(item.TotalQuantity, item.AvailableQuantity + rentalItem.Quantity);
        }

        var customer = await db.Customers.FirstAsync(x => x.Id == rental.CustomerId);
        customer.ActiveRentalsCount = Math.Max(0, customer.ActiveRentalsCount - 1);

        var overdueDays = returnedAt > rental.DueAtUtc
            ? Math.Max(1, (int)Math.Ceiling((returnedAt - rental.DueAtUtc).TotalDays))
            : 0;

        var dailyPenaltyBase = rental.Items.Sum(x => x.UnitDailyRate * x.Quantity);
        var overduePenalty = overdueDays * dailyPenaltyBase * 0.5m;
        var penaltyAmount = overduePenalty + request.DamageFee;

        customer.TotalPenaltyAmount += penaltyAmount;
        if (penaltyAmount > 0)
        {
            var scoreLoss = overdueDays * 2 + (request.DamageFee > 0 ? 5 : 0);
            customer.ReliabilityScore = Math.Max(0, customer.ReliabilityScore - scoreLoss);
        }

        rental.ReturnedAtUtc = returnedAt;
        rental.Status = RentalStatus.Returned;
        rental.OverdueDays = overdueDays;
        rental.PenaltyAmount = penaltyAmount;
        rental.DamageFee = request.DamageFee;
        rental.ReturnComment = request.ReturnComment.Trim();
        rental.FinalAmount = rental.PlannedAmount + penaltyAmount;

        if (rental.Payment is not null)
        {
            rental.Payment.TotalAmount = rental.FinalAmount;
            if (rental.Payment.PaidAmount >= rental.Payment.TotalAmount)
            {
                rental.Payment.Status = PaymentStatus.Paid;
                rental.Payment.PaidAtUtc ??= DateTime.UtcNow;
            }
            else if (rental.Payment.PaidAmount > 0)
            {
                rental.Payment.Status = PaymentStatus.PartiallyPaid;
            }
            else
            {
                rental.Payment.Status = PaymentStatus.Pending;
            }
        }

        await db.SaveChangesAsync();

        return await db.RentalOrders
            .AsNoTracking()
            .Include(x => x.Items)
            .Include(x => x.Payment)
            .FirstAsync(x => x.Id == id);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var rental = await db.RentalOrders
            .Include(x => x.Items)
            .Include(x => x.Payment)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (rental is null)
        {
            return false;
        }

        if (rental.Status == RentalStatus.Active)
        {
            var equipmentIds = rental.Items.Select(x => x.EquipmentId).Distinct().ToList();
            var equipment = await db.Equipment
                .Where(x => equipmentIds.Contains(x.Id))
                .ToListAsync();

            foreach (var rentalItem in rental.Items)
            {
                var item = equipment.FirstOrDefault(x => x.Id == rentalItem.EquipmentId);
                if (item is not null)
                {
                    item.AvailableQuantity = Math.Min(item.TotalQuantity, item.AvailableQuantity + rentalItem.Quantity);
                }
            }

            var customer = await db.Customers.FirstAsync(x => x.Id == rental.CustomerId);
            customer.ActiveRentalsCount = Math.Max(0, customer.ActiveRentalsCount - 1);
        }

        db.RentalOrders.Remove(rental);
        await db.SaveChangesAsync();
        return true;
    }

    private static decimal CalculateDiscount(decimal subtotal, int plannedDays)
    {
        if (plannedDays >= 7)
        {
            return Math.Round(subtotal * 0.10m, 2);
        }

        if (plannedDays >= 3)
        {
            return Math.Round(subtotal * 0.05m, 2);
        }

        return 0;
    }
}
