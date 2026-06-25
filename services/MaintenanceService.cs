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

        if (request.Quantity <= 0)
        {
            throw new ArgumentException("Количество для обслуживания должно быть больше нуля.");
        }

        var equipment = await db.Equipment.FirstOrDefaultAsync(x => x.Id == equipmentId);
        if (equipment is null)
        {
            throw new InvalidOperationException("Оборудование не найдено.");
        }

        if (equipment.Status == EquipmentStatus.Retired)
        {
            throw new InvalidOperationException("Списанное оборудование нельзя отправить на обслуживание.");
        }

        if (equipment.AvailableQuantity < request.Quantity)
        {
            throw new InvalidOperationException(
                $"Недостаточно доступных экземпляров. Доступно: {equipment.AvailableQuantity}, запрошено: {request.Quantity}.");
        }

        equipment.AvailableQuantity -= request.Quantity;
        equipment.Status = equipment.AvailableQuantity == 0
            ? EquipmentStatus.Maintenance
            : EquipmentStatus.Available;

        var record = new MaintenanceRecord
        {
            Id = Guid.NewGuid(),
            EquipmentId = equipment.Id,
            EquipmentName = equipment.Name,
            Reason = request.Reason.Trim(),
            EstimatedCost = request.EstimatedCost,
            Quantity = request.Quantity,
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

        if (request.Quantity <= 0)
        {
            throw new ArgumentException("Количество для завершения обслуживания должно быть больше нуля.");
        }

        var equipment = await db.Equipment.FirstOrDefaultAsync(x => x.Id == equipmentId);
        if (equipment is null)
        {
            return null;
        }

        var record = await db.MaintenanceRecords
            .Where(x => x.EquipmentId == equipmentId && x.FinishedAtUtc == null)
            .OrderByDescending(x => x.StartedAtUtc)
            .FirstOrDefaultAsync();

        if (record is null)
        {
            throw new InvalidOperationException("Активная запись обслуживания не найдена.");
        }

        if (request.Quantity > record.Quantity)
        {
            throw new InvalidOperationException(
                $"Нельзя завершить {request.Quantity} шт.: в этой записи обслуживания только {record.Quantity} шт.");
        }

        var now = DateTime.UtcNow;
        MaintenanceRecord finishedRecord;

        if (request.Quantity == record.Quantity)
        {
            record.FinishedAtUtc = now;
            record.ResultComment = request.ResultComment.Trim();
            record.ActualCost = request.ActualCost;
            finishedRecord = record;
        }
        else
        {
            record.Quantity -= request.Quantity;

            finishedRecord = new MaintenanceRecord
            {
                Id = Guid.NewGuid(),
                EquipmentId = record.EquipmentId,
                EquipmentName = record.EquipmentName,
                Reason = record.Reason,
                ResultComment = request.ResultComment.Trim(),
                EstimatedCost = record.EstimatedCost,
                ActualCost = request.ActualCost,
                Quantity = request.Quantity,
                StartedAtUtc = record.StartedAtUtc,
                FinishedAtUtc = now
            };

            db.MaintenanceRecords.Add(finishedRecord);
        }

        equipment.AvailableQuantity = Math.Min(equipment.TotalQuantity, equipment.AvailableQuantity + request.Quantity);
        equipment.Status = equipment.AvailableQuantity > 0
            ? EquipmentStatus.Available
            : EquipmentStatus.Maintenance;

        await db.SaveChangesAsync();
        return finishedRecord;
    }
}
