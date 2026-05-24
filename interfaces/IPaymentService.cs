using rental_manager.dto.request;
using rental_manager.model;

namespace rental_manager.interfaces;

public interface IPaymentService
{
    Task<IReadOnlyList<Payment>> GetAllAsync();
    Task<Payment?> GetByIdAsync(Guid id);
    Task<Payment?> PayAsync(Guid id, PayPaymentRequest request);
}
