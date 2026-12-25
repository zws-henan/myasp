using System;
using System.Web.UI;
using myasp.Models;
using myasp.Services;

namespace myasp
{
    public partial class Index : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UserInfo user = UserSession.GetApprovedCurrentUser();
            if (user == null)
            {
                if (!IsPostBack)
                {
                    Response.Redirect("Login.aspx?ReturnUrl=" + Server.UrlEncode("Index.aspx"), false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                return;
            }

            if (!IsPostBack)
            {
                profileAvatar.Src = ResolveUrl("~/" + UserSession.NormalizeAvatar(user.ImageUrl));
                lblAccount.Text = Server.HtmlEncode(user.Account);
                lblUserId.Text = user.Id.ToString();
                lblRole.Text = user.IsManager ? "管理员" : "普通用户";
                lblLoginCount.Text = user.LoginCount.ToString();
                lblCreateTime.Text = user.CreateTime.HasValue ? user.CreateTime.Value.ToString("yyyy-MM-dd HH:mm") : "-";
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            UserSession.SignOut();
            Response.Redirect("Login.aspx?signedOut=1", true);
        }
    }
}
