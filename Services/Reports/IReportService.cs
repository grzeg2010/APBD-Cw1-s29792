using APBD_Cw1_s29792.Models;

namespace APBD_Cw1_s29792.Services;

public interface IReportService
{
    public List<Equipment> ListAvailableEquipment();
    public List<Rental> ListExpiredRentals();
    public List<Equipment> ShowCurrentlyRentedEquipment(int userId);
    public string GenerateReport();
}