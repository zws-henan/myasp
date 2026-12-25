using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Web.UI;
using myasp.DAL;
using myasp.Models;
using myasp.Services;

namespace myasp
{
    public partial class UserEdit : Page
    {
        protected string InitialRegionJson { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            UserInfo currentUser = UserSession.GetApprovedCurrentUser();
            if (currentUser == null)
            {
                if (!IsPostBack)
                {
                    Response.Redirect("Login.aspx?ReturnUrl=" + Server.UrlEncode("UserEdit.aspx"), false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                return;
            }

            lblHeaderAccount.Text = Server.HtmlEncode(currentUser.Account);
            hlUserCenter.Visible = !currentUser.IsManager;
            hlUserManage.Visible = currentUser.IsManager;

            if (!IsPostBack)
            {
                LoadFormFromUser(currentUser);
                if (string.Equals(Request.QueryString["updated"], "1", StringComparison.Ordinal))
                {
                    ShowNotice("个人资料修改成功，最新信息已保存到数据库。", "notice-success");
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            UserInfo currentUser = UserSession.GetApprovedCurrentUser();
            if (currentUser == null)
            {
                return;
            }

            string province = (Request.Form["province"] ?? string.Empty).Trim();
            string city = (Request.Form["city"] ?? string.Empty).Trim();
            string district = (Request.Form["district"] ?? string.Empty).Trim();
            RestorePostedRegions(province, city, district);

            if (!IsValidRegionPart(province) || !IsValidRegionPart(city) || !IsValidRegionPart(district))
            {
                ShowNotice("请完整选择省、市、区县三项后再保存（旧地址缺少区县时需先补选区县）。", "notice-error");
                return;
            }

            string birthdayText = (txtBirthday.Text ?? string.Empty).Trim();
            DateTime? birthday = null;
            if (!string.IsNullOrEmpty(birthdayText))
            {
                DateTime parsedDate;
                if (!DateTime.TryParseExact(birthdayText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                {
                    ShowNotice("生日格式不正确，请使用有效的年-月-日日期。", "notice-error");
                    return;
                }

                if (parsedDate > DateTime.Today || parsedDate < new DateTime(1900, 1, 1))
                {
                    ShowNotice("生日日期需在 1900-01-01 至今天之间。", "notice-error");
                    return;
                }

                birthday = parsedDate.Date;
            }

            int sex;
            if (!int.TryParse(ddlSex.SelectedValue, out sex) || (sex != 0 && sex != 1))
            {
                ShowNotice("性别选项无效，请重新选择。", "notice-error");
                return;
            }

            string phone = (txtPhone.Text ?? string.Empty).Trim();
            string qq = (txtQq.Text ?? string.Empty).Trim();
            string email = (txtEmail.Text ?? string.Empty).Trim();

            if (!string.IsNullOrEmpty(phone) && !Regex.IsMatch(phone, @"^[\d\-+() ]{5,20}$"))
            {
                ShowNotice("联系电话格式不正确，请输入 5–20 位数字（可包含 +、-、空格、括号）。", "notice-error");
                return;
            }

            if (!string.IsNullOrEmpty(qq) && !Regex.IsMatch(qq, @"^\d{5,12}$"))
            {
                ShowNotice("QQ 号码格式不正确，请输入 5–12 位纯数字。", "notice-error");
                return;
            }

            if (!string.IsNullOrEmpty(email) && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ShowNotice("电子邮箱格式不正确，请检查 @ 和域名后缀。", "notice-error");
                return;
            }

            UserInfo dbUser = new UserRepository().GetUserById(currentUser.Id);
            if (dbUser == null)
            {
                ShowNotice("当前用户不存在，请重新登录。", "notice-error");
                return;
            }

            AvatarSaveResult avatarResult = AvatarUploadHelper.SaveAvatar(fileAvatar.PostedFile, Server.MapPath("~/"), dbUser.ImageUrl);
            if (!avatarResult.Success)
            {
                ShowNotice(avatarResult.ErrorMessage, "notice-error");
                return;
            }

            string address = province + " " + city + " " + district;
            bool updated = new UserRepository().UpdateProfile(currentUser.Id, birthday, address, sex, phone, qq, email, avatarResult.RelativeUrl);
            if (!updated)
            {
                ShowNotice("资料保存失败，请稍后重试。", "notice-error");
                return;
            }

            UserInfo freshUser = new UserRepository().GetUserById(currentUser.Id);
            if (freshUser != null)
            {
                UserSession.FillSession(freshUser);
            }

            Response.Redirect("UserEdit.aspx?updated=1", true);
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            UserSession.SignOut();
            Response.Redirect("Login.aspx?signedOut=1", true);
        }

        private void LoadFormFromUser(UserInfo user)
        {
            txtAccount.Text = user.Account;
            lblSideAccount.Text = Server.HtmlEncode(user.Account);
            editAvatar.Src = ResolveUrl("~/" + UserSession.NormalizeAvatar(user.ImageUrl));
            ddlSex.SelectedValue = user.Sex == 1 ? "1" : "0";
            txtBirthday.Text = user.Birthday.HasValue ? user.Birthday.Value.ToString("yyyy-MM-dd") : string.Empty;
            txtPhone.Text = user.Phone ?? string.Empty;
            txtQq.Text = user.Qq ?? string.Empty;
            txtEmail.Text = user.Email ?? string.Empty;

            InitialRegionJson = new JavaScriptSerializer().Serialize(new
            {
                fromPostback = false,
                province = "",
                city = "",
                district = "",
                address = user.Address ?? string.Empty
            });
        }

        private void RestorePostedRegions(string province, string city, string district)
        {
            InitialRegionJson = new JavaScriptSerializer().Serialize(new
            {
                fromPostback = true,
                province = province,
                city = city,
                district = district,
                address = ""
            });
        }

        private static bool IsValidRegionPart(string value)
        {
            return !string.IsNullOrWhiteSpace(value) && Regex.IsMatch(value, @"^[\u4e00-\u9fa5]{1,30}$");
        }

        private void ShowNotice(string message, string cssClass)
        {
            pnlNotice.CssClass = "notice-bar " + cssClass;
            lblNotice.Text = Server.HtmlEncode(message);
            pnlNotice.Visible = true;
        }
    }
}
