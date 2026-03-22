namespace APBD_Cw1_s29792.Exceptions;

public class EquipmentNotFoundException(int equipmentId)
    : ItemNotFoundException(equipmentId)
{
    protected override string ObjectType { get; set; } = "Equipment";
}