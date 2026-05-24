using Microsoft.EntityFrameworkCore;
using rental_manager.database;
using rental_manager.dto.request;
using rental_manager.interfaces;
using rental_manager.model;

namespace rental_manager.services;

/// <summary>
/// Сервис обслуживания оборудования
/// </summary>
public class MaintenanceService(RentalDbContext db) : IMaintenanceService
{
    public async Task<IReadOnlyList<MaintenanceRecord>> GetByEquipmentAsync(Guid equipmentId)
        => await db.MaintenanceRecords
            .AsNoTracking()
            .Where(x => x.EquipmentId == equipmentId)
            .OrderByDescending(x => x.StartedAtUtc)
            .ToListAsync();

    public async Task<MaintenanceRecord> StartAsync(Guid equipmentId, CreateMaintenanceRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new ArgumentException("Причина обслуживания не должна быть пустой.");
        }

        if (request.EstimatedCost < 0)
        {
            throw new ArgumentException("Плановая стоимость обслуживания не может быть отрицательной.");
        }

        var equipment = await db.Equipment.FirstOrDefaultAsync(x => x.Id == equipmentId);
        if (equipment is null)
        {
            throw new InvalidOperationException("Оборудование не найдено.");
        }

        if (equipment.Status == EquipmentStatus.Maintenance)
        {
            throw new InvalidOperationException("Оборудование уже находится на обслуживании.");
        }

        var hasActiveRentals = await db.RentalItems.AnyAsync(item =>
            item.EquipmentId == equipmentId &&
            item.RentalOrder != null &&
            item.RentalOrder.Status == RentalStatus.Active);

        if (hasActiveRentals)
        {
            throw new InvalidOperationException("Нельзя отправить оборудование на обслуживание: оно находится в активной аренде.");
        }

        equipment.Status = EquipmentStatus.Maintenance;
        equipment.AvailableQuantity = 0;

        var record = new MaintenanceRecord
        {
            Id = Guid.NewGuid(),
            EquipmentId = equipment.Id,
            EquipmentName = equipment.Name,
            Reason = request.Reason.Trim(),
            EstimatedCost = request.EstimatedCost,
            StartedAtUtc = DateTime.UtcNow
        };

        db.MaintenanceRecords.Add(record);
        await db.SaveChangesAsync();
        return record;
    }

    public async Task<MaintenanceRecord?> FinishAsync(Guid equipmentId, FinishMaintenanceRequest request)
    {
        if (request.ActualCost < 0)
        {
            throw new ArgumentException("Фактическая стоимость обслуживания не может быть отрицательной.");
        }

        var equipment = await db.Equipment.FirstOrDefaultAsync(x => x.Id == equipmentId);
        if (equipment is null)
        {
            return null;
        }

        if (equipment.Status != EquipmentStatus.Maintenance)
        {
            throw new InvalidOperationException("Оборудование не находится на обслуживании.");
        }

        var record = await db.MaintenanceRecords
            .Where(x => x.EquipmentId == equipmentId && x.FinishedAtUtc == null)
            .OrderByDescending(x => x.StartedAtUtc)
            .FirstOrDefaultAsync();

        if (record is null)
        {
            throw new InvalidOperationException("Активная запись обслуживания не найдена.");
        }

        record.FinishedAtUtc = DateTime.UtcNow;
        record.ResultComment = request.ResultComment.Trim();
        record.ActualCost = request.ActualCost;

        equipment.Status = EquipmentStatus.Available;
        equipment.AvailableQuantity = equipment.TotalQuantity;

        await db.SaveChangesAsync();
        return record;
    }
}
