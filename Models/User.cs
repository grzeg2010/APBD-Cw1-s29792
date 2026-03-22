namespace APBD_Cw1_s29792.Models;

public abstract class User(string name, string surname)
{
    private static int _idGenerator = 0;

    public int Id { get; } = _idGenerator++;
    public string Name { get; } = name;
    public string Surname { get; } = surname;
    public string Type => GetType().Name;
    public abstract int MaxRentals { get; }

    public override string ToString()
    {
        return $"{this.GetType().Name} {Name} {Surname} (id: {Id})";
    }
}