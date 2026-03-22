using APBD_Cw1_s29792.Enums;

namespace APBD_Cw1_s29792.Models;

public class Employee(string name, string surname) : User(name, surname)
{
    public override int MaxRentals => (int)UserMaxItemsLimits.Employee;
}