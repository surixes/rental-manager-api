using rental_manager.dto.request;
using rental_manager.model;

namespace rental_manager.interfaces;

public interface IMaintenanceService
{
    Task<IReadOnlyList<MaintenanceRecord>> GetByEquipmentAsync(Guid equipmentId);
    Task<MaintenanceRecord> StartAsync(Guid equipmentId, CreateMaintenanceRequest request);
    Task<MaintenanceRecord?> FinishAsync(Guid equipmentId, FinishMaintenanceRequest request);
}
