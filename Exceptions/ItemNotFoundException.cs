namespace APBD_Cw1_s29792.Exceptions;

public abstract class ItemNotFoundException(int objectId)
    : Exception($"Equipment of id {objectId} has not been found")
{
    protected abstract string ObjectType { get; set; }
}