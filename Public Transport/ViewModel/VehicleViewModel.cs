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
    }
}