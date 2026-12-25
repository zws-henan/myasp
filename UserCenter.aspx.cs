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
    public partial class UserCenter : Page
    {
        private UserInfo currentUser;
        private string currentTab = "publish";

        protected void Page_Load(object sender, EventArgs e)
        {
            currentUser = UserSession.GetApprovedCurrentUser();
            if (currentUser == null)
            {
                if (!IsPostBack)
                {
                    Response.Redirect("Login.aspx?ReturnUrl=" + Server.UrlEncode("UserCenter.aspx"), false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                return;
            }

            if (currentUser.IsManager)
            {
                Response.Redirect("Index.aspx?onlyNormalUser=1", true);
                return;
            }

            currentTab = ResolveTab();
            lblHeaderAccount.Text = Server.HtmlEncode(currentUser.Account);
            BindProfile();
            ApplyTabStyles();

            if (!IsPostBack)
            {
                BindCurrentTab();
            }
        }

        protected void rptItems_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            var item = e.Item.DataItem as CenterItem;
            if (item == null)
            {
                return;
            }

            var titleLink = e.Item.FindControl("hlTitle") as HyperLink;
            var viewLink = e.Item.FindControl("hlView") as HyperLink;
            var editLink = e.Item.FindControl("hlEdit") as HyperLink;
            var timeLabel = e.Item.FindControl("lblTimeLabel") as Label;
            var timeValue = e.Item.FindControl("lblTimeValue") as Label;
            var summaryPanel = e.Item.FindControl("pnlSummary") as Panel;
            var commentPanel = e.Item.FindControl("pnlCommentMeta") as Panel;
            var statsPanel = e.Item.FindControl("pnlStats") as Panel;
            var authorPanel = e.Item.FindControl("pnlAuthor") as Panel;
            var likePanel = e.Item.FindControl("pnlLikeAction") as Panel;

            string detailUrl = "Comment.aspx?id=" + item.ArticleId;
            string anchorUrl = detailUrl + "#comment-" + item.CommentId;

            if (titleLink != null)
            {
                titleLink.Text = Server.HtmlEncode(item.Title);
                titleLink.NavigateUrl = currentTab == "comment" ? anchorUrl : detailUrl;
            }

            if (viewLink != null)
            {
                viewLink.Text = currentTab == "comment" ? "定位到我的评论" : "查看详情";
                viewLink.NavigateUrl = currentTab == "comment" ? anchorUrl : detailUrl;
            }

            if (editLink != null)
            {
                editLink.Visible = currentTab == "publish";
                editLink.NavigateUrl = "Publish.aspx?id=" + item.ArticleId;
            }

            if (timeLabel != null && timeValue != null)
            {
                timeLabel.Text = currentTab == "like" ? "点赞于" : currentTab == "comment" ? "评论于" : "发布于";
                timeValue.Text = FormatTime(item.ActionTime);
            }

            if (summaryPanel != null)
            {
                summaryPanel.Visible = currentTab != "comment";
            }

            if (commentPanel != null)
            {
                commentPanel.Visible = currentTab == "comment";
            }

            if (statsPanel != null)
            {
                statsPanel.Visible = currentTab != "comment";
            }

            if (authorPanel != null)
            {
                authorPanel.Visible = currentTab != "publish";
            }

            if (likePanel != null)
            {
                likePanel.Visible = currentTab == "like";
            }
        }

        protected void pager_PageChanged(object sender, EventArgs e)
        {
            if (currentUser != null && !currentUser.IsManager)
            {
                BindCurrentTab();
            }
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
            return plain.Length > 100 ? plain.Substring(0, 100) + "…" : plain;
        }

        protected string FormatTime(DateTime? time)
        {
            return time.HasValue ? time.Value.ToString("yyyy-MM-dd HH:mm") : "-";
        }

        private void BindProfile()
        {
            centerAvatar.Src = ResolveUrl("~/" + UserSession.NormalizeAvatar(currentUser.ImageUrl));
            lblAccount.Text = Server.HtmlEncode(currentUser.Account);
            lblLoginCount.Text = currentUser.LoginCount.ToString();
            lblRegisterTime.Text = currentUser.CreateTime.HasValue ? currentUser.CreateTime.Value.ToString("yyyy-MM-dd") : "-";
        }

        private void ApplyTabStyles()
        {
            tabPublish.Attributes["class"] = "center-tab" + (currentTab == "publish" ? " active" : "");
            tabLike.Attributes["class"] = "center-tab" + (currentTab == "like" ? " active" : "");
            tabComment.Attributes["class"] = "center-tab" + (currentTab == "comment" ? " active" : "");

            cardPublish.Attributes["class"] = "summary-card" + (currentTab == "publish" ? " active" : "");
            cardLike.Attributes["class"] = "summary-card" + (currentTab == "like" ? " active" : "");
            cardComment.Attributes["class"] = "summary-card" + (currentTab == "comment" ? " active" : "");

            lblSectionTitle.Text = currentTab == "like" ? "我点赞过的文章" : currentTab == "comment" ? "我评论过的记录" : "我发布的文章";
            lblSectionDesc.Text = currentTab == "like"
                ? "这里展示你点过赞的文章，再次点击右侧“已点赞”按钮即可取消点赞。"
                : currentTab == "comment"
                    ? "按评论记录逐条展示（同一篇文章评论多次会显示多条），点击可定位到原评论。"
                    : "这里展示由你发布的全部日志，按发布时间从新到旧排列。";
            lblEmptyTitle.Text = currentTab == "like" ? "还没有点赞过文章" : currentTab == "comment" ? "还没有发表过评论" : "还没有发布过文章";
            lblEmptyDesc.Text = currentTab == "like"
                ? "在首页或详情页看到喜欢的日志，点击“点赞”就会出现在这里。"
                : currentTab == "comment"
                    ? "进入感兴趣的日志详情页，写下第一条评论吧。"
                    : "点击上方“发布日志”，写下你的第一篇日志。";
        }

        private void BindCurrentTab()
        {
            var repository = new UserCenterRepository();
            UserCenterCounts counts = repository.GetCounts(currentUser.Id);
            lblPublishSummary.Text = counts.PublishCount.ToString();
            lblLikeSummary.Text = counts.LikeCount.ToString();
            lblCommentSummary.Text = counts.CommentCount.ToString();

            int total = repository.GetTabCount(currentUser.Id, currentTab);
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
            List<CenterItem> items = repository.GetItems(currentUser.Id, currentTab, offset, pager.PageSize);
            rptItems.DataSource = items;
            rptItems.DataBind();

            lblSectionTotal.Text = total.ToString();
            pnlEmpty.Visible = items.Count == 0;
            pagerWrap.Visible = total > pager.PageSize;
            hfActiveTab.Value = currentTab;
        }

        private string ResolveTab()
        {
            string tab = Request.QueryString["tab"];
            return tab == "like" || tab == "comment" ? tab : "publish";
        }
    }
}
