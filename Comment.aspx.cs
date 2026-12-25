using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using myasp.DAL;
using myasp.Models;
using myasp.Services;

namespace myasp
{
    public partial class Comment : Page
    {
        private UserInfo currentUser;
        private int currentArticleId;

        protected void Page_Load(object sender, EventArgs e)
        {
            currentUser = UserSession.GetApprovedCurrentUser();
            if (currentUser == null)
            {
                if (!IsPostBack)
                {
                    string target = Request.Url.PathAndQuery;
                    Response.Redirect("Login.aspx?ReturnUrl=" + Server.UrlEncode(target), false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                return;
            }

            currentArticleId = ResolveArticleId();
            if (currentArticleId <= 0)
            {
                ShowErrorState("缺少有效的日志 ID 参数，请从日志首页进入。");
                return;
            }

            hfArticleId.Value = currentArticleId.ToString();
            lblHeaderAccount.Text = Server.HtmlEncode(currentUser.Account);
            hlUserCenter.Visible = !currentUser.IsManager;
            hlUserManage.Visible = currentUser.IsManager;

            if (!IsPostBack)
            {
                var articleRepository = new ArticleRepository();
                if (articleRepository.GetArticleById(currentArticleId) == null)
                {
                    ShowErrorState("该日志不存在或已被删除。");
                    return;
                }

                articleRepository.IncrementReadCount(currentArticleId);
                ConsumeSessionNotice();
                BindPageData();
            }
        }

        protected void rptComments_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            var comment = e.Item.DataItem as CommentItem;
            if (comment == null)
            {
                return;
            }

            var ownerBadge = e.Item.FindControl("lblOwnerBadge") as Label;
            var deleteButton = e.Item.FindControl("btnDeleteComment") as HtmlButton;
            var repliesPanel = e.Item.FindControl("pnlReplies") as Panel;
            var repliesRepeater = e.Item.FindControl("rptReplies") as Repeater;

            if (ownerBadge != null)
            {
                ownerBadge.Visible = comment.IsArticleAuthor;
            }

            if (deleteButton != null)
            {
                deleteButton.Visible = comment.CanDelete;
            }

            if (repliesPanel != null)
            {
                repliesPanel.Visible = comment.Replies.Count > 0;
            }

            if (repliesRepeater != null)
            {
                repliesRepeater.DataSource = comment.Replies;
                repliesRepeater.DataBind();
            }
        }

        protected void rptReplies_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            var reply = e.Item.DataItem as ReplyItem;
            var deleteButton = e.Item.FindControl("btnDeleteReply") as HtmlButton;
            if (reply != null && deleteButton != null)
            {
                deleteButton.Visible = reply.CanDelete;
            }
        }

        protected void btnPostComment_Click(object sender, EventArgs e)
        {
            if (currentUser == null)
            {
                return;
            }

            string content = (txtComment.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(content))
            {
                ShowNotice("评论内容不能为空。", "error");
                BindPageData();
                return;
            }

            if (content.Length > 255)
            {
                ShowNotice("评论内容不能超过 255 个字。", "error");
                txtComment.Text = content;
                BindPageData();
                return;
            }

            if (new ArticleRepository().GetArticleById(currentArticleId) == null)
            {
                ShowErrorState("该日志已被删除，无法继续评论。");
                return;
            }

            new CommentRepository().AddComment(currentArticleId, currentUser.Id, content);
            RedirectWithNotice("评论发布成功。", "success");
        }

