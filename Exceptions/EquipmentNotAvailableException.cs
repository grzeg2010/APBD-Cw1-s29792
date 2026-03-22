namespace APBD_Cw1_s29792.Exceptions;

public class EquipmentNotAvailableException(int equipmentId)
    : Exception($"Equipment {equipmentId} is currently not available");