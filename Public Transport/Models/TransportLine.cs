using System;
using System.Collections.Generic;
using System.Text;

namespace PublicTransport.Models
{
    public class TransportLine
    {
        private int _id;
        public int GetId() { return _id; }
        public void SetId(int value) { _id = value; }

        private string _number;
        public string GetNumber() { return _number; }
        public void SetNumber(string value) { _number = value; }

        private string _name;
        public string GetName() { return _name; }
        public void SetName(string value) { _name = value; }

        private string _type;
        public string GetLineType() { return _type; }
        public void SetLineType(string value) { _type = value; }

        private string _startStop;
        public string GetStartStop() { return _startStop; }
        public void SetStartStop(string value) { _startStop = value; }

        private string _endStop;
        public string GetEndStop() { return _endStop; }
        public void SetEndStop(string value) { _endStop = value; }

        private double _length;
        public double GetLength() { return _length; }
        public void SetLength(double value) { _length = value; }
        
        private int _frequency;
        public int GetFrequency() { return _frequency; }
        public void SetFrequency(int value) { _frequency = value; }

        public string GetFullName()
        {
            return $"{_number} - {_name}";
        }
        public string GetRoute()
        {
            return $"{_startStop} → {_endStop}";
        }

    }
}
