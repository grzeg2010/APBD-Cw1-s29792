using APBD_Cw1_s29792.Models;

namespace APBD_Cw1_s29792.Services;

public interface IReportService
{
    public List<Equipment> ListEquipment();
    public List<Equipment> ListAvailableEquipment();
    public List<Equipment> ListCurrentlyRentedEquipment();
    public List<Rental> ListExpiredRentals();
    public string GenerateReport();
}