namespace Com2Com.Models;

public class LogEntry
{
    public DateTime Timestamp { get; set; }
    public string Direction { get; set; } = string.Empty;
    public string DataHex { get; set; } = string.Empty;
    public string DataAscii { get; set; } = string.Empty;
}
