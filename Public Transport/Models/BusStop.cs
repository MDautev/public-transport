using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PublicTransport.Models
{
    public class BusStop
    {
        // 1. Празен конструктор за Базата Данни (изискване за Issue #19)
        public BusStop() { }

        // 2. Свойство Id (изискване за Issue #19)
        private int _id;
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get { return _id; } set { _id = value; } }

        public int GetId() { return _id; }
        public void SetId(int value) { _id = value; }

        private string _name;
        public string Name { get { return _name; } set { _name = value; } } // Мост за SQL
        public string GetName() { return _name; }
        public void SetName(string value) { _name = value; }

        private string _address;
        public string Address { get { return _address; } set { _address = value; } } // Мост за SQL
        public string GetAddress() { return _address; }
        public void SetAddress(string value) { _address = value; }

        private double _latitude;
        public double Latitude { get { return _latitude; } set { _latitude = value; } } // Мост за SQL
        public double GetLatitude() { return _latitude; }
        public void SetLatitude(double value) { _latitude = value; }

        private double _longitude;
        public double Longitude { get { return _longitude; } set { _longitude = value; } } // Мост за SQL
        public double GetLongitude() { return _longitude; }
        public void SetLongitude(double value) { _longitude = value; }

        public bool HasCoordinates
        {
            get { return _latitude != 0 && _longitude != 0; }
        }
    }
}