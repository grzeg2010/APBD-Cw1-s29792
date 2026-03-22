using APBD_Cw1_s29792.Models;

namespace APBD_Cw1_s29792.Services;

public interface IRentalService
{
    public void RentEquipment(int userId, int equipmentId, int rentingDays);
    public void ReturnEquipment(int userId, int equipmentId);
    public Rental GetRental(int userId, int equipmentId);
    public List<Equipment> ShowCurrentlyRentedEquipment(int userId);
}