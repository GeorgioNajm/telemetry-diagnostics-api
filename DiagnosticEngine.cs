namespace TelemetryApi
{
    public static class DiagnosticEngine
    {
        public static string Evaluate(TelemetryRecord r)
        {
            if (r.CpuUsage > 85 || r.MemoryUsage > 90)
                return "High Resource Usage";

            if (r.DiskErrors > 5)
                return "Disk Issues Detected";

            if (r.NetworkLatency > 200)
                return "Network Latency High";

            return "Normal";
        }
    }
}
