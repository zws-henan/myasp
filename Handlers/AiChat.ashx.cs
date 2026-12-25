using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;
using myasp.Models;
using myasp.Services;

namespace myasp.Handlers
{
    /// <summary>
    /// AI 助手同源代理：接收前端 { query, k, ... }，转发 FastAPI /search（[{ id, score, snippet }]），
    /// 统一包装为 { success, answer, results: [{ id, title, score, snippet }], resultsLabel }。
    /// </summary>
    public class AiChat : IHttpHandler, IRequiresSessionState
    {
        private const string DefaultSearchUrl = "http://127.0.0.1:8000/search";

        public bool IsReusable
        {
            get { return false; }
        }

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            context.Response.Charset = "utf-8";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);

            if (!string.Equals(context.Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 405;
                WriteJson(context, new { success = false, message = "请使用 POST 请求。" });
                return;
            }

            UserInfo currentUser = UserSession.GetApprovedCurrentUser();
            if (currentUser == null)
            {
                WriteJson(context, new { success = false, message = "登录状态已失效，请重新登录后再使用 AI 助手。" });
                return;
            }

            string query;
            int topK;
            if (!TryParseRequest(context.Request, out query, out topK))
            {
                WriteJson(context, new { success = false, message = "请输入有效的检索问题（1–500 字）。" });
                return;
            }

            string searchUrl = ConfigurationManager.AppSettings["AiRagSearchUrl"];
            if (string.IsNullOrWhiteSpace(searchUrl))
            {
                searchUrl = DefaultSearchUrl;
            }

            try
            {
                var fastApiItems = ForwardSearch(searchUrl.Trim(), query, topK);
                var results = new List<Dictionary<string, object>>();
                foreach (Dictionary<string, object> item in fastApiItems)
                {
                    if (!item.ContainsKey("id") || item["id"] == null)
                    {
                        continue;
                    }
                    int id = Convert.ToInt32(item["id"]);
                    if (id <= 0)
                    {
                        continue;
                    }

                    double score = 0;
                    if (item.ContainsKey("score") && item["score"] != null)
                    {
                        double.TryParse(Convert.ToString(item["score"], System.Globalization.CultureInfo.InvariantCulture),
                            System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out score);
                    }

                    string rawSnippet = item.ContainsKey("snippet") && item["snippet"] != null
                        ? Convert.ToString(item["snippet"])
                        : string.Empty;

                    string title;
                    string body;
                    SplitSnippet(rawSnippet, id, out title, out body);

                    results.Add(new Dictionary<string, object>
                    {
                        { "id", id },
                        { "title", title },
                        { "score", score },
                        { "snippet", body }
                    });
                }

                string answer = results.Count > 0
                    ? "为你从知识库中检索到 " + results.Count + " 篇语义相关的日志，点击卡片可查看详情："
                    : "没有找到语义相近的日志，可以换个关键词再试试。";

                WriteJson(context, new
                {
                    success = true,
                    answer = answer,
                    results = results,
                    resultsLabel = "语义检索相关文章"
                });
            }
            catch (WebException ex)
            {
                string message;
                string detail = ReadWebErrorDetail(ex.Response);
                if (ex.Status == WebExceptionStatus.Timeout)
                {
                    message = "RAG 检索请求超时，请稍后重试。";
                }
                else if (!string.IsNullOrEmpty(detail))
                {
                    message = "RAG 检索服务返回错误：" + detail;
                }
                else
                {
                    message = "暂时无法连接 RAG 检索服务（" + searchUrl.Trim() + "），请确认 FastAPI 服务已启动。";
                }
                WriteJson(context, new { success = false, message = message });
            }
            catch (Exception)
            {
                WriteJson(context, new { success = false, message = "AI 检索接口处理异常，请稍后重试。" });
            }
        }

        private static bool TryParseRequest(HttpRequest request, out string query, out int topK)
        {
            query = string.Empty;
            topK = 5;
            try
            {
                string body;
                using (var reader = new StreamReader(request.InputStream, Encoding.UTF8, true))
                {
                    body = reader.ReadToEnd();
                }
                if (string.IsNullOrWhiteSpace(body))
                {
                    return false;
                }

                var serializer = new JavaScriptSerializer();
                var data = serializer.Deserialize<Dictionary<string, object>>(body);
                if (data == null || !data.ContainsKey("query") || data["query"] == null)
                {
                    return false;
                }

                query = Convert.ToString(data["query"]).Trim();
                if (query.Length == 0 || query.Length > 500)
                {
                    return false;
                }

                if (data.ContainsKey("k") && data["k"] != null)
                {
                    int parsed;
                    if (int.TryParse(Convert.ToString(data["k"]), out parsed) && parsed > 0)
                    {
                        topK = Math.Min(50, parsed);
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static List<Dictionary<string, object>> ForwardSearch(string url, string query, int topK)
        {
            string payload = new JavaScriptSerializer().Serialize(new { query = query, k = topK });
            byte[] bytes = Encoding.UTF8.GetBytes(payload);

            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/json; charset=utf-8";
            request.Accept = "application/json";
            request.ContentLength = bytes.Length;
            request.Timeout = 25000;
            request.ReadWriteTimeout = 25000;
            request.KeepAlive = false;
            request.Proxy = null;
            ServicePointManager.Expect100Continue = false;

            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(bytes, 0, bytes.Length);
            }

            using (var response = (HttpWebResponse)request.GetResponse())
            using (var stream = response.GetResponseStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            {
                string json = reader.ReadToEnd();
                var serializer = new JavaScriptSerializer { MaxJsonLength = 10 * 1024 * 1024 };
                return serializer.Deserialize<List<Dictionary<string, object>>>(json)
                    ?? new List<Dictionary<string, object>>();
            }
        }

        private static void SplitSnippet(string raw, int id, out string title, out string body)
        {
            string normalized = (raw ?? string.Empty).Replace("\r\n", "\n");
            int newlineIndex = normalized.IndexOf('\n');
            string rawTitle = newlineIndex >= 0 ? normalized.Substring(0, newlineIndex) : normalized;
            string rawBody = newlineIndex >= 0 ? normalized.Substring(newlineIndex + 1) : string.Empty;

            title = CleanPlainText(rawTitle, 80);
            if (string.IsNullOrEmpty(title))
            {
                title = "日志 #" + id;
            }
            body = CleanPlainText(rawBody, 100);
        }

        private static string CleanPlainText(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }
            string plain = Regex.Replace(text, "<[^>]+>", " ");
            plain = HttpUtility.HtmlDecode(plain);
            plain = Regex.Replace(plain, @"\s+", " ").Trim();
            return plain.Length > maxLength ? plain.Substring(0, maxLength) + "…" : plain;
        }

        private static string ReadWebErrorDetail(WebResponse response)
        {
            if (response == null)
            {
                return null;
            }
            try
            {
                using (response)
                using (Stream stream = response.GetResponseStream())
                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    string body = reader.ReadToEnd();
                    if (string.IsNullOrWhiteSpace(body))
                    {
                        return null;
                    }
                    try
                    {
                        var data = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(body);
                        if (data != null && data.ContainsKey("detail") && data["detail"] != null && data["detail"] is string)
                        {
                            string detail = Convert.ToString(data["detail"]);
                            return detail.Length > 160 ? detail.Substring(0, 160) + "…" : detail;
                        }
                    }
                    catch
                    {
                        // 非预期 JSON 时不回显原始堆栈内容
                    }
                    return null;
                }
            }
            catch
            {
                return null;
            }
        }

        private static void WriteJson(HttpContext context, object payload)
        {
            context.Response.Write(new JavaScriptSerializer().Serialize(payload));
        }
    }
}
