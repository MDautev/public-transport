using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PublicTransport.Models
{
    public class Vehicle
    {
        private int _id;
        public int GetId() { return _id; }
        public void SetId(int value) { _id = value; }

        private string _regNumber;
        public string GetRegNumber() { return _regNumber; }
        public void SetRegNumber(string value) { _regNumber = value; }

        private int _lineId;
        public int GetLineId() { return _lineId; }
        public void SetLineId(int value) { _lineId = value; }

        private string _driverName;
        public string GetDriverName() { return _driverName; }
        public void SetDriverName(string value) { _driverName = value; }
        private string _status;
        public string GetStatus() { return _status; }
        public void SetStatus(string value) { _status = value; }

        private double _currentLatitude;
        public double GetCurrentLatitude() { return _currentLatitude; }
        public void SetCurrentLatitude(double value) { _currentLatitude = value; }

        private double _currentLongitude;
        public double GetCurrentLongtude() { return _currentLongitude; }
        public void SetCurrentLongtude(double value) { _currentLongitude = value; }

        private DateTime _lastUpdate;
        public DateTime GetLastUpdate() { return _lastUpdate; }
        public void SetLastUpdate(DateTime value) { _lastUpdate = value; }

        public bool IsActive { get { return _status == "Active"; } }
        public bool ValidPosition
        {
            get { return _currentLatitude != 0 && _currentLongitude != 0; }
        }
        public void UpdatePosition(double lati, double longg)
        {
            _currentLatitude = lati;
            _currentLongitude = longg;
            _lastUpdate = DateTime.Now;
        }

        // ==========================================
        // БАЗА ДАННИ В ПАМЕТТА И МЕТОДИ ЗА РАБОТА
        // ==========================================
        private static List<Vehicle> _vehiclesDatabase = new List<Vehicle>();

        // 1. Метод за ВЪВЕЖДАНЕ (Insert)
        public static void InsertVehicle(Vehicle vehicle)
        {
            _vehiclesDatabase.Add(vehicle);
        }

        // ВЪВЕЖДАНЕ ЧРЕЗ LINQ (Решение за Issue #12)
        public static void InsertMultipleVehiclesWithLINQ(IEnumerable<Vehicle> newVehicles)
        {
            var vehiclesToAdd = newVehicles
                .Where(nv => nv != null && !_vehiclesDatabase.Any(dbv => dbv.GetId() == nv.GetId()))
                .ToList();

            _vehiclesDatabase.AddRange(vehiclesToAdd);
        }

        // 2. Метод за ТЪРСЕНЕ (Search)
        public static Vehicle SearchVehicle(int id)
        {
            // Обикаляме списъка и търсим съвпадение по ID
            foreach (var v in _vehiclesDatabase)
            {
                if (v.GetId() == id)
                {
                    return v;
                }
            }
            return null; 
        }

        // 3. Метод за ИЗТРИВАНЕ (Delete)
        public static bool DeleteVehicle(int id)
        {
            Vehicle vehicleToRemove = SearchVehicle(id);
            if (vehicleToRemove != null)
            {
                _vehiclesDatabase.Remove(vehicleToRemove);
                return true; 
            }
            return false; 
        }

        // 4. Метод за ИЗТРИВАНЕ ПО КРИТЕРИЙ
        public static int DeleteVehiclesByCriterion(Predicate<Vehicle> criterion)
        {
            // RemoveAll минава през целия списък и трие всеки обект, 
            // за който criterion (условието) е вярно.
            // Връща като резултат броя на изтритите елементи.
            int removedCount = _vehiclesDatabase.RemoveAll(criterion);
            return removedCount;
        }
    }
}