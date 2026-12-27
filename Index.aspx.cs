using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using myasp.DAL;
using myasp.Models;
using myasp.Services;

namespace myasp
{
    public partial class Index : Page
    {
        private UserInfo currentUser;

        protected void Page_Load(object sender, EventArgs e)
        {
            currentUser = UserSession.GetApprovedCurrentUser();
            if (currentUser == null)
            {
                if (!IsPostBack)
                {
                    Response.Redirect("Login.aspx?ReturnUrl=" + Server.UrlEncode("Index.aspx"), false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                return;
            }

            BindProfile();
            BindWeather();

            if (!IsPostBack)
            {
                int pageIndex;
                if (int.TryParse(Request.QueryString["page"], out pageIndex) && pageIndex > 0)
                {
                    pager.CurrentPageIndex = pageIndex;
                }

                string queryCat = Request.QueryString["cat"] ?? string.Empty;
                if (ddlCategoryFilter.Items.FindByValue(queryCat) != null)
                {
                    ddlCategoryFilter.SelectedValue = queryCat;
                }
                txtKeyword.Text = Request.QueryString["kw"] ?? string.Empty;

                BindArticles();
                if (string.Equals(Request.QueryString["onlyNormalUser"], "1", StringComparison.Ordinal))
                {
                    ShowNotice("个人中心仅普通用户开放。", "notice-info");
                }
                else if (string.Equals(Request.QueryString["adminOnly"], "1", StringComparison.Ordinal))
                {
                    ShowNotice("用户管理页仅管理员可访问。", "notice-info");
                }
            }
        }

        protected void rptArticles_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            var article = e.Item.DataItem as ArticleListItem;
            if (article == null || currentUser == null)
            {
                return;
            }

            bool canManage = currentUser.IsManager || article.UserId == currentUser.Id;
            var checkBox = e.Item.FindControl("chkSelect") as HtmlInputCheckBox;
            var noPermission = e.Item.FindControl("spanNoPermission") as HtmlGenericControl;
            var managePanel = e.Item.FindControl("pnlManage") as Panel;

            if (checkBox != null)
            {
                checkBox.Visible = canManage;
                checkBox.Value = article.Id.ToString();
            }

            if (noPermission != null)
            {
                noPermission.Visible = !canManage;
            }

            if (managePanel != null)
            {
                managePanel.Visible = canManage;
            }
        }

        protected void pager_PageChanged(object sender, EventArgs e)
        {
            if (currentUser != null)
            {
                BindArticles();
            }
        }

        protected void btnFilterSearch_Click(object sender, EventArgs e)
        {
            if (currentUser == null) return;
            pager.CurrentPageIndex = 1;
            BindArticles();
        }

        protected void btnFilterReset_Click(object sender, EventArgs e)
        {
            if (currentUser == null) return;
            ddlCategoryFilter.SelectedValue = string.Empty;
            txtKeyword.Text = string.Empty;
            pager.CurrentPageIndex = 1;
            BindArticles();
        }

        protected void btnExecuteDelete_Click(object sender, EventArgs e)
        {
            if (currentUser == null)
            {
                return;
            }

            var ids = new List<int>();
            string rawIds = hfDeleteIds.Value ?? string.Empty;
            foreach (string part in rawIds.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                int id;
                if (int.TryParse(part, out id) && id > 0)
                {
                    ids.Add(id);
                }
            }

            hfDeleteIds.Value = string.Empty;
            int skipped;
            int deleted = new ArticleRepository().DeleteArticles(ids, currentUser.Id, currentUser.IsManager, out skipped);

            if (deleted == 0 && skipped == 0)
            {
                ShowNotice("请先选择要删除的日志。", "notice-info");
            }
            else if (skipped > 0)
            {
                ShowNotice(string.Format("已删除 {0} 篇日志，另有 {1} 篇因无权限已跳过。", deleted, skipped), "notice-info");
            }
            else
            {
                ShowNotice(string.Format("已成功删除 {0} 篇日志及其评论、回复。", deleted), "notice-success");
            }

            BindArticles();
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            UserSession.SignOut();
            Response.Redirect("Login.aspx?signedOut=1", true);
        }

        protected string FormatSummary(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return "（暂无内容摘要）";
            }

            string plain = Regex.Replace(content, "<[^>]+>", " ");
            plain = System.Net.WebUtility.HtmlDecode(plain);
            plain = Regex.Replace(plain, @"\s+", " ").Trim();
            return plain.Length > 110 ? plain.Substring(0, 110) + "…" : plain;
        }

        protected string FormatTime(object value)
        {
            DateTime time;
            return value != null && DateTime.TryParse(value.ToString(), out time)
                ? time.ToString("yyyy-MM-dd HH:mm")
                : "-";
        }

        private void BindProfile()
        {
            profileAvatar.Src = ResolveUrl("~/" + UserSession.NormalizeAvatar(currentUser.ImageUrl));
            lblHeaderAccount.Text = Server.HtmlEncode(currentUser.Account);
            lblAccount.Text = Server.HtmlEncode(currentUser.Account);
            lblRole.Text = currentUser.IsManager ? "管理员" : "普通用户";
            lblLoginCount.Text = currentUser.LoginCount.ToString();
            lblCreateTime.Text = currentUser.CreateTime.HasValue
                ? currentUser.CreateTime.Value.ToString("yyyy-MM-dd")
                : "-";
            hlUserCenter.Visible = !currentUser.IsManager;
            hlUserManage.Visible = currentUser.IsManager;
            lblPermissionHint.Text = currentUser.IsManager
                ? "管理员可修改、删除全部日志"
                : "你可以修改、删除自己发布的日志";
        }

        private void BindWeather()
        {
            WeatherInfo weather = WeatherService.GetWeather();
            lblWeatherCity.Text = Server.HtmlEncode(weather.City);
            lblWeatherTemp.Text = Server.HtmlEncode(weather.TemperatureText);
            lblWeatherText.Text = Server.HtmlEncode(weather.WeatherText);
            lblWeatherDate.Text = Server.HtmlEncode(weather.DateText);
            lblWeatherUpdate.Text = Server.HtmlEncode(
                weather.IsAvailable ? weather.UpdateTimeText : weather.Message);
        }

        private void BindArticles()
        {
            string category = ddlCategoryFilter.SelectedValue ?? string.Empty;
            string keyword = (txtKeyword.Text ?? string.Empty).Trim();

            var repository = new ArticleRepository();
            int total = repository.GetArticleCount(category, keyword);
            pager.RecordCount = total;

            int maxPage = Math.Max(1, pager.PageCount);
            if (pager.CurrentPageIndex < 1)
            {
                pager.CurrentPageIndex = 1;
            }
            else if (pager.CurrentPageIndex > maxPage)
            {
                pager.CurrentPageIndex = maxPage;
            }

            int offset = (pager.CurrentPageIndex - 1) * pager.PageSize;
            List<ArticleListItem> articles = repository.GetPagedArticles(offset, pager.PageSize, currentUser.Id, category, keyword);
            rptArticles.DataSource = articles;
            rptArticles.DataBind();
            pnlEmpty.Visible = articles.Count == 0;
            lblTotalCount.Text = total.ToString();

            bool hasFilter = category.Length > 0 || keyword.Length > 0;
            lblFilterTip.Text = hasFilter ? "筛选后共匹配 " + total + " 篇日志" : string.Empty;
        }

        private void ShowNotice(string message, string cssClass)
        {
            pnlNotice.CssClass = "notice-bar " + cssClass;
            lblNotice.Text = Server.HtmlEncode(message);
            pnlNotice.Visible = true;
        }
    }
}
