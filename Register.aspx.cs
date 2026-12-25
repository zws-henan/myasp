using System;
using System.Web.UI;
using myasp.DAL;
using myasp.Services;

namespace myasp
{
    public partial class Register : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string account = (txtAccount.Text ?? string.Empty).Trim();
            string password = txtPassword.Text ?? string.Empty;
            string confirmPassword = txtConfirmPassword.Text ?? string.Empty;

            if (!chkTerms.Checked)
            {
                ShowError("请先阅读并同意服务条款。");
                return;
            }

            if (!SecurityHelper.IsValidAccount(account))
            {
                ShowError("姓名（账号）需为 2–30 位中文、字母、数字或下划线，且不能为空。");
                return;
            }

            if (!SecurityHelper.IsValidPassword(password))
            {
                ShowError("密码需为 6–32 位非空白字符，且同时包含英文字母和数字。");
                return;
            }

            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
            {
                ShowError("两次输入的密码不一致。");
                return;
            }

            var repository = new UserRepository();
            if (repository.AccountExists(account))
            {
                ShowError("该姓名（账号）已被使用，请换一个试试。");
                return;
            }

            AvatarSaveResult avatarResult = AvatarUploadHelper.SaveAvatar(fileAvatar.PostedFile, Server.MapPath("~/"));
            if (!avatarResult.Success)
            {
                ShowError(avatarResult.ErrorMessage);
                return;
            }

            try
            {
                repository.CreateUser(account, SecurityHelper.ComputeMd5(password), avatarResult.RelativeUrl);
            }
            catch (DuplicateAccountException ex)
            {
                ShowError(ex.Message);
                return;
            }

            txtAccount.Text = string.Empty;
            txtPassword.Text = string.Empty;
            txtConfirmPassword.Text = string.Empty;
            lblSuccessAccount.Text = Server.HtmlEncode(account);
            pnlMessage.Visible = false;
            pnlSuccess.Visible = true;
            ClientScript.RegisterStartupScript(GetType(), "hideRegisterForm", "$('#registerForm').hide();", true);
        }

        private void ShowError(string message)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = "alert alert-error";
            pnlMessage.Visible = true;
        }
    }
}
