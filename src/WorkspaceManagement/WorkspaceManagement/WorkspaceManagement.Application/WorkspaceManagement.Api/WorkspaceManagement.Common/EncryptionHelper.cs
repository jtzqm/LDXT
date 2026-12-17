using System.Security.Cryptography;
using System.Text;

namespace WorkspaceManagement.Common
{
    /// <summary>
    /// 密码哈希工具。
    /// 新格式：PBKDF2$迭代次数$盐(Base64)$哈希(Base64)
    /// 旧格式：32 位小写十六进制 MD5（仅用于兼容存量数据，登录成功后会自动升级）
    /// </summary>
    public class EncryptionHelper
    {
        private const string Pbkdf2Prefix = "PBKDF2$";
        // 实测：本机 60 万次迭代单次约 0.8 秒，登录体验与 CPU 开销都过高。
        // 21 万次约 0.28 秒，仍远高于旧 MD5，且校验时迭代次数从哈希串读取，后续可平滑再提高。
        private const int Pbkdf2Iterations = 210000;
        private const int SaltSize = 16;
        private const int KeySize = 32;

        /// <summary>
        /// 生成新的密码哈希（PBKDF2-HMAC-SHA256，随机盐）。
        /// </summary>
        public static string HashPassword(string? password)
        {
            if (password == null)
            {
                throw new ArgumentNullException(nameof(password));
            }

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Pbkdf2Iterations,
                HashAlgorithmName.SHA256,
                KeySize);

            return $"{Pbkdf2Prefix}{Pbkdf2Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(key)}";
        }

        /// <summary>
        /// 校验密码。兼容旧的 MD5 记录，便于存量用户在登录成功后平滑升级。
        /// </summary>
        public static bool VerifyPassword(string? password, string? storedHash)
        {
            if (password == null || string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            if (storedHash.StartsWith(Pbkdf2Prefix, StringComparison.Ordinal))
            {
                return VerifyPbkdf2(password, storedHash);
            }

            if (storedHash.Length == 32 && IsHex(storedHash))
            {
                byte[] actual = Encoding.ASCII.GetBytes(ComputeLegacyMd5(password));
                byte[] expected = Encoding.ASCII.GetBytes(storedHash.ToLowerInvariant());
                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }

            return false;
        }

        /// <summary>
        /// 判断该哈希是否需要升级到新的 PBKDF2 格式。
        /// </summary>
        public static bool NeedsRehash(string? storedHash)
        {
            return !string.IsNullOrEmpty(storedHash)
                   && !storedHash.StartsWith(Pbkdf2Prefix, StringComparison.Ordinal);
        }

        private static bool VerifyPbkdf2(string password, string storedHash)
        {
            string[] parts = storedHash.Split('$');
            if (parts.Length != 4)
            {
                return false;
            }

            if (!int.TryParse(parts[1], out int iterations) || iterations <= 0)
            {
                return false;
            }

            try
            {
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);
                if (expected.Length == 0 || salt.Length == 0)
                {
                    return false;
                }

                byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    expected.Length);

                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static bool IsHex(string value)
        {
            foreach (char c in value)
            {
                bool isHex = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
                if (!isHex)
                {
                    return false;
                }
            }

            return true;
        }

        private static string ComputeLegacyMd5(string cleartext)
        {
            cleartext = cleartext.Trim();
            using MD5 md5Provider = MD5.Create();
            byte[] hashBytes = md5Provider.ComputeHash(Encoding.UTF8.GetBytes(cleartext));
            var builder = new StringBuilder();
            for (int i = 0; i < hashBytes.Length; i++)
            {
                builder.Append(hashBytes[i].ToString("x2"));
            }

            return builder.ToString();
        }

        /// <summary>
        /// 旧的无盐 MD5，仅保留用于校验历史数据，禁止用于新增或修改密码。
        /// </summary>
        [Obsolete("MD5 无盐哈希已不安全，请改用 HashPassword。")]
        public static string MD5Encrypt(string cleartext)
        {
            return ComputeLegacyMd5(cleartext);
        }
    }
}
