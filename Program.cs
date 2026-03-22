// See https://aka.ms/new-console-template for more information

using APBD_Cw1_s29792.Exceptions;
using APBD_Cw1_s29792.Models;
using APBD_Cw1_s29792.Services;

namespace APBD_Cw1_s29792
{
    public static class Program
    {
        public static void Main()
        {
            IEquipmentService equipmentService = new EquipmentService();
            IUserService userService = new UserService();
            
            equipmentService.AddEquipment(new Laptop("Dell Optiplex", 13.3, 16));
            equipmentService.AddEquipment(new Projector("Benq", 120, 800));
            equipmentService.AddEquipment(new Camera("Blackmagic Pocket", "4K", 512));
            
            userService.AddUser(new Employee("Zbigniew", "Pawlak"));
            userService.AddUser(new Student("Damian", "Obierak"));
            userService.AddUser(new Student("Aleksander", "Sprzętowski"));
            
            // EQUIPMENT SERVICE DEMO
            // Trying to access equipment that doesn't exist
            try
            {
                equipmentService.SetEquipmentUnavailable(4);
                equipmentService.SetEquipmentUnavailable(2);
                Console.WriteLine(equipmentService.GetEquipmentById(2).Availability);
            }
            catch (EquipmentNotFoundException e)
            {
                Console.WriteLine(e.Message);
            }

            Console.WriteLine(equipmentService.GetEquipmentById(2).Availability);
            equipmentService.SetEquipmentUnavailable(2);
            Console.WriteLine(equipmentService.GetEquipmentById(2).Availability);
            
        }
    }
}
