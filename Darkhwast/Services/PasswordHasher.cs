using System.Security.Cryptography;

namespace Darkhwast.Services
{
    /// <summary>
    /// Provides secure password hashing and verification using PBKDF2/SHA256.
    /// </summary>
    public static class PasswordHasher
    {
        private const int SaltSize = 16; // 128-bit salt
        private const int HashSize = 32; // 256-bit hash
        private const int Iterations = 100000;

        /// <summary>
        /// Hashes a plain-text password with a random salt.
        /// Returns a Base64 string containing salt + hash.
        /// </summary>
        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize
            );

            // Combine salt and hash into one array
            byte[] combined = new byte[SaltSize + HashSize];
            Array.Copy(salt, 0, combined, 0, SaltSize);
            Array.Copy(hash, 0, combined, SaltSize, HashSize);

            return Convert.ToBase64String(combined);
        }

        /// <summary>
        /// Verifies a plain-text password against a stored hash.
        /// </summary>
        public static bool Verify(string password, string storedHash)
        {
            byte[] combined = Convert.FromBase64String(storedHash);
            byte[] salt = new byte[SaltSize];
            byte[] storedHashBytes = new byte[HashSize];

            Array.Copy(combined, 0, salt, 0, SaltSize);
            Array.Copy(combined, SaltSize, storedHashBytes, 0, HashSize);

            byte[] computedHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize
            );

            return CryptographicOperations.FixedTimeEquals(computedHash, storedHashBytes);
        }
    }
}
