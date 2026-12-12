using System.Security.Cryptography;
using System.Text;

namespace CodeVerifier.Gateway;

public static class GatewaySignature
{
    // signature = HEX( HMAC-SHA256( timestamp + "\n" + body, SHA256(apiToken) ) )
    public static string Compute(string apiToken, string timestamp, byte[] body)
    {
        var key = SHA256.HashData(Encoding.UTF8.GetBytes(apiToken));
        byte[] data = [.. Encoding.UTF8.GetBytes(timestamp + "\n"), .. body];
        return Convert.ToHexStringLower(HMACSHA256.HashData(key, data));
    }

    public static bool IsValid(string apiToken, string timestamp, byte[] body, string signature) =>
        CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(Compute(apiToken, timestamp, body)),
            Encoding.ASCII.GetBytes(signature));
}
