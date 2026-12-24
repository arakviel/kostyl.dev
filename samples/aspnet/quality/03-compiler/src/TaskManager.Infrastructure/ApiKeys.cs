using System.Security.Cryptography;
using System.Text;

namespace TaskManager.Infrastructure;

public static class ApiKeys
{
    public static string Hash(string key)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
    }
}
