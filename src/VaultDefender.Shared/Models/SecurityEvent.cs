namespace VaultDefender.Shared.Models;

public class SecurityEvent
{
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string ProcessName { get; set; } = "";
    public int ProcessId { get; set; }
    public string FilePath { get; set; } = "";
    public string Operation { get; set; } = "";
    public string Action { get; set; } = "";
}
