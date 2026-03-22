using APBD_Cw1_s29792.Enums;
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
    
    public void RentEquipment(int userId, int equipmentId, int rentingDays)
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

        Equipment rentedEquipment = equipmentService.GetEquipmentById(equipmentId);
        
        _rentals.Add(new Rental(
            userService.GetUserById(userId),
            rentedEquipment,
            rentingDays)
        );
        
        rentedEquipment.SetUnavailable();
    }

    public void ReturnEquipment(int userId, int equipmentId)
    {
        Rental? rental =
            _rentals.FirstOrDefault(rental => rental.Renter.Id == userId && rental.RentedItem.Id == equipmentId);
        
        if (rental == null)
        {
            throw new NoRentalException(userId, equipmentId);
        }

        if (rental.ActualReturnTime != null) throw new AlreadyReturnedException(rental);
        
        rental.SetActualReturnTime();
        if (rental.IsReturnedOnTime.HasValue)
        {
            if (!rental.IsReturnedOnTime.Value)
            {
                rental.Penalty = CalculatePenalty(rental);
            }
        }

        rental.RentedItem.SetAvailable();
    }

    private static double CalculatePenalty(Rental rental)
    {
        TimeSpan? overdueTime = rental.ActualReturnTime - rental.ExpectedReturnTime;
        if (overdueTime.HasValue)
        {
            double overdueDays = overdueTime.Value.TotalDays;
            return overdueDays * (int)Pricing.Penalty;
        }
        else
        {
            throw new WrongTimeException();
        }
    }

    public Rental GetRental(int userId, int equipmentId)
    {
        var rental = _rentals.Find(r => r.Renter.Id == userId 
                                           && r.RentedItem.Id == equipmentId) 
                         ?? throw new NoRentalException(userId, equipmentId);
        return rental;
    }

    public List<Rental> ListRentals()
    {
        return [.._rentals];
    }
}