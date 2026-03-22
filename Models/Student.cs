namespace APBD_Cw1_s29792.Models;

public class Student(string name, string surname) : User(name, surname)
{
    public override int MaxRentals => 2;
}