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

        public static string SanitizeRichTextHtml(string html)
        {
            string result = html ?? string.Empty;
            result = Regex.Replace(result, @"<(script|iframe|object|embed|style)\b[^>]*>[\s\S]*?</\s*\1\s*>", string.Empty, RegexOptions.IgnoreCase);
            result = Regex.Replace(result, @"<(script|iframe|object|embed|style)\b[^>]*?/?>", string.Empty, RegexOptions.IgnoreCase);
            result = Regex.Replace(result, @"\son[a-zA-Z]+\s*=\s*(""[^""]*""|'[^']*'|[^\s>]+)", string.Empty, RegexOptions.IgnoreCase);
            result = Regex.Replace(result, @"(href|src)\s*=\s*([""'\s]*)(javascript|vbscript)\s*:", "$1=$2#", RegexOptions.IgnoreCase);
            return result.Trim();
        }

        public static string FormatArticleBodyForDisplay(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return string.Empty;
            }

            if (Regex.IsMatch(content, @"<[a-zA-Z][^>]*>"))
            {
                return SanitizeRichTextHtml(content);
            }

            string encoded = System.Web.HttpUtility.HtmlEncode(content);
            return Regex.Replace(encoded, @"\r\n|\r|\n", "<br />");
        }

        public static bool IsValidPassword(string password)
        {
            return !string.IsNullOrEmpty(password) &&
                   Regex.IsMatch(password, @"^(?=.*[A-Za-z])(?=.*\d)[^\s]{6,32}$");
        }
    }
}
