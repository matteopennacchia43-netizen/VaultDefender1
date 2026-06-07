namespace VaultDefender.Shared.Protocol;

public class VaultCommand
{
    public string Command { get; set; } = "";
    public string TargetPath { get; set; } = "";
    public string PayloadJson { get; set; } = "";
}
