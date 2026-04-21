using System.Collections.Generic;
using System.Linq;

namespace PublicTransport.Models
{
    public class VehicleRepository
    {
        private List<Vehicle> _vehicles;
        private int _nextId;

        public VehicleRepository()
        {
            _vehicles = new List<Vehicle>();
            _nextId = 0; 
        }

        
        public void AddVehicle(Vehicle vehicle)
        {
            vehicle.SetId(_nextId++);
            _vehicles.Add(vehicle);
        }

        
        public void DeleteVehicle(Vehicle vehicle)
        {
            _vehicles.Remove(vehicle);
        }

        
        public Vehicle GetVehicleByRegNumber(string regNumber)
        {
            return _vehicles.Where(v => v.GetRegNumber() == regNumber).FirstOrDefault();
        }
    }
}