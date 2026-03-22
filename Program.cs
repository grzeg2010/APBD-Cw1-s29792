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
            IRentalService rentalService = new RentalService(userService, equipmentService);
            IReportService reportService = new ReportService(equipmentService, rentalService, userService);

            equipmentService.AddEquipment(new Laptop("Dell Optiplex", 13.3, 16));
            equipmentService.AddEquipment(new Projector("Benq", 120, 800));
            equipmentService.AddEquipment(new Camera("Blackmagic Pocket", "4K", 512));
            equipmentService.AddEquipment(new Camera("Blackmagic Pocket", "4K", 1024));

            userService.AddUser(new Employee("Zbigniew", "Pawlak"));
            userService.AddUser(new Student("Damian", "Obierak"));
            userService.AddUser(new Student("Aleksander", "Sprzętowski"));

            // EQUIPMENT SERVICE DEMO
            // Trying to access equipment that doesn't exist
            try
            {
                equipmentService.SetEquipmentUnavailable(4);
                equipmentService.SetEquipmentUnavailable(2);
                Console.Write("Is equipment 2 available: ");
                Console.WriteLine(equipmentService.GetEquipmentById(2).Availability);
            }
            catch (EquipmentNotFoundException e)
            {
                Console.WriteLine(e.Message);
            }

            Console.Write("Is equipment 2 available: ");
            Console.WriteLine(equipmentService.GetEquipmentById(2).Availability);
            equipmentService.SetEquipmentUnavailable(2);
            Console.Write("Is equipment 2 available: ");
            Console.WriteLine(equipmentService.GetEquipmentById(2).Availability);

            Console.WriteLine("List all equipment: ");
            foreach (var equipment in equipmentService.ListEquipment())
            {
                Console.WriteLine(equipment);
            }
            Console.WriteLine("----------------------");

            // RENTAL DEMO
            rentalService.RentEquipment(2, 1, 7);
            rentalService.RentEquipment(2, 3, 7);
            Console.WriteLine("User 2 rented equipment successfully.");

            // Renting unavailable equipment                                                                
            try
            {
                Console.WriteLine("Renting unavailable equipment");
                rentalService.RentEquipment(1, 2, 7);
            }
            catch (EquipmentNotAvailableException e)
            {
                Console.WriteLine(e.Message);
            }
            Console.WriteLine("----------------------");

            // Student exceeding rental limit                                                                          
            try
            {
                Console.WriteLine("Student exceeding rental limit");
                rentalService.RentEquipment(2, 1, 7);
            }
            catch (RentingLimitException e)
            {
                Console.WriteLine(e.Message);
            }
            Console.WriteLine("----------------------");

            // On-time return
            rentalService.ReturnEquipment(2, 3);
            Console.WriteLine($"User 2 returned equipment. On time: {rentalService.GetRental(2, 3).IsReturnedOnTime}");

            // Returning already returned equipment                                                                                                                     
            try                                                                                                                                                         
            {                                                                                                                                                           
                Console.WriteLine("Returning already returned equipment");                                                                                              
                rentalService.ReturnEquipment(2, 3);                                                                                                                    
            }                                                                                                                                                           
            catch (AlreadyReturnedException e)                                                                                                                          
            {                                                                                                                                                           
                Console.WriteLine(e.Message);                                                                                                                           
            }                                                                                                                                                           
            Console.WriteLine("----------------------");       
            
            // Late return with penalty
            rentalService.RentEquipment(1, 3, -1);
            rentalService.ReturnEquipment(1, 3);
            // Price will be 1, beacuse base price is based based on days given as parameter to RentEquipment
            // -1 day => price = -2
            // -2 (basePrice) + 3 (penalty) = 1
            Console.WriteLine("User 1 returned equipment too late. Additional payment: " +
                              rentalService.GetRental(1, 3).Penalty);
            
            Console.WriteLine("----------------------");
            Console.WriteLine("Raport");
            
            rentalService.RentEquipment(0, 0, 7);
            Console.Write(reportService.GenerateReport());
        }
    }
}