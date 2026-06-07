using System.Security.Cryptography;

namespace VaultDefender.Service;

public class ProcessTrustManager
{
    public static string CalculateSha256(string filePath)
    {
        using FileStream stream = File.OpenRead(filePath);
        byte[] hash = SHA256.HashData(stream);
        return Convert.ToHexString(hash);
    }
}
