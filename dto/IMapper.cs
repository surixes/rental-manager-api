using rental_manager.dto.response;
using rental_manager.model;

namespace rental_manager.dto;

public interface IMapper
{
    CustomerResponse Map(Customer customer);
    EquipmentResponse Map(Equipment equipment);
    RentalResponse Map(RentalOrder rental);
    RentalItemResponse Map(RentalItem item);
    PaymentResponse Map(Payment payment);
    MaintenanceResponse Map(MaintenanceRecord maintenance);
}
