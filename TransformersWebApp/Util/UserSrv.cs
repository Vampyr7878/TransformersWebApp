using Konscious.Security.Cryptography;
using System;
using System.Security.Cryptography;
using System.Text;

namespace TransformersWebApp.Util
{
    public class UserSrv
    {
        public static (string hash, string salt) PasswordHash(string login, string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            var argon = new Argon2id(Encoding.UTF8.GetBytes($"{login}:{password}"))
            {
                Salt = salt,
                DegreeOfParallelism = 4,
                Iterations = 3,
                MemorySize = 1024 * 64
            };
            byte[] hash = argon.GetBytes(32);
            return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
        }

        public static bool VeriftyPassword(string login, string password, string hash, string salt)
        {
            var argon = new Argon2id(Encoding.UTF8.GetBytes($"{login}:{password}"))
            {
                Salt = Convert.FromBase64String(salt),
                DegreeOfParallelism = 4,
                Iterations = 3,
                MemorySize = 1024 * 64
            };
            byte[] result = argon.GetBytes(32);
            return CryptographicOperations.FixedTimeEquals(result, Convert.FromBase64String(hash));
        }
    }
}
