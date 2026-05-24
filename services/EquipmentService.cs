using Microsoft.EntityFrameworkCore;
using rental_manager.database;
using rental_manager.dto.request;
using rental_manager.interfaces;
using rental_manager.model;

namespace rental_manager.services;

/// <summary>
/// CRUD оборудования
/// </summary>
public class EquipmentService(RentalDbContext db) : IEquipmentService
{
    public async Task<IReadOnlyList<Equipment>> GetAllAsync()
        => await db.Equipment
            .AsNoTracking()
            .OrderBy(x => x.Category)
            .ThenBy(x => x.Name)
            .ToListAsync();

    public async Task<Equipment?> GetByIdAsync(Guid id)
        => await db.Equipment.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Equipment> CreateAsync(CreateEquipmentRequest request)
    {
        Validate(request.Name, request.Category, request.SerialNumber, request.DailyRate, request.DepositAmount, request.TotalQuantity);

        var equipment = new Equipment
        {
            Id = request.Id ?? Guid.NewGuid(),
            Name = request.Name.Trim(),
            Category = request.Category.Trim(),
            SerialNumber = request.SerialNumber.Trim().ToUpperInvariant(),
            DailyRate = request.DailyRate,
            DepositAmount = request.DepositAmount,
            TotalQuantity = request.TotalQuantity,
            AvailableQuantity = request.TotalQuantity,
            Status = EquipmentStatus.Available
        };

        if (await db.Equipment.AnyAsync(x => x.Id == equipment.Id))
        {
            throw new InvalidOperationException("Оборудование с таким id уже существует.");
        }

        if (await db.Equipment.AnyAsync(x => x.SerialNumber == equipment.SerialNumber))
        {
            throw new InvalidOperationException("Оборудование с таким серийным номером уже существует.");
        }

        db.Equipment.Add(equipment);
        await db.SaveChangesAsync();
        return equipment;
    }

    public async Task<Equipment?> UpdateAsync(Guid id, UpdateEquipmentRequest request)
    {
        Validate(request.Name, request.Category, request.SerialNumber, request.DailyRate, request.DepositAmount, request.TotalQuantity);

        var equipment = await db.Equipment.FirstOrDefaultAsync(x => x.Id == id);
        if (equipment is null)
        {
            return null;
        }

        var serial = request.SerialNumber.Trim().ToUpperInvariant();
        if (await db.Equipment.AnyAsync(x => x.Id != id && x.SerialNumber == serial))
        {
            throw new InvalidOperationException("Другое оборудование уже использует такой серийный номер.");
        }

        var rentedQuantity = equipment.TotalQuantity - equipment.AvailableQuantity;
        if (request.TotalQuantity < rentedQuantity)
        {
            throw new InvalidOperationException(
                $"Нельзя установить общее количество {request.TotalQuantity}: сейчас в аренде {rentedQuantity} единиц.");
        }

        equipment.Name = request.Name.Trim();
        equipment.Category = request.Category.Trim();
        equipment.SerialNumber = serial;
        equipment.DailyRate = request.DailyRate;
        equipment.DepositAmount = request.DepositAmount;
        equipment.TotalQuantity = request.TotalQuantity;
        equipment.AvailableQuantity = equipment.Status == EquipmentStatus.Maintenance
            ? 0
            : request.TotalQuantity - rentedQuantity;

        await db.SaveChangesAsync();
        return equipment;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var equipment = await db.Equipment.FirstOrDefaultAsync(x => x.Id == id);
        if (equipment is null)
        {
            return false;
        }

        var hasActiveRentals = await db.RentalItems
            .AnyAsync(item => item.EquipmentId == id &&
                              item.RentalOrder != null &&
                              item.RentalOrder.Status == RentalStatus.Active);

        if (hasActiveRentals)
        {
            throw new InvalidOperationException("Нельзя удалить оборудование: оно находится в активной аренде.");
        }

        db.Equipment.Remove(equipment);
        await db.SaveChangesAsync();
        return true;
    }

    private static void Validate(string name, string category, string serialNumber, decimal dailyRate, decimal depositAmount, int totalQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название оборудования не должно быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(category))
        {
            throw new ArgumentException("Категория оборудования не должна быть пустой.");
        }

        if (string.IsNullOrWhiteSpace(serialNumber))
        {
            throw new ArgumentException("Серийный номер не должен быть пустым.");
        }

        if (dailyRate <= 0)
        {
            throw new ArgumentException("Стоимость аренды за день должна быть больше нуля.");
        }

        if (depositAmount < 0)
        {
            throw new ArgumentException("Депозит не может быть отрицательным.");
        }

        if (totalQuantity <= 0)
        {
            throw new ArgumentException("Количество оборудования должно быть больше нуля.");
        }
    }
}
