using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Security
{
    public class PasswordHasher : IPasswordHashingService
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 10000;

        private readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA512;

        public (string hash, string salt) Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);

            string hashHex = Convert.ToHexString(hash);
            string saltHex = Convert.ToHexString(salt);

            return (hashHex, saltHex);
        }
        // Xác minh mật khẩu
        public bool Verify(string password,string hashedPassword, string salt)
        {
            byte[] saltBytes = Convert.FromHexString(salt);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, Iterations, Algorithm, HashSize);
            return hashedPassword.Equals(Convert.ToHexString(hash));
        }
    }
}
