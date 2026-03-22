using APBD_Cw1_s29792.Models;

namespace APBD_Cw1_s29792.Services;

public interface IEquipmentService
{
    public void AddEquipment(Equipment newEquipment);
    public Equipment GetEquipmentById(int equipmentId);
    public void SetEquipmentUnavailable(int equipmentId);
    public List<Equipment> ListEquipment();
}