using APBD_Cw1_s29792.Models;

namespace APBD_Cw1_s29792.Services;

public class ReportService(IEquipmentService equipmentService, IRentalService rentalService, IUserService userService)
    : IReportService
{
    public List<Equipment> ListAvailableEquipment()
    {
        List<Equipment> availableEquipments = [];
        
        foreach (var equipment in equipmentService.ListEquipment())
        {
            if (equipment.Availability)
            {
                availableEquipments.Add(equipment);
            }
        }

        return availableEquipments;
    }

    public List<Rental> ListExpiredRentals()
    {
        List<Rental> expiredRentals = [];

        foreach (var rental in rentalService.ListRentals())
        {
            if (rental.IsReturnedOnTime.HasValue && !rental.IsReturnedOnTime.Value || DateTime.Now > rental.ExpectedReturnTime)
            {
                expiredRentals.Add(rental);
            }
        }

        return expiredRentals;
    }
    
    public List<Equipment> ShowCurrentlyRentedEquipment(int userId)
    {
        List<Equipment> userEquipments = [];

        foreach (var rental in rentalService.ListRentals())
        {
            int equipmentId = rental.RentedItem.Id;
            
            if (rental.Renter.Id == userId
                && !equipmentService.GetEquipmentById(equipmentId).Availability
                && rental.ActualReturnTime == null)
            {
                userEquipments.Add(equipmentService.GetEquipmentById(equipmentId));
            }
        }
        
        return userEquipments;
    }

    public void GenerateReport()
    {
        Console.WriteLine("Available equipment: ");
        foreach (var equipment in ListAvailableEquipment())
        {
            Console.WriteLine(equipment);
        }
        
        Console.WriteLine("Expired rentals: ");
        foreach (var rental in ListExpiredRentals())
        {
            Console.WriteLine(rental);
        }
        
        Console.WriteLine("Current rentals");
        foreach (var user in userService.ListUsers())
        {
            Console.WriteLine(user + " wypożycza: ");
            foreach (var equipment in ShowCurrentlyRentedEquipment(user.Id))
            {
                Console.WriteLine(equipment);
            }
        }
    }
}