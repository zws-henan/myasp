using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;
using myasp.Models;
using myasp.Services;

namespace myasp.Handlers
{
    public class KindEditorUpload : IHttpHandler, IRequiresSessionState
    {
        private const int MaxSizeBytes = 5 * 1024 * 1024;

        public bool IsReusable
        {
            get { return false; }
        }

        public void ProcessRequest(HttpContext context)
        {
            try
            {
                HandleUpload(context);
            }
            catch
            {
                WriteResult(context, 1, "图片上传处理失败，请检查文件后重试。", null);
            }
        }

        private void HandleUpload(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            context.Response.ContentEncoding = System.Text.Encoding.UTF8;
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);

            UserInfo currentUser = UserSession.GetApprovedCurrentUser();
            if (currentUser == null)
            {
                WriteResult(context, 1, "请先登录后再上传正文图片。", null);
                return;
            }

            if (string.Equals(context.Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase) == false)
            {
                WriteResult(context, 1, "请使用 POST 上传图片。", null);
                return;
            }

            HttpPostedFile file = context.Request.Files["imgFile"];
            if (file == null && context.Request.Files.Count > 0)
            {
                file = context.Request.Files[0];
            }

            if (file == null || file.ContentLength <= 0)
            {
                WriteResult(context, 1, "没有选择图片文件。", null);
                return;
            }

            if (file.ContentLength > MaxSizeBytes)
            {
                WriteResult(context, 1, "图片大小不能超过 5MB。", null);
                return;
            }

            string ext = (Path.GetExtension(file.FileName) ?? string.Empty).ToLowerInvariant();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".gif")
            {
                WriteResult(context, 1, "仅支持 JPG、JPEG、PNG 或 GIF 图片。", null);
                return;
            }

            string mime = (file.ContentType ?? string.Empty).ToLowerInvariant();
            if (mime != "image/jpeg" && mime != "image/png" && mime != "image/gif")
            {
                WriteResult(context, 1, "文件类型不是有效的图片格式。", null);
                return;
            }

            byte[] bytes;
            using (var ms = new MemoryStream())
            {
                file.InputStream.CopyTo(ms);
                bytes = ms.ToArray();
            }

            try
            {
                using (var ms = new MemoryStream(bytes))
                using (Image img = Image.FromStream(ms, true, true))
                {
                    Guid format = img.RawFormat.Guid;
                    if (img.Width <= 0 || img.Height <= 0 ||
                        (format != ImageFormat.Jpeg.Guid && format != ImageFormat.Png.Guid && format != ImageFormat.Gif.Guid))
                    {
                        WriteResult(context, 1, "图片格式校验未通过。", null);
                        return;
                    }
                }
            }
            catch
            {
                WriteResult(context, 1, "文件不是可识别的图片。", null);
                return;
            }

            string folderName = DateTime.Now.ToString("yyyyMMdd");
            string virtualDir = "/Uploads/kindeditor/" + folderName;
            string physicalDir = context.Server.MapPath("~" + virtualDir);
            Directory.CreateDirectory(physicalDir);
            string fileName = Guid.NewGuid().ToString("N") + (ext == ".jpeg" ? ".jpg" : ext);
            File.WriteAllBytes(Path.Combine(physicalDir, fileName), bytes);

            WriteResult(context, 0, string.Empty, virtualDir + "/" + fileName);
        }

        private static void WriteResult(HttpContext context, int error, string message, string url)
        {
            var data = new Dictionary<string, object>
            {
                { "error", error },
                { "message", message ?? string.Empty }
            };
            if (!string.IsNullOrEmpty(url))
            {
                data["url"] = url;
            }

            context.Response.Write(new JavaScriptSerializer().Serialize(data));
        }
    }
}
