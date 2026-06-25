using rental_manager.model;

namespace rental_manager.interfaces;

public interface IActService
{
    ActFile BuildRentalAct(RentalOrder rental);
}
