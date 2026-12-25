using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace myasp.Services
{
    public static class SecurityHelper
    {
        public static string ComputeMd5(string plainText)
        {
            using (var md5 = MD5.Create())
            {
                byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(plainText ?? string.Empty));
                var builder = new StringBuilder(bytes.Length * 2);
                foreach (byte item in bytes)
                {
                    builder.Append(item.ToString("x2"));
                }

                return builder.ToString();
            }
        }

        public static bool IsValidAccount(string account)
        {
            return !string.IsNullOrWhiteSpace(account) &&
                   Regex.IsMatch(account, @"^[\u4e00-\u9fa5A-Za-z0-9_]{2,30}$");
        }

        public static bool IsValidPassword(string password)
        {
            return !string.IsNullOrEmpty(password) &&
                   Regex.IsMatch(password, @"^(?=.*[A-Za-z])(?=.*\d)[^\s]{6,32}$");
        }
    }
}
