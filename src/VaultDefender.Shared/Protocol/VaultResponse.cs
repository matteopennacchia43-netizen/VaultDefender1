namespace VaultDefender.Shared.Protocol;

public class VaultResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public string PayloadJson { get; set; } = "";
}
