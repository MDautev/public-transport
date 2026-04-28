using PublicTransport.Models.Database;
using System.Collections.Generic;
using System.Linq;

namespace PublicTransport.Models
{
    public class VehicleRepositoryDb
    {
        private TransportDbContext _context;

        public VehicleRepositoryDb()
        {
            _context = new TransportDbContext();
       
            _context.Database.EnsureCreated();
        }

        // 1. ДОБАВЯНЕ В  БАЗАТА ДАННИ
        public void AddVehicle(Vehicle vehicle)
        {
            _context.Vehicles.Add(vehicle);
            _context.SaveChanges(); 
        }

        // 2. ТЪРСЕНЕ В  БАЗАТА ДАННИ
        public Vehicle SearchVehicle(int id)
        {
            return _context.Vehicles.FirstOrDefault(v => v.Id == id);
        }

        // 3. ИЗТРИВАНЕ ОТ БАЗАТА ДАННИ
        public bool DeleteVehicle(int id)
        {
            var vehicle = SearchVehicle(id);
            if (vehicle != null)
            {
                _context.Vehicles.Remove(vehicle);
                _context.SaveChanges();
                return true;// Успешно изтриване
            }
            return false;// Не е намерено
        }

        // 4. ИЗТРИВАНЕ ПО СТАТУС
        public int DeleteByStatus(string status)
        {
            var toRemove = _context.Vehicles.AsEnumerable().Where(v => v.GetStatus() == status).ToList();
            int count = toRemove.Count;

            if (count > 0)
            {
                _context.Vehicles.RemoveRange(toRemove);
                _context.SaveChanges();
            }
            return count;
        }

        // 5. ИЗТРИВАНЕ БЕЗ GPS
        public int DeleteWithoutGps()
        {
            var toRemove = _context.Vehicles.AsEnumerable()
                .Where(v => v.GetCurrentLatitude() == 0 && v.GetCurrentLongtude() == 0)
                .ToList();

            int count = toRemove.Count;

            if (count > 0)
            {
                _context.Vehicles.RemoveRange(toRemove);
                _context.SaveChanges();
            }
            return count;
        }
    }
}