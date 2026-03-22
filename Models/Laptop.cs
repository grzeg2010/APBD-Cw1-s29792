namespace APBD_Cw1_s29792.Models;

public class Laptop(string name, double screenSize, int ramAmount, bool availability = true)
    : Equipment(name, availability)
{
    public double ScreenSize { get; } = screenSize;
    public double RamAmount { get; } = ramAmount;
}