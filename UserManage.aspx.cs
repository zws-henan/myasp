using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using myasp.DAL;
using myasp.Models;
using myasp.Services;

namespace myasp
{
    public partial class UserManage : Page
    {
        private UserInfo currentUser;
        private string currentStatus = "all";

        protected void Page_Load(object sender, EventArgs e)
        {
            currentUser = UserSession.GetApprovedCurrentUser();
            if (currentUser == null)
            {
                if (!IsPostBack)
                {
                    Response.Redirect("Login.aspx?ReturnUrl=" + Server.UrlEncode("UserManage.aspx"), false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                return;
            }

            if (!currentUser.IsManager)
            {
                Response.Redirect("Index.aspx?adminOnly=1", true);
                return;
            }

            currentStatus = ResolveStatus();
            lblHeaderAccount.Text = Server.HtmlEncode(currentUser.Account);

            if (!IsPostBack)
            {
                txtKeyword.Text = Request.QueryString["keyword"] ?? string.Empty;
                BindPage();
                BindArticleSection();
                ShowQueryNotices();
            }
        }

        protected void ddlArticleCategory_Changed(object sender, EventArgs e)
        {
            if (currentUser == null) return;
            gvArticles.PageIndex = 0;
            BindArticleGrid();
        }

        protected void gvArticles_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (currentUser == null) return;
            gvArticles.PageIndex = e.NewPageIndex;
            BindArticleGrid();
        }

        protected void rptUsers_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            var user = e.Item.DataItem as UserInfo;
            if (user == null)
            {
                return;
            }

            (e.Item.FindControl("pnlCheck") as Panel).Visible = !user.IsManager;
            (e.Item.FindControl("lblNoCheck") as Label).Visible = user.IsManager;
            (e.Item.FindControl("pnlApproveAction") as Panel).Visible = !user.IsManager && !user.IsApproved;
            (e.Item.FindControl("pnlUnapproveAction") as Panel).Visible = !user.IsManager && user.IsApproved;
            (e.Item.FindControl("pnlDeleteAction") as Panel).Visible = !user.IsManager;
            (e.Item.FindControl("pnlAdminProtected") as Panel).Visible = user.IsManager;

            var statusBadge = e.Item.FindControl("statusBadge") as HtmlGenericControl;
            statusBadge.InnerText = user.IsApproved ? "已通过审核" : "待审核";
            statusBadge.Attributes["class"] = "um-status-badge " + (user.IsApproved ? "approved" : "pending");

            var roleBadge = e.Item.FindControl("roleBadge") as HtmlGenericControl;
            roleBadge.InnerText = user.IsManager ? "管理员" : "普通用户";
            roleBadge.Attributes["class"] = "um-role-badge " + (user.IsManager ? "admin" : "normal");
        }

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (currentUser == null || !currentUser.IsManager)
            {
                return;
            }

            int userId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out userId))
            {
                return;
            }

            if (e.CommandName == "Approve" || e.CommandName == "Unapprove")
            {
                bool approved = e.CommandName == "Approve";
                bool ok = new UserManageRepository().SetOrdinaryUserValidate(userId, approved);
                Response.Redirect(BuildListUrl("review=" + (ok ? "1" : "0")), true);
            }
        }

        protected void pager_PageChanged(object sender, EventArgs e)
        {
            if (currentUser != null && currentUser.IsManager)
            {
                BindPage();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Response.Redirect(BuildListUrl(null), true);
        }

        protected void lnkExecuteDelete_Click(object sender, EventArgs e)
        {
            if (currentUser == null || !currentUser.IsManager)
            {
                return;
            }

            var ids = new List<int>();
            string raw = hfDeleteIds.Value ?? string.Empty;
            foreach (string part in raw.Split(','))
            {
                int id;
                if (int.TryParse(part.Trim(), out id) && id > 0)
                {
                    ids.Add(id);
                }
            }

            UserDeleteSummary summary = new UserManageRepository().DeleteOrdinaryUsers(ids, currentUser.Id);
            string extra = "deleted=" + summary.DeletedCount + "&skipped=" + summary.SkippedAdminCount;
            Response.Redirect(BuildListUrl(extra), true);
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            UserSession.SignOut();
            Response.Redirect("Login.aspx?signedOut=1", true);
        }

        protected string FormatAvatar(object value)
        {
            string url = UserSession.NormalizeAvatar(Convert.ToString(value));
            return ResolveUrl("~/" + url);
        }

        protected string FormatDash(object value)
        {
            string text = Convert.ToString(value);
            return string.IsNullOrWhiteSpace(text) ? "—" : text;
        }

        protected string FormatDate(object value)
        {
            return value == null || value == DBNull.Value ? "—" : Convert.ToDateTime(value).ToString("yyyy-MM-dd");
        }

        protected string FormatTime(object value)
        {
            return value == null || value == DBNull.Value ? "—" : Convert.ToDateTime(value).ToString("yyyy-MM-dd HH:mm");
        }

        protected string FormatSex(object value)
        {
            if (value == null || value == DBNull.Value) return "性别未知";
            int sex = Convert.ToInt32(value);
            return sex == 0 ? "男" : sex == 1 ? "女" : "性别未知";
        }

        private void BindPage()
        {
            var repo = new UserManageRepository();
            UserManageSummary summary = repo.GetSummary();
            lblTotalCount.Text = summary.TotalCount.ToString();
            lblNormalCount.Text = summary.NormalCount.ToString();
            lblPendingCount.Text = summary.PendingCount.ToString();
            lblAdminCount.Text = summary.AdminCount.ToString();

            string keyword = (txtKeyword.Text ?? string.Empty).Trim();
            hlClearSearch.Visible = keyword.Length > 0 || currentStatus != "all";
            tabAll.Attributes["class"] = "um-tab" + (currentStatus == "all" ? " active" : "");
            tabPending.Attributes["class"] = "um-tab" + (currentStatus == "pending" ? " active" : "");
            tabApproved.Attributes["class"] = "um-tab" + (currentStatus == "approved" ? " active" : "");

            int total = repo.GetCount(currentStatus, keyword);
            pager.RecordCount = total;
            int maxPage = Math.Max(1, pager.PageCount);
            if (pager.CurrentPageIndex < 1) pager.CurrentPageIndex = 1;
            else if (pager.CurrentPageIndex > maxPage) pager.CurrentPageIndex = maxPage;

            int offset = (pager.CurrentPageIndex - 1) * pager.PageSize;
            List<UserInfo> items = repo.GetUsers(currentStatus, keyword, offset, pager.PageSize);
            rptUsers.DataSource = items;
            rptUsers.DataBind();

            pnlEmpty.Visible = items.Count == 0;
            pagerWrap.Visible = total > pager.PageSize;
        }

        private void BindArticleSection()
        {
            BindArticleGrid();
            var stats = new List<SiteStats> { new ArticleRepository().GetSiteStats() };
            dvSiteStats.DataSource = stats;
            dvSiteStats.DataBind();
        }

        private void BindArticleGrid()
        {
            string category = ddlArticleCategory.SelectedValue ?? string.Empty;
            int currentUserId = currentUser != null ? currentUser.Id : 0;
            List<ArticleListItem> articles = new ArticleRepository().GetPagedArticles(0, 500, currentUserId, category, null);
            gvArticles.DataSource = articles;
            gvArticles.DataBind();
        }

        private void ShowQueryNotices()
        {
            int deleted, skipped;
            if (int.TryParse(Request.QueryString["deleted"], out deleted))
            {
                int.TryParse(Request.QueryString["skipped"], out skipped);
                string text = deleted > 0
                    ? "已删除 " + deleted + " 个普通用户，其日志与评论已保留并将作者显示为“用户已注销”。"
                    : "没有用户被删除。";
                if (skipped > 0)
                {
                    text += " 已跳过 " + skipped + " 个管理员或无效账号（不可删除）。";
                }
                ShowNotice(text, deleted > 0 ? "notice-success" : "notice-info");
            }
            else if (Request.QueryString["review"] == "1")
            {
                ShowNotice("用户审核状态已更新。", "notice-success");
            }
            else if (Request.QueryString["review"] == "0")
            {
                ShowNotice("审核操作未生效：仅普通用户账号支持审核变更，管理员账号不参与审核变更。", "notice-info");
            }
        }

        private string BuildListUrl(string extraQuery)
        {
            string status = ResolveStatus();
            string keyword = (txtKeyword.Text ?? string.Empty).Trim();
            var sb = new StringBuilder("UserManage.aspx");
            var query = new List<string>();
            if (status != "all") query.Add("status=" + status);
            if (keyword.Length > 0) query.Add("keyword=" + Server.UrlEncode(keyword));
            if (!string.IsNullOrEmpty(extraQuery)) query.Add(extraQuery);
            if (query.Count > 0) sb.Append('?').Append(string.Join("&", query));
            return sb.ToString();
        }

        private string ResolveStatus()
        {
            string status = Request.QueryString["status"];
            return status == "pending" || status == "approved" ? status : "all";
        }

        private void ShowNotice(string message, string cssClass)
        {
            pnlNotice.CssClass = "notice-bar " + cssClass;
            lblNotice.Text = Server.HtmlEncode(message);
            pnlNotice.Visible = true;
        }
    }
}
