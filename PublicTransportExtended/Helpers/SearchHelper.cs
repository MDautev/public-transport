using System;
using System.Collections.Generic;
using System.Text;
using PublicTransport.Models;
using PublicTransport.Others;

namespace PublicTransportExtended.Helpers
{
    internal class SearchHelper
    {
        //търсене в User
        //търсене напотребител по име
        // Търсене на потребител по име
        public static List<User> SearchUsersByName(List<User> users, string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return users;

            // Използваме точното име на свойството: Username
            return users.Where(u => u.Username != null && u.Username.ToLower()
                .Contains(searchText.ToLower()))
                .ToList();
        }

        // Търсене на потребител по роля
        public static List<User> SearchUsersByRole(List<User> users, UserRole role)
        {
            // Използваме точното име на свойството: Role
            // Внимавай: типът трябва да е UserRole (както е в User.cs)
            return users.Where(u => u.Role == role).ToList();
        }


        //Търсене в BusStop
        //Търсене на спирки по име
        public static List<BusStop> SearchStopsByName(List<BusStop> stops, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return stops;

            return stops.Where(s => s.GetName()
                .ToLower()
                .Contains(name.ToLower()))
                .ToList();
        }
        // Търсене на спирки по адрес
        public static List<BusStop> SearchStopsByAddress(List<BusStop> stops, string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return stops;

            return stops.Where(s => s.GetAddress()
                .ToLower()
                .Contains(address.ToLower()))
                .ToList();
        }


        //Търсене в TransportLine
        //Търсене на линии по номер
        public static List<TransportLine> SearchLinesByNumber(List<TransportLine> lines, string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return lines;

            return lines.Where(l => l.GetNumber()
                .ToLower()
                .Contains(number.ToLower()))
                .ToList();
        }

        //Търсене в Vehicle
        //Търсене на превозно средство по регистрационен номер
        public static List<Vehicle> SearchVehiclesByRegistration(List<Vehicle> vehicles, string registration)
        {
            if (string.IsNullOrWhiteSpace(registration))
                return vehicles;

            return vehicles.Where(v => v.GetRegNumber()
                .ToLower()
                .Contains(registration.ToLower()))
                .ToList();
        }

        //Търсене на активни превозни средства
        public static List<Vehicle> SearchActiveVehicles(List<Vehicle> vehicles)
        {
            return vehicles.Where(v => v.IsActive).ToList();
        }

        //Търсене на превозно средство по име на шофьор
        public static List<Vehicle> SearchVehiclesByDriver(List<Vehicle> vehicles, string driverName)
        {
            if (string.IsNullOrWhiteSpace(driverName))
                return vehicles;

            return vehicles.Where(v => v.GetDriverName()
                .ToLower()
                .Contains(driverName.ToLower()))
                .ToList();
        }

    }
}
