using System.Web;
using System.Web.Script.Serialization;
using myasp.DAL;
using myasp.Services;

namespace myasp.Handlers
{
    public class CheckAccount : IHttpHandler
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

            string account = (context.Request["account"] ?? string.Empty).Trim();
            bool available;
            string message;

            if (!SecurityHelper.IsValidAccount(account))
            {
                available = false;
                message = "需为 2–30 位中文、字母、数字或下划线";
            }
            else if (new UserRepository().AccountExists(account))
            {
                available = false;
                message = "该账号已被使用";
            }
            else
            {
                available = true;
                message = "账号可用";
            }

            string json = new JavaScriptSerializer().Serialize(new
            {
                available = available,
                message = message
            });
            context.Response.Write(json);
        }
    }
}
