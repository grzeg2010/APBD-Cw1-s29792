namespace APBD_Cw1_s29792.Models;

public class Projector(string name, double maxScreenSize, int maxBrightness, bool availability = true)
    : Equipment(name, availability)
{
    public double MaxScreenSize { get; } = maxScreenSize;
    public double MaxBrightness { get; } = maxBrightness;
}