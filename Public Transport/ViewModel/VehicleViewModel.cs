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

        // ========================================================
        // НОВИ МЕТОДИ (ЗАДАЧА: ВРЪЗКА С MODEL СЛОЯ)
        // ========================================================

        // 1. ВЪВЕЖДАНЕ (Добавя текущото превозно средство в базата)
        public void AddToDatabase()
        {
            // Извикваме статичния метод от Model-а (Vehicle.cs)
            Vehicle.InsertVehicle(_vehicle);
            Console.WriteLine($"[ViewModel] Успешно добавено: {_vehicle.GetRegNumber()}");
        }

        // 2. ТЪРСЕНЕ (Търси по ID и зарежда данните на екрана)
        public void SearchInDatabase(int searchId)
        {
            Vehicle foundVehicle = Vehicle.SearchVehicle(searchId);

            if (foundVehicle != null)
            {
                
                _vehicle = foundVehicle;
                Console.WriteLine($"[ViewModel] Vehicle found with reg. number: {_vehicle.GetRegNumber()}");
            }
            else
            {
                Console.WriteLine($"[ViewModel] Error: Vehicle with ID {searchId} does not exist!");
            }
        }

        // 3. ИЗТРИВАНЕ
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

        // ========================================================
        // ЗАДАЧА: ИЗТРИВАНЕ ПО КРИТЕРИЙ
        // ========================================================

        // Пример 1: Изтриване по конкретен статус (напр. "Inactive" или "In Repair")
        public void DeleteVehiclesByStatus(string statusToDelete)
        {
            
            int deletedCount = Vehicle.DeleteVehiclesByCriterion(v => v.GetStatus() == statusToDelete);

            Console.WriteLine($"[ViewModel] Изтрити са {deletedCount} превозни средства със статус '{statusToDelete}'.");
        }

        // Пример 2: Изтриване на всички превозни средства, които нямат GPS сигнал
        public void DeleteVehiclesWithoutGps()
        {
            int deletedCount = Vehicle.DeleteVehiclesByCriterion(v => v.ValidPosition == false);

            Console.WriteLine($"[ViewModel] Изтрити са {deletedCount} превозни средства без GPS сигнал (невалидна позиция).");
        }
    }
}