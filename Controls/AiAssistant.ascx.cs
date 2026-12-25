using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Web.UI;
using myasp.DAL;
using myasp.Models;

namespace myasp.Controls
{
    public partial class AiAssistant : UserControl
    {
        protected string DemoSeedJson { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            var demoArticles = new List<Dictionary<string, object>>();
            foreach (ArticleListItem article in new ArticleRepository().GetPagedArticles(0, 4))
            {
                demoArticles.Add(new Dictionary<string, object>
                {
                    { "id", article.Id },
                    { "title", article.Title ?? string.Empty },
                    { "snippet", MakeSnippet(article.Content) },
                    { "score", null }
                });
            }

            string mode = ConfigurationManager.AppSettings["AiAssistantMode"] ?? "static";
            string endpoint = ConfigurationManager.AppSettings["AiAssistantEndpoint"] ?? "/Handlers/AiChat.ashx";
            string json = new JavaScriptSerializer().Serialize(new
            {
                mode = string.IsNullOrWhiteSpace(mode) ? "static" : mode,
                endpoint = string.IsNullOrWhiteSpace(endpoint) ? "/Handlers/AiChat.ashx" : endpoint,
                topK = 5,
                articles = demoArticles
            });

            DemoSeedJson = json.Replace("<", "\\u003c").Replace("\u2028", "\\u2028").Replace("\u2029", "\\u2029");
        }

        private static string MakeSnippet(string content)
        {
            string plain = Regex.Replace(content ?? string.Empty, "<[^>]+>", " ");
            plain = System.Net.WebUtility.HtmlDecode(plain);
            plain = Regex.Replace(plain, @"\s+", " ").Trim();
            return plain.Length > 70 ? plain.Substring(0, 70) + "…" : plain;
        }
    }
}
