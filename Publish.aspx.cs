using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using myasp.DAL;
using myasp.Models;
using myasp.Services;

namespace myasp
{
    public partial class Publish : Page
    {
        private UserInfo currentUser;
        private int editingId;

        protected void Page_Load(object sender, EventArgs e)
        {
            currentUser = UserSession.GetApprovedCurrentUser();
            if (currentUser == null)
            {
                if (!IsPostBack)
                {
                    Response.Redirect("Login.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl), false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                return;
            }

            lblHeaderAccount.Text = Server.HtmlEncode(currentUser.Account);
            hlUserManage.Visible = currentUser.IsManager;
            hlUserCenter.Visible = !currentUser.IsManager;

            int id = 0;
            if (IsPostBack)
            {
                int.TryParse(hfArticleId.Value, out id);
            }
            else
            {
                int.TryParse(Request.QueryString["id"], out id);
            }

            PreparePage(currentUser, id, !IsPostBack);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (currentUser == null || !pnlEditorForm.Visible)
            {
                return;
            }

            string title = (txtTitle.Text ?? string.Empty).Trim();
            string content = txtContent.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(title))
            {
                ShowNotice("请输入日志标题。", "notice-error");
                return;
            }

            if (title.Length > 100)
            {
                ShowNotice("日志标题不能超过 100 个字。", "notice-error");
                return;
            }

            string plainText = Regex.Replace(content, @"<[^>]+>", string.Empty);
            plainText = System.Net.WebUtility.HtmlDecode(plainText).Replace('\u00a0', ' ').Trim();
            bool hasImage = content.IndexOf("<img", StringComparison.OrdinalIgnoreCase) >= 0;
            if (plainText.Length == 0 && !hasImage)
            {
                ShowNotice("请输入日志正文内容（或插入正文图片）。", "notice-error");
                return;
            }

            if (Encoding.UTF8.GetByteCount(content) > 60000)
            {
                ShowNotice("正文内容过长，请精简后再保存（最大约 6 万字节）。", "notice-error");
                return;
            }

            string safeContent = SecurityHelper.SanitizeRichTextHtml(content);
            string category = ArticleCategories.Normalize(ddlCategory.SelectedValue);
            var repo = new ArticleRepository();

            if (editingId > 0)
            {
                bool ok = repo.UpdateArticle(editingId, currentUser.Id, currentUser.IsManager, title, safeContent, category);
                if (!ok)
                {
                    ShowNotice("保存失败：日志不存在或你没有修改权限（仅管理员或日志发布人可修改）。", "notice-error");
                    return;
                }

                Response.Redirect("Comment.aspx?id=" + editingId, true);
                return;
            }

            int newId = repo.CreateArticle(currentUser.Id, title, safeContent, category);
            Response.Redirect("Comment.aspx?id=" + newId, true);
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            UserSession.SignOut();
            Response.Redirect("Login.aspx?signedOut=1", true);
        }

        private void PreparePage(UserInfo user, int id, bool populateText)
        {
            var repo = new ArticleRepository();
            if (id <= 0)
            {
                editingId = 0;
                hfArticleId.Value = "0";
                Page.Title = "发布日志 - 日志发布系统";
                modeTag.InnerText = "发布新日志";
                lblHeading.Text = "撰写并发布一篇新日志";
                pnlEditMeta.Visible = false;
                pnlEditorForm.Visible = true;
                hlCancel.NavigateUrl = "Index.aspx";
                hlCancel.Text = "取消";
                backLink.HRef = "Index.aspx";
                backLink.InnerText = "返回日志首页";

                if (populateText)
                {
                    txtTitle.Text = string.Empty;
                    txtContent.Text = string.Empty;
                    SelectCategory(ArticleCategories.Default);
                }
                return;
            }

            ArticleListItem article = repo.GetArticleById(id, user.Id);
            if (article == null)
            {
                ShowNotice("未找到要修改的日志，该日志可能已被删除。", "notice-error");
                pnlEditorForm.Visible = false;
                hfArticleId.Value = "0";
                lblHeading.Text = "无法修改日志";
                modeTag.InnerText = "修改日志";
                return;
            }

            if (!user.IsManager && article.UserId != user.Id)
            {
                ShowNotice("没有修改权限：只有管理员或日志发布人才能修改这篇日志。", "notice-error");
                pnlEditorForm.Visible = false;
                hfArticleId.Value = id.ToString();
                lblHeading.Text = "没有修改权限";
                modeTag.InnerText = "修改日志";
                return;
            }

            editingId = article.Id;
            hfArticleId.Value = article.Id.ToString();
            Page.Title = "修改日志 - 日志发布系统";
            modeTag.InnerText = "修改日志";
            lblHeading.Text = "编辑并更新已有日志";
            pnlEditMeta.Visible = true;
            lblArticleId.Text = article.Id.ToString();
            lblAuthor.Text = Server.HtmlEncode(article.AuthorDisplay);
            lblCreateTime.Text = article.CreateTime.HasValue ? article.CreateTime.Value.ToString("yyyy-MM-dd HH:mm") : "—";
            lblMetaStats.Text = article.ReadCount + " / " + article.LikesCount;
            string detailUrl = "Comment.aspx?id=" + article.Id;
            hlCancel.NavigateUrl = detailUrl;
            hlCancel.Text = "取消并返回详情";
            backLink.HRef = detailUrl;
            backLink.InnerText = "返回日志详情";

            if (populateText)
            {
                txtTitle.Text = article.Title ?? string.Empty;
                txtContent.Text = article.Content ?? string.Empty;
                SelectCategory(article.Category);
            }
        }

        private void SelectCategory(string category)
        {
            string value = string.IsNullOrWhiteSpace(category) ? ArticleCategories.Default : category.Trim();
            if (ddlCategory.Items.FindByValue(value) == null)
            {
                ddlCategory.Items.Add(new System.Web.UI.WebControls.ListItem(value, value));
            }
            ddlCategory.SelectedValue = value;
        }

        private void ShowNotice(string message, string cssClass)
        {
            pnlNotice.CssClass = "notice-bar " + cssClass;
            lblNotice.Text = Server.HtmlEncode(message);
            pnlNotice.Visible = true;
        }
    }
}
