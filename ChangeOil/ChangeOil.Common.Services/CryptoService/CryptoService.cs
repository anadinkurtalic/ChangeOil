using System.Security.Cryptography;
using System.Text;

namespace ChangeOil.Common.Services.CryptoService
{
    public class CryptoService : ICryptoService
    {
        public string GenerateHash(string password, string salt)
        {
            using var pbkdf2 = new Rfc2898DeriveBytes(password, Encoding.UTF8.GetBytes(salt), 10000, HashAlgorithmName.SHA256);
            return Convert.ToBase64String(pbkdf2.GetBytes(20));
        }

        public string GenerateSalt()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
        }

        public bool Verify(string hash, string salt, string password)
        {
            return hash == GenerateHash(password, salt);
        }
    }
}
