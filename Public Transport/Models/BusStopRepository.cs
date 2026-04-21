using System.Collections.Generic;
using System.Linq;

namespace PublicTransport.Models
{
    public class BusStopRepository
    {
        private List<BusStop> _busStops;
        private int _nextId;

        public BusStopRepository()
        {
            _busStops = new List<BusStop>();
            _nextId = 0;
        }

        
        public void AddBusStop(BusStop busStop)
        {
            busStop.SetId(_nextId++);
            _busStops.Add(busStop);
        }

        
        public void DeleteBusStop(BusStop busStop)
        {
            _busStops.Remove(busStop);
        }

        
        public BusStop GetBusStopByName(string name)
        {
            return _busStops.Where(b => b.GetName() == name).FirstOrDefault();
        }
    }
}