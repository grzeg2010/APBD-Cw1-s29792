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
                Console.WriteLine(equipmentService.GetEquipmentById(2).Availability);
            }
            catch (EquipmentNotFoundException e)
            {
                Console.WriteLine(e.Message);
            }

            Console.WriteLine(equipmentService.GetEquipmentById(2).Availability);
            equipmentService.SetEquipmentUnavailable(2);
            Console.WriteLine(equipmentService.GetEquipmentById(2).Availability);

            // RENTAL DEMO
            rentalService.RentEquipment(2, 1, 7);
            rentalService.RentEquipment(2, 3, 7);
            Console.WriteLine("User 2 rented Laptop and Camera successfully.");

            // Renting unavailable equipment (Projector id=2 was set unavailable earlier)                                                                   
            try
            {
                rentalService.RentEquipment(1, 2, 7);
            }
            catch (EquipmentNotAvailableException e)
            {
                Console.WriteLine(e.Message);
            }

            // Student exceeding rental limit (Damian already has 2 active rentals)                                                                           
            try
            {
                rentalService.RentEquipment(2, 1, 7);
            }
            catch (RentingLimitException e)
            {
                Console.WriteLine(e.Message);
            }

            // On-time return
            rentalService.ReturnEquipment(2, 3);
            Console.WriteLine($"Użytkownik 2 zwrócił sprzęt. On time: {rentalService.GetRental(2, 3).IsReturnedOnTime}");

            // Late return with penalty
            // Employee Zbigniew (id=1) rents Camera (id=3) with yesterday return time
            rentalService.RentEquipment(1, 3, -1);
            rentalService.ReturnEquipment(1, 3);
            Console.WriteLine($"Damian zwraca Camera po czasie. Dodatkowa opłata: {rentalService.GetRental(1, 3).Penalty}");
            
            
            rentalService.RentEquipment(0, 0, 7);
            Console.Write(reportService.GenerateReport());
        }
    }
}