using rental_manager.dto.request;
using rental_manager.model;

namespace rental_manager.interfaces;

public interface ICustomerService
{
    Task<IReadOnlyList<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(Guid id);
    Task<Customer> CreateAsync(CreateCustomerRequest request);
    Task<Customer?> UpdateAsync(Guid id, UpdateCustomerRequest request);
    Task<bool> DeleteAsync(Guid id);
}
