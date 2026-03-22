using APBD_Cw1_s29792.Exceptions;
using APBD_Cw1_s29792.Models;

namespace APBD_Cw1_s29792.Services;

public class RentalService(IUserService userService, IEquipmentService equipmentService) : IRentalService
{
    private readonly List<Rental> _rentals = [];

    private bool CanUserRent(int userId)
    {

        return userService.GetUserById(userId).MaxRentals >
               _rentals.Count(r => r.Renter.Id == userId && r.ActualReturnTime == null);
    }
    
    public void RentEquipment(int userId, int equipmentId)
    {
        // check if user hasn't reached max rentals limit
        if (!CanUserRent(userId))
        {
            throw new RentingLimitException(userId);
        }

        if (!equipmentService.GetEquipmentById(equipmentId).Availability)
        {
            throw new EquipmentNotAvailableException(equipmentId);
        }
        
        _rentals.Add(new Rental(
            userService.GetUserById(userId),
            equipmentService.GetEquipmentById(equipmentId),
            60)
        );
        
    }

    public void ReturnEquipment(int userId, int equipmentId)
    {
        Rental? rental =
            _rentals.FirstOrDefault(rental => rental.Renter.Id == userId && rental.RentedItem.Id == equipmentId);
        
        if (rental == null)
        {
            throw new NoRentalException(userId, equipmentId);
        }

        rental.SetActualReturnTime();
    }

    public List<Equipment> ShowCurrentlyRentedEquipment(int userId)
    {
        throw new NotImplementedException();
    }
}