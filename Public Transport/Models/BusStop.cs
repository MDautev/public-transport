using System;
using System.Collections.Generic;
using System.Text;

namespace PublicTransport.Models
{
    public class BusStop
    {
        private int _id;
        public int GetId() { return _id; }
        public void SetId(int value) { _id = value; }

        private string _name;
        public string GetName() { return _name; }
        public void SetName(string value) { _name = value; }

        private string _address;
        public string GetAddress() { return _address; }
        public void SetAddress(string value) { _address = value; }

        private double _latitude;
        public double GetLatitude() { return _latitude; }
        public void SetLatitude(double value) { _latitude = value; }

        private double _longitude;
        public double GetLongitude() { return _longitude; }
        public void SetLongitude(double value) { _longitude = value; }
        public bool HasCoordinates
        {
            get { return _latitude != 0 && _longitude != 0; }
        }
        
    }
}
