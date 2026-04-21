using System;
using PublicTransport.Models; 

namespace PublicTransport.ViewModel
{
    public class VehicleViewModel
    {
        private Vehicle _vehicle;

        public VehicleViewModel(Vehicle vehicle)
        {
            _vehicle = vehicle;
        }

        
        public string VehicleInfo
        {
            get
            {
                string info = $"--- ИНФОРМАЦИЯ ЗА ПРЕВОЗНО СРЕДСТВО ---\r\n" +
                              $"Рег. номер: {_vehicle.GetRegNumber()}\r\n" +
                              $"Шофьор: {_vehicle.GetDriverName()}\r\n" +
                              $"Статус: {_vehicle.GetStatus()}\r\n";

                
                if (_vehicle.ValidPosition)
                {
                    info += $"GPS Координати: {_vehicle.GetCurrentLatitude()}, {_vehicle.GetCurrentLongtude()}\r\n";
                }
                else
                {
                    info += $"GPS Координати: Няма сигнал\r\n";
                }

                return info;
            }
        }

        
        public void AddToDatabase()
        {
            
            Vehicle.InsertVehicle(_vehicle);
            Console.WriteLine($"[ViewModel] Успешно добавено: {_vehicle.GetRegNumber()}");
        }

        
        public bool SearchInDatabase(int searchId)
        {
            Vehicle foundVehicle = Vehicle.SearchVehicle(searchId);

            if (foundVehicle != null)
            {
                _vehicle = foundVehicle;
                Console.WriteLine($"[ViewModel] Vehicle found with reg. number: {_vehicle.GetRegNumber()}");
                return true; 
            }
            else
            {
                Console.WriteLine($"[ViewModel] Error: Vehicle with ID {searchId} does not exist!");
                return false; 
            }
        }

        
        public void DeleteFromDatabase(int deleteId)
        {
            bool success = Vehicle.DeleteVehicle(deleteId);

            if (success)
            {
                Console.WriteLine($"[ViewModel] Vehicle with ID {deleteId} was successfully deleted.");
            }
            else
            {
                Console.WriteLine($"[ViewModel] Error: Deletion failed. ID {deleteId} was not found.");
            }
        }

        
        public void DeleteVehiclesByStatus(string statusToDelete)
        {
            
            int deletedCount = Vehicle.DeleteVehiclesByCriterion(v => v.GetStatus() == statusToDelete);

            Console.WriteLine($"[ViewModel] Изтрити са {deletedCount} превозни средства със статус '{statusToDelete}'.");
        }

        
        public void DeleteVehiclesWithoutGps()
        {
            int deletedCount = Vehicle.DeleteVehiclesByCriterion(v => v.ValidPosition == false);

            Console.WriteLine($"[ViewModel] Изтрити са {deletedCount} превозни средства без GPS сигнал (невалидна позиция).");
        }
    }
}