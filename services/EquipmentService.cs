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

        var lockedQuantity = await GetActiveRentalQuantityAsync(id) + await GetActiveMaintenanceQuantityAsync(id);
        if (request.TotalQuantity < lockedQuantity)
        {
            throw new InvalidOperationException(
                $"Нельзя установить общее количество {request.TotalQuantity}: уже занято {lockedQuantity} единиц.");
        }

        equipment.Name = request.Name.Trim();
        equipment.Category = request.Category.Trim();
        equipment.SerialNumber = serial;
        equipment.DailyRate = request.DailyRate;
        equipment.DepositAmount = request.DepositAmount;
        equipment.TotalQuantity = request.TotalQuantity;
        equipment.AvailableQuantity = request.TotalQuantity - lockedQuantity;
        await RefreshStatusAsync(equipment);

        await db.SaveChangesAsync();
        return equipment;
    }

    public async Task<Equipment?> RemoveQuantityAsync(Guid id, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Количество для удаления должно быть больше нуля.");
        }

        var equipment = await db.Equipment.FirstOrDefaultAsync(x => x.Id == id);
        if (equipment is null)
        {
            return null;
        }

        var rentedQuantity = await GetActiveRentalQuantityAsync(id);
        var activeMaintenance = await db.MaintenanceRecords
            .Where(x => x.EquipmentId == id && x.FinishedAtUtc == null)
            .OrderBy(x => x.StartedAtUtc)
            .ToListAsync();

        var removableQuantity = equipment.TotalQuantity - rentedQuantity;
        if (quantity > removableQuantity)
        {
            throw new InvalidOperationException(
                $"Нельзя удалить {quantity} шт.: свободно для удаления только {removableQuantity} шт.");
        }

        var availableToRemove = Math.Min(equipment.AvailableQuantity, quantity);
        var maintenanceToRemove = quantity - availableToRemove;

        equipment.TotalQuantity -= quantity;
        equipment.AvailableQuantity -= availableToRemove;

        if (maintenanceToRemove > 0)
        {
            CloseMaintenanceQuantity(activeMaintenance, maintenanceToRemove, "Удалено со склада");
        }

        if (equipment.TotalQuantity <= 0)
        {
            db.Equipment.Remove(equipment);
            await db.SaveChangesAsync();
            return null;
        }

        await RefreshStatusAsync(equipment, activeMaintenance);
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

        var rentedQuantity = await GetActiveRentalQuantityAsync(id);
        if (rentedQuantity > 0)
        {
            throw new InvalidOperationException("Нельзя удалить оборудование: оно находится в активной аренде.");
        }

        var activeMaintenance = await db.MaintenanceRecords
            .Where(x => x.EquipmentId == id && x.FinishedAtUtc == null)
            .OrderBy(x => x.StartedAtUtc)
            .ToListAsync();

        var maintenanceQuantity = activeMaintenance.Sum(x => x.Quantity);
        if (maintenanceQuantity > 0)
        {
            CloseMaintenanceQuantity(activeMaintenance, maintenanceQuantity, "Оборудование удалено");
        }

        db.Equipment.Remove(equipment);
        await db.SaveChangesAsync();
        return true;
    }

    private async Task<int> GetActiveRentalQuantityAsync(Guid equipmentId)
        => await db.RentalItems
            .Where(item => item.EquipmentId == equipmentId &&
                           item.RentalOrder != null &&
                           item.RentalOrder.Status == RentalStatus.Active)
            .SumAsync(item => (int?)item.Quantity) ?? 0;

    private async Task<int> GetActiveMaintenanceQuantityAsync(Guid equipmentId)
        => await db.MaintenanceRecords
            .Where(x => x.EquipmentId == equipmentId && x.FinishedAtUtc == null)
            .SumAsync(x => (int?)x.Quantity) ?? 0;

    private async Task RefreshStatusAsync(Equipment equipment)
    {
        var maintenanceQuantity = await GetActiveMaintenanceQuantityAsync(equipment.Id);
        SetStatus(equipment, maintenanceQuantity);
    }

    private static Task RefreshStatusAsync(Equipment equipment, IReadOnlyCollection<MaintenanceRecord> activeMaintenance)
    {
        var maintenanceQuantity = activeMaintenance
            .Where(x => x.FinishedAtUtc == null)
            .Sum(x => x.Quantity);

        SetStatus(equipment, maintenanceQuantity);
        return Task.CompletedTask;
    }

    private static void SetStatus(Equipment equipment, int maintenanceQuantity)
    {
        if (equipment.Status == EquipmentStatus.Retired)
        {
            return;
        }

        equipment.Status = equipment.AvailableQuantity > 0 || maintenanceQuantity == 0
            ? EquipmentStatus.Available
            : EquipmentStatus.Maintenance;
    }

    private void CloseMaintenanceQuantity(List<MaintenanceRecord> activeMaintenance, int quantity, string comment)
    {
        var left = quantity;
        var now = DateTime.UtcNow;

        foreach (var record in activeMaintenance)
        {
            if (left <= 0)
            {
                break;
            }

            var taken = Math.Min(record.Quantity, left);
            left -= taken;

            if (taken == record.Quantity)
            {
                record.FinishedAtUtc = now;
                record.ResultComment = comment;
                continue;
            }

            record.Quantity -= taken;
            db.MaintenanceRecords.Add(new MaintenanceRecord
            {
                Id = Guid.NewGuid(),
                EquipmentId = record.EquipmentId,
                EquipmentName = record.EquipmentName,
                Reason = record.Reason,
                ResultComment = comment,
                EstimatedCost = record.EstimatedCost,
                ActualCost = 0,
                Quantity = taken,
                StartedAtUtc = record.StartedAtUtc,
                FinishedAtUtc = now
            });
        }

        if (left > 0)
        {
            throw new InvalidOperationException("Не найдено нужное количество экземпляров в ремонте.");
        }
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
