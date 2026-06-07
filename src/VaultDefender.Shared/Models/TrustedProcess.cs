namespace VaultDefender.Shared.Models;

public class TrustedProcess
{
    public string Name { get; set; } = "";
    public string Path { get; set; } = "";
    public string Sha256 { get; set; } = "";
    public bool CanWrite { get; set; }
    public bool CanDelete { get; set; }
}
