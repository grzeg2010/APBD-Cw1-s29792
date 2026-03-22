namespace APBD_Cw1_s29792.Models;

public class Camera(string name, string maxResolution, int storageSize, bool availability = true)
    : Equipment(name, availability)
{
    public string MaxResolution { get; } = maxResolution;
    public int StorageSize { get; } = storageSize;
}