using System;

namespace myasp.Models
{
    public static class ArticleCategories
    {
        public const string Default = "技术编程";

        public static readonly string[] All =
        {
            "技术编程",
            "校园学习",
            "新闻资讯",
            "文体生活",
            "系统帮助"
        };

        public static string Normalize(string category)
        {
            string value = (category ?? string.Empty).Trim();
            foreach (string item in All)
            {
                if (string.Equals(item, value, StringComparison.Ordinal))
                {
                    return item;
                }
            }
            return Default;
        }
    }
}
