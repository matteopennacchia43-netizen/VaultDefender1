namespace VaultDefender.Shared.Models;

public class VaultRule
{
    public string Id { get; set; } = "";
    public string Path { get; set; } = "";
    public bool ProtectDelete { get; set; }
    public bool ProtectWrite { get; set; }
    public bool ProtectRename { get; set; }
    public bool ProtectOverwrite { get; set; }
    public bool AllowRead { get; set; } = true;
    public bool Enabled { get; set; } = true;
}
