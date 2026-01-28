using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace TelemetryApi
{
    public class TelemetryStore
    {
        private readonly ConcurrentDictionary<string, List<TelemetryRecord>> _store
            = new ConcurrentDictionary<string, List<TelemetryRecord>>();

        public void AddRecord(TelemetryRecord record)
        {
            var list = _store.GetOrAdd(record.ClientId, _ => new List<TelemetryRecord>());

            lock (list)
            {
                list.Add(record);
                list.Sort((a, b) => b.Timestamp.CompareTo(a.Timestamp));
            }
        }

        public TelemetryRecord GetLatest(string clientId)
        {
            if (!_store.TryGetValue(clientId, out var list))
                return null;

            lock (list)
            {
                return list.FirstOrDefault();
            }
        }
    }
}