        protected void btnExecuteDelete_Click(object sender, EventArgs e)
        {
            if (currentUser == null)
            {
                return;
            }

            string type = hfDeleteType.Value;
            int targetId;
            bool parsed = int.TryParse(hfTargetId.Value, out targetId);
            hfDeleteType.Value = string.Empty;
            hfTargetId.Value = string.Empty;

            if (!parsed || targetId <= 0)
            {
                RedirectWithNotice("删除参数无效。", "error");
                return;
            }

            var repository = new CommentRepository();
            bool success = type == "comment"
                ? repository.DeleteComment(targetId, currentArticleId, currentUser.Id)
                : type == "reply" && repository.DeleteReply(targetId, currentArticleId, currentUser.Id);

            if (success)
            {
                RedirectWithNotice(type == "comment" ? "评论及其下的回复已删除。" : "回复已删除。", "success");
            }
            else
            {
                RedirectWithNotice("你无权删除该内容，或该内容已被删除。", "error");
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            UserSession.SignOut();
            Response.Redirect("Login.aspx?signedOut=1", true);
        }

        protected string FormatAvatar(object imageUrl)
        {
            return ResolveUrl("~/" + UserSession.NormalizeAvatar(Convert.ToString(imageUrl)));
        }

        protected string FormatTime(object value)
        {
            DateTime time;
            return value != null && DateTime.TryParse(value.ToString(), out time)
                ? time.ToString("yyyy-MM-dd HH:mm")
                : "-";
        }

        private int ResolveArticleId()
        {
            int id;
            if (int.TryParse(Request.QueryString["id"], out id) && id > 0)
            {
                return id;
            }

            if (int.TryParse(hfArticleId.Value, out id) && id > 0)
            {
                return id;
            }

            return 0;
        }

        private void BindPageData()
        {
            ArticleListItem article = new ArticleRepository().GetArticleById(currentArticleId, currentUser.Id);
            if (article == null)
            {
                ShowErrorState("该日志不存在或已被删除。");
                return;
            }

            List<CommentItem> comments = new CommentRepository().GetComments(currentArticleId);
            foreach (CommentItem comment in comments)
            {
                comment.IsArticleAuthor = comment.UserId == article.UserId && article.UserId > 0;
                comment.CanDelete = article.UserId == currentUser.Id || comment.UserId == currentUser.Id;
                foreach (ReplyItem reply in comment.Replies)
                {
                    reply.CanDelete = article.UserId == currentUser.Id ||
                                      comment.UserId == currentUser.Id ||
                                      reply.UserId == currentUser.Id;
                }
            }

            imgArticleAuthor.Src = ResolveUrl("~/" + UserSession.NormalizeAvatar(article.AuthorAvatarUrl));
            lblAuthorName.Text = Server.HtmlEncode(article.AuthorDisplay);
            lblPublishTime.Text = article.CreateTime.HasValue ? article.CreateTime.Value.ToString("yyyy-MM-dd HH:mm") : "-";
            lblReadCount.Text = article.ReadCount.ToString();
            lblTopCommentCount.Text = comments.Count.ToString();
            lblArticleTitle.Text = Server.HtmlEncode(article.Title);
            litArticleContent.Text = SecurityHelper.FormatArticleBodyForDisplay(article.Content);
            btnLikeDetail.Attributes["data-article-id"] = article.Id.ToString();
            btnLikeDetail.Attributes["class"] = "detail-like-btn js-like-btn" + (article.IsLiked ? " liked" : "");
            litLikeLabel.Text = article.IsLiked ? "已点赞" : "点赞";
            litLikeCount.Text = article.LikesCount.ToString();
            lblCommentCount.Text = comments.Count.ToString();

            rptComments.DataSource = comments;
            rptComments.DataBind();
            pnlEmptyComments.Visible = comments.Count == 0;
            pnlDetailContent.Visible = true;
            pnlErrorState.Visible = false;
        }

        private void ConsumeSessionNotice()
        {
            string message = Convert.ToString(Session["DetailNotice"]);
            string kind = Convert.ToString(Session["DetailNoticeKind"]);
            Session.Remove("DetailNotice");
            Session.Remove("DetailNoticeKind");
            if (!string.IsNullOrEmpty(message))
            {
                ShowNotice(message, string.IsNullOrEmpty(kind) ? "success" : kind);
            }
        }

        private void RedirectWithNotice(string message, string kind)
        {
            Session["DetailNotice"] = message;
            Session["DetailNoticeKind"] = kind;
            Response.Redirect("Comment.aspx?id=" + currentArticleId + "#commentSection", true);
        }

        private void ShowNotice(string message, string kind)
        {
            pnlNotice.CssClass = "notice-bar notice-" + kind;
            lblNotice.Text = Server.HtmlEncode(message);
            pnlNotice.Visible = true;
        }

        private void ShowErrorState(string message)
        {
            pnlDetailContent.Visible = false;
            lblErrorText.Text = Server.HtmlEncode(message);
            pnlErrorState.Visible = true;
        }
    }
}
