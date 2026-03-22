using APBD_Cw1_s29792.Exceptions;
using APBD_Cw1_s29792.Models;

namespace APBD_Cw1_s29792.Services;

public class EquipmentService : IEquipmentService
{
    private readonly List<Equipment> _equipments = [];
    
    public void AddEquipment(Equipment newEquipment)
    {
        _equipments.Add(newEquipment);
    }

    public Equipment GetEquipmentById(int equipmentId)
    {
        return _equipments.FirstOrDefault(equipment => equipment.Id == equipmentId)
               ?? throw new EquipmentNotFoundException(equipmentId);
    }

    public void SetEquipmentUnavailable(int equipmentId)
    {
        GetEquipmentById(equipmentId).SetUnavailable();
    }

    public List<Equipment> ListEquipment()
    {
        return [.._equipments]; // return copy of _equipmets for safety
    }
}