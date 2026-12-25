using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace myasp.Services
{
    /// <summary>
    /// 日志发布/修改/删除后同步 FastAPI 向量库。
    /// 同步失败只写 Trace 警告，不影响网站数据库事务结果。
    /// </summary>
    public static class VectorSyncHelper
    {
        public static bool UpsertArticle(int articleId, string title, string content)
        {
            if (articleId <= 0)
            {
                return false;
            }

            string url = ConfigurationManager.AppSettings["AiRagUpsertUrl"];
            if (string.IsNullOrWhiteSpace(url))
            {
                url = "http://127.0.0.1:8000/article/upsert";
            }

            return PostJson(url, new
            {
                id = articleId,
                title = title ?? string.Empty,
                content = content ?? string.Empty
            });
        }

        public static bool DeleteArticles(IEnumerable<int> articleIds)
        {
            var ids = new List<int>();
            if (articleIds != null)
            {
                foreach (int id in articleIds)
                {
                    if (id > 0 && !ids.Contains(id))
                    {
                        ids.Add(id);
                    }
                }
            }

            if (ids.Count == 0)
            {
                return true;
            }

            string url = ConfigurationManager.AppSettings["AiRagDeleteUrl"];
            if (string.IsNullOrWhiteSpace(url))
            {
                url = "http://127.0.0.1:8000/article/delete";
            }

            return PostJson(url, new { ids = ids });
        }

        private static bool PostJson(string url, object payload)
        {
            try
            {
                byte[] bytes = Encoding.UTF8.GetBytes(new JavaScriptSerializer().Serialize(payload));
                var request = (HttpWebRequest)WebRequest.Create(url.Trim());
                request.Method = "POST";
                request.ContentType = "application/json; charset=utf-8";
                request.Accept = "application/json";
                request.ContentLength = bytes.Length;
                request.Timeout = 8000;
                request.ReadWriteTimeout = 8000;
                request.KeepAlive = false;
                request.Proxy = null;
                ServicePointManager.Expect100Continue = false;

                using (Stream stream = request.GetRequestStream())
                {
                    stream.Write(bytes, 0, bytes.Length);
                }

                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    string body = reader.ReadToEnd();
                    var data = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(body);
                    return data != null && data.ContainsKey("status") && Convert.ToString(data["status"]) == "ok";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning("向量库增量同步失败：" + ex.Message);
                return false;
            }
        }
    }
}
