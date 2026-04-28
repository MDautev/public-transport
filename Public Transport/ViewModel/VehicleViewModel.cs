using System;
using PublicTransport.Models; 

namespace PublicTransport.ViewModel
{
    public class VehicleViewModel
    {
        public Vehicle CurrentVehicle { get; set; }

        // 1. ДОБАВЯМЕ ВРЪЗКАТА С БАЗАTA ДАННИ
        private VehicleRepositoryDb _dbRepository;

        public VehicleViewModel(Vehicle vehicle)
        {
            CurrentVehicle = vehicle;
            _dbRepository = new VehicleRepositoryDb(); // Инициализираме базата
        }

        public void SetVehicle(Vehicle newVehicle)
        {
            CurrentVehicle = newVehicle;
        }


        public string VehicleInfo
        {
            get
            {
                string info = $"--- ИНФОРМАЦИЯ ЗА ПРЕВОЗНО СРЕДСТВО ---\r\n" +
                              $"Рег. номер: {CurrentVehicle.GetRegNumber()}\r\n" +
                              $"Шофьор: {CurrentVehicle.GetDriverName()}\r\n" +
                              $"Статус: {CurrentVehicle.GetStatus()}\r\n";

                
                if (CurrentVehicle.ValidPosition)
                {
                    info += $"GPS Координати: {CurrentVehicle.GetCurrentLatitude()}, {CurrentVehicle.GetCurrentLongtude()}\r\n";
                }
                else
                {
                    info += $"GPS Координати: Няма сигнал\r\n";
                }

                return info;
            }
        }


        // ========================================================
        // МОДИФИЦИРАНИ МЕТОДИ (ЗАДАЧА ОТ УПР. 4)
        // ========================================================
        // 1. ДОБАВЯНЕ В БАЗАТА ДАННИ
        public void AddToDatabase()
        {

            _dbRepository.AddVehicle(CurrentVehicle);
            Console.WriteLine($"[ViewModel] Успешно добавено: {CurrentVehicle.GetRegNumber()}");
        }

        // 2. ТЪРСЕНЕ В БАЗАТА ДАННИ
        public bool SearchInDatabase(int searchId)
        {
            Vehicle foundVehicle = _dbRepository.SearchVehicle(searchId);

            if (foundVehicle != null)
            {
                CurrentVehicle = foundVehicle;
                Console.WriteLine($"[ViewModel] Намерено превозно средство с рег. номер: {CurrentVehicle.GetRegNumber()}");
                return true; 
            }
            else
            {
                Console.WriteLine($"[ViewModel] Грешка: Превозно средство с ID {searchId} не съществува!");
                return false; 
            }
        }

        // 3. ИЗТРИВАНЕ ОТ БАЗАТА ДАННИ
        public void DeleteFromDatabase(int deleteId)
        {
            bool success = _dbRepository.DeleteVehicle(deleteId);

            if (success)
            {
                Console.WriteLine($"[ViewModel] Превозно средство с ID {deleteId} беше изтрито успешно.");
            }
            else
            {
                Console.WriteLine($"[ViewModel] Грешка: Превозно средство с ID {deleteId} не бе намерено");
            }
        }

        // 4. ИЗТРИВАНЕ ПО СТАТУС
        public void DeleteVehiclesByStatus(string statusToDelete)
        {
            
            int deletedCount = _dbRepository.DeleteByStatus(statusToDelete);

            Console.WriteLine($"[ViewModel] Изтрити са {deletedCount} превозни средства със статус '{statusToDelete}'.");
        }

        // 5. ИЗТРИВАНЕ БЕЗ GPS
        public void DeleteVehiclesWithoutGps()
        {
            int deletedCount = _dbRepository.DeleteWithoutGps();

            Console.WriteLine($"[ViewModel] Изтрити са {deletedCount} превозни средства без GPS сигнал (невалидна позиция).");
        }
    }
}