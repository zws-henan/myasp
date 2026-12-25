using System;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;
using myasp.DAL;
using myasp.Models;
using myasp.Services;

namespace myasp.Handlers
{
    public class ToggleLike : IHttpHandler, IRequiresSessionState
    {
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
                WriteJson(context, new { success = false, message = "请使用 POST 请求提交点赞。" });
                return;
            }

            UserInfo currentUser = UserSession.GetApprovedCurrentUser();
            if (currentUser == null)
            {
                WriteJson(context, new { success = false, message = "登录状态已失效，请重新登录后再点赞。" });
                return;
            }

            int articleId;
            if (!int.TryParse(context.Request.Form["articleId"], out articleId) || articleId <= 0)
            {
                WriteJson(context, new { success = false, message = "日志参数无效。" });
                return;
            }

            try
            {
                LikeToggleResult result = new LikeRepository().Toggle(articleId, currentUser.Id);
                WriteJson(context, new
                {
                    success = result.Success,
                    isLiked = result.IsLiked,
                    likesCount = result.LikesCount,
                    message = result.Message
                });
            }
            catch
            {
                WriteJson(context, new { success = false, isLiked = false, likesCount = 0, message = "点赞操作失败，请稍后重试。" });
            }
        }

        private static void WriteJson(HttpContext context, object payload)
        {
            context.Response.Write(new JavaScriptSerializer().Serialize(payload));
        }
    }
}
