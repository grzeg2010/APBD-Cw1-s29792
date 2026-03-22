using System.Text;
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

    public string GenerateReport()
    {
        StringBuilder report = new StringBuilder();
        
        report.Append("Available equipment:\n");
        foreach (var equipment in ListAvailableEquipment())
        {
            report.Append($"{equipment}\n");
        }
        
        report.Append("Expired rentals:\n");
        foreach (var rental in ListExpiredRentals())
        {
            report.Append($"{rental}\n");
        }
        
        report.Append("Current rentals:\n");
        foreach (var user in userService.ListUsers())
        {
            report.Append($"{user} wypożycza:\n");
            foreach (var equipment in ShowCurrentlyRentedEquipment(user.Id))
            {
                report.Append($"{equipment}\n");
            }
        }

        return report.ToString();
    }
}