using System;
using System.Web;
using System.Web.UI;
using myasp.DAL;
using myasp.Models;
using myasp.Services;

namespace myasp
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            if (UserSession.GetApprovedCurrentUser() != null)
            {
                Response.Redirect(GetRedirectUrl(), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (string.Equals(Request.QueryString["registered"], "1", StringComparison.Ordinal))
            {
                ShowMessage("注册成功！账号当前为未审核状态，管理员审核通过后即可登录。", "alert alert-success");
            }
            else if (string.Equals(Request.QueryString["signedOut"], "1", StringComparison.Ordinal))
            {
                ShowMessage("你已安全退出登录。", "alert alert-info");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string account = (txtAccount.Text ?? string.Empty).Trim();
            string password = txtPassword.Text ?? string.Empty;
            string captcha = (txtCaptcha.Text ?? string.Empty).Trim();
            string sessionCaptcha = Convert.ToString(Session["LoginCaptcha"]);
            Session.Remove("LoginCaptcha");

            if (!chkTerms.Checked)
            {
                Fail("请先阅读并勾选服务条款。");
                return;
            }

            if (string.IsNullOrEmpty(account) || string.IsNullOrEmpty(password))
            {
                Fail("请输入账号和密码。");
                return;
            }

            if (string.IsNullOrEmpty(sessionCaptcha) ||
                !string.Equals(sessionCaptcha, captcha, StringComparison.OrdinalIgnoreCase))
            {
                txtCaptcha.Text = string.Empty;
                Fail("验证码错误或已过期，请重新输入。");
                return;
            }

            UserInfo user = new UserRepository().GetUserByAccount(account);
            string inputHash = SecurityHelper.ComputeMd5(password);
            if (user == null || !string.Equals(user.PasswordHash, inputHash, StringComparison.OrdinalIgnoreCase))
            {
                Fail("账号或密码错误。");
                return;
            }

            if (!user.IsApproved)
            {
                Fail("该账号尚未审核，审核通过后才能登录论坛。");
                return;
            }

            user.LoginCount = new UserRepository().IncrementLoginCount(user.Id);
            UserSession.SignIn(user, chkRemember.Checked);

            Response.Redirect(GetRedirectUrl(), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private string GetRedirectUrl()
        {
            string returnUrl = Request.QueryString["ReturnUrl"];
            if (!string.IsNullOrWhiteSpace(returnUrl) &&
                returnUrl.StartsWith("/", StringComparison.Ordinal) &&
                !returnUrl.StartsWith("//", StringComparison.Ordinal) &&
                !returnUrl.StartsWith("/\\", StringComparison.Ordinal) &&
                !returnUrl.StartsWith("/Login", StringComparison.OrdinalIgnoreCase))
            {
                return returnUrl;
            }

            return "Index.aspx";
        }

        private void Fail(string message)
        {
            txtCaptcha.Text = string.Empty;
            ShowMessage(message, "alert alert-error");
            ClientScript.RegisterStartupScript(GetType(), "refreshCaptcha", "window.refreshCaptchaOnServer();", true);
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = cssClass;
            pnlMessage.Visible = true;
        }
    }
}
