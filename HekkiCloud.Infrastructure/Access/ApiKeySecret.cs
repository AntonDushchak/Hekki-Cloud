using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace HekkiCloud.Infrastructure.Access
{
    public static class ApiKeySecret
    {
        public static NewApiKeySecret New()
        {
            var key = $"hk_{Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32))}";
            var prefix = key.Substring(0, 12);
            var hash = Hash(key);
            return new NewApiKeySecret(key, prefix, hash);
        }

        public static string Hash(string key)
        {
            return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
        }
    }
    public record NewApiKeySecret(string Key, string Prefix, string Hash);
}
