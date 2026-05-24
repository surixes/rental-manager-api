using rental_manager.dto.request;
using rental_manager.model;

namespace rental_manager.interfaces;

public interface IRentalService
{
    Task<IReadOnlyList<RentalOrder>> GetAllAsync();
    Task<RentalOrder?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<RentalOrder>> GetCustomerHistoryAsync(Guid customerId);
    Task<RentalOrder> CreateAsync(CreateRentalRequest request);
    Task<RentalOrder?> ReturnAsync(Guid id, ReturnRentalRequest request);
    Task<bool> DeleteAsync(Guid id);
}
