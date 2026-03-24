using System;
using System.Collections.Generic;
using System.Text;

namespace PublicTransport.Models
{
    class Schedule
    {
        private int _id;
        public int GetId() { return _id; }
        public void SetId(int value) { _id = value; }

        private int _lineId;
        public int GetLineId() { return _lineId; }
        public void SetLineId(int value) { _lineId = value; }

        private string _dayType;
        public string GetDayType() { return _dayType; }
        public void SetDayType(string value) { _dayType = value; }

        private TimeSpan _departureTime;
        public TimeSpan GetDepartureTime() { return _departureTime; }
        public void SetDepartureTime(TimeSpan value) { _departureTime = value; }

        private TimeSpan _arrivalTime;
        public TimeSpan GetArrivalTime() { return _arrivalTime; }
        public void SetArrivalTime(TimeSpan value) { _arrivalTime = value; }

        private bool _isActive;
        public bool GetIsActive() { return _isActive; }
        public void SetIsActive(bool value) { _isActive = value; }

        public string GetDepartureTimeString()
        {
            return _departureTime.ToString(@"hh\:mm");
        }
        public string GetArrivalTimeString()
        {
            return _arrivalTime.ToString(@"hh\:mm");
        }
        public TimeSpan GetDuration()
        {
            return _arrivalTime - _departureTime;
        }
        public string GetDayTypeCheck()
        {
            switch (_dayType)
            {
                case "WeekDay": return "Делничен ден";
                case "Saturday": return "Събота";
                case "Sunday": return "Неделя";
                default: return _dayType;
            }
        }
    }
}
