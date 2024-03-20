using Microsoft.AspNetCore.Identity;
using System;
using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;

namespace UsuarioLogin.Services
{
    public class PasswordHasher
    {
        public string HashPassword(string password)
        {
            using (var hasher = new Argon2id(Encoding.UTF8.GetBytes(password)))
            {
                hasher.Salt = GenerateSalt();
                hasher.DegreeOfParallelism = 8; // quantidade de threads
                hasher.MemorySize = 65536; // 64 MB
                hasher.Iterations = 4;
                string hashAndSalt = Convert.ToBase64String(hasher.GetBytes(64)) + "," + Convert.ToBase64String(hasher.Salt);
                return hashAndSalt;
            }
        }

        public bool VerifyPassword(string password, string hashedPassword, byte[] salt)
        {
            using (var hasher = new Argon2id(Encoding.UTF8.GetBytes(password)))
            {
                hasher.Salt = salt;
                hasher.DegreeOfParallelism = 8; // quantidade de threads
                hasher.MemorySize = 65536; // 64 MB
                hasher.Iterations = 4;
                byte[] generatedHashBytes = hasher.GetBytes(64);
                string generatedHash = Convert.ToBase64String(generatedHashBytes);
                return hashedPassword == generatedHash;
            }
        }

        private byte[] GenerateSalt()
        {
            var buffer = new byte[64];
            var rng = new System.Security.Cryptography.RNGCryptoServiceProvider();
            rng.GetBytes(buffer);
            return buffer;
        }
    }
}
