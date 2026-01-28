using System;

namespace TelemetryApi
{
    public class TelemetryRecord
    {
        public string ClientId { get; set; }
        public DateTime Timestamp { get; set; }
        public double CpuUsage { get; set; }
        public double MemoryUsage { get; set; }
        public int DiskErrors { get; set; }
        public int NetworkLatency { get; set; }

        public bool IsValid()
        {
            if (string.IsNullOrEmpty(ClientId))
                return false;

            if (CpuUsage < 0 || CpuUsage > 100)
                return false;

            if (MemoryUsage < 0 || MemoryUsage > 100)
                return false;

            if (DiskErrors < 0)
                return false;

            if (NetworkLatency < 0)
                return false;

            if (Timestamp > DateTime.UtcNow.AddMinutes(5))
                return false;

            return true;
        }
    }
}
