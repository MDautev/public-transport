using System;

namespace PublicTransport.Models
{
    public class LogEntry
    {
        private int _id;
        public int GetId() { return _id; }
        public void SetId(int value) { _id = value; }

        private DateTime _timestamp;
        public DateTime GetTimestamp() { return _timestamp; }
        public void SetTimestamp(DateTime value) { _timestamp = value; }

        private string _level;
        public string GetLevel() { return _level; }
        public void SetLevel(string value) { _level = value; }

        private string _category;
        public string GetCategory() { return _category; }
        public void SetCategory(string value) { _category = value; }

        private int _eventId;
        public int GetEventId() { return _eventId; }
        public void SetEventId(int value) { _eventId = value; }

        private string _eventName;
        public string GetEventName() { return _eventName; }
        public void SetEventName(string value) { _eventName = value; }

        private string _message;
        public string GetMessage() { return _message; }
        public void SetMessage(string value) { _message = value; }

        private string _exception;
        public string GetException() { return _exception; }
        public void SetException(string value) { _exception = value; }

        private string _userInfo;
        public string GetUserInfo() { return _userInfo; }
        public void SetUserInfo(string value) { _userInfo = value; }

        public string GetFormattedLog()
        {
            return $"[{_timestamp:yyyy-MM-dd HH:mm:ss}] [{_level}] [{_category}] EventId:{_eventId}({_eventName}) - {_message}" +
                   (string.IsNullOrEmpty(_exception) ? "" : $" Exception: {_exception}");
        }
    }
}