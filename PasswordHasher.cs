// PasswordHasher.cs  -  add to the ASM WinForms project (.NET Framework 4.8)
// Add this line to ASM.csproj <ItemGroup>:  <Compile Include="PasswordHasher.cs" />
//
// Stored format (matches the hashes written by ASM_Verification.sql, section 1):
//   PBKDF2-SHA256$<iterations>$<salt base64>$<hash base64>
//
// Usage in frmLogin (replace the current password comparison):
//   string stored = /* SELECT PasswordHash, IsActive FROM dbo.Employees WHERE Username = @u  (use SqlParameter) */;
//   bool ok = isActive && PasswordHasher.Verify(txtPassword.Text, stored);
//   // same error text for "unknown user" and "wrong password"
using System;
using System.Security.Cryptography;

namespace ASM
{
    public static class PasswordHasher
    {
        private const string Prefix = "PBKDF2-SHA256";
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int DefaultIterations = 600000;

        public static string Hash(string password, int iterations = DefaultIterations)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            byte[] hash = Derive(password, salt, iterations);
            return Prefix + "$" + iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        public static bool Verify(string password, string stored)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(stored)) return false;
            string[] p = stored.Split('$');
            if (p.Length != 4 || p[0] != Prefix) return false;
            int iterations;
            if (!int.TryParse(p[1], out iterations) || iterations < 1) return false;
            byte[] salt = Convert.FromBase64String(p[2]);
            byte[] expected = Convert.FromBase64String(p[3]);
            byte[] actual = Derive(password, salt, iterations);
            return FixedTimeEquals(expected, actual);
        }

        private static byte[] Derive(string password, byte[] salt, int iterations)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                return kdf.GetBytes(HashSize);
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
