using System;
using System.Security.Cryptography;
using Food_Ordering_and_Kitchen_Queue_System.Interfaces;

namespace Food_Ordering_and_Kitchen_Queue_System.Helpers
{
    /// <summary>
    /// Passwords are never stored. Only a salted PBKDF2 hash is kept, written as
    /// "iterations.salt.hash".
    /// </summary>
    public class PasswordHasher : IPasswordHasher
    {
        private const int Iterations = 100000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public string Hash(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }

            byte[] hash = Derive(password, salt, Iterations);
            return Iterations + "." + Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash);
        }

        public bool Verify(string password, string storedHash)
        {
            string[] parts = storedHash.Split('.');
            byte[] expected = Convert.FromBase64String(parts[2]);
            byte[] actual = Derive(password, Convert.FromBase64String(parts[1]), int.Parse(parts[0]));

            int difference = expected.Length ^ actual.Length;
            for (int i = 0; i < expected.Length && i < actual.Length; i++)
            {
                difference |= expected[i] ^ actual[i];
            }
            return difference == 0;
        }

        private static byte[] Derive(string password, byte[] salt, int iterations)
        {
            using (var deriver = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                return deriver.GetBytes(HashSize);
            }
        }
    }
}
