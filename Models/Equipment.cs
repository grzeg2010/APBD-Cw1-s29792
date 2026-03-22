namespace APBD_Cw1_s29792.Models;

public abstract class Equipment(string name, bool availability)
{
    private static int _idGenerator = 0;

    public int Id { get; } = _idGenerator++;
    public string Name { get; } = name; // no mention name change in pdf file, not adding setter
    public bool Availability { get; private set; } = availability;

    public void SetUnavailable() => Availability = false; // i don't want setter to be publicaly available
    public void SetAvailable() => Availability = true;

    public override string ToString()
    {
        return this.GetType().Name + " " + Name + " " + (Availability ? "available" : "unavailable") + " (id: " + Id + ")";
    }
}