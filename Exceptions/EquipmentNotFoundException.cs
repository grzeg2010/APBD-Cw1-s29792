namespace APBD_Cw1_s29792.Exceptions;

public class EquipmentNotFoundException(int equipmentId)
    : Exception($"Equipment of id {equipmentId} has not been found");