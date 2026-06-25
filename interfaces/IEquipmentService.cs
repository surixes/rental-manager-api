using rental_manager.dto.request;
using rental_manager.model;

namespace rental_manager.interfaces;

public interface IEquipmentService
{
    Task<IReadOnlyList<Equipment>> GetAllAsync();
    Task<Equipment?> GetByIdAsync(Guid id);
    Task<Equipment> CreateAsync(CreateEquipmentRequest request);
    Task<Equipment?> UpdateAsync(Guid id, UpdateEquipmentRequest request);
    Task<Equipment?> RemoveQuantityAsync(Guid id, int quantity);
    Task<bool> DeleteAsync(Guid id);
}
