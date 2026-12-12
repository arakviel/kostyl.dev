using System.Security.Cryptography;
using System.Text;

namespace CodeVerifier.Verification;

// Власний код для SMS-резерву: там немає сервісу, який перевірив би його за нас
public static class OwnCode
{
    public static string Create(int length) =>
        RandomNumberGenerator.GetInt32((int)Math.Pow(10, length)).ToString($"D{length}");

    public static string Hash(Guid verificationId, string code) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{verificationId:N}:{code}")));

    public static bool Matches(Guid verificationId, string code, string hash) =>
        CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(Hash(verificationId, code)),
            Encoding.ASCII.GetBytes(hash));
}
