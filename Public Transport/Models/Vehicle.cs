using System;
using System.Collections.Generic;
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

    }
}
