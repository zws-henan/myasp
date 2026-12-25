using System;
using System.Web.UI;
using myasp.DAL;
using myasp.Models;
using myasp.Services;

namespace myasp
{
    public partial class Reply : Page
    {
        private UserInfo currentUser;
        private int commentId;
        private int replyId;
        private int articleId;
        private string contentPrefix = string.Empty;
        protected int maxInputLength = 255;

        protected void Page_Load(object sender, EventArgs e)
        {
            currentUser = UserSession.GetApprovedCurrentUser();
            if (currentUser == null)
            {
                ShowContextError("登录状态已失效，请关闭此窗口后重新登录。");
                return;
            }

            if (!LoadReplyContext())
            {
                return;
            }

            if (!IsPostBack)
            {
                txtReply.Text = string.Empty;
            }
        }

        protected void btnSubmitReply_Click(object sender, EventArgs e)
        {
            if (currentUser == null || !LoadReplyContext())
            {
                return;
            }

            string input = (txtReply.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(input))
            {
                ShowFormError("回复内容不能为空。");
                return;
            }

            if (input.Length > maxInputLength)
            {
                ShowFormError("回复内容过长，最多还能输入 " + maxInputLength + " 个字（含自动前缀空间）。");
                return;
            }

            string finalContent = contentPrefix + input;
            bool saved = new CommentRepository().AddReply(commentId, articleId, currentUser.Id, finalContent);
            if (!saved)
            {
                ShowFormError("目标评论已被删除，回复未能保存，请关闭窗口后刷新查看。");
                return;
            }

            pnlReplyForm.Visible = false;
            pnlError.Visible = false;
            pnlSuccess.Visible = true;
            ClientScript.RegisterStartupScript(GetType(), "closeAndRefreshParent",
                "setTimeout(function(){try{if(window.opener && !window.opener.closed){window.opener.location.reload();}}catch(e){}window.close();},500);",
                true);
        }

        private bool LoadReplyContext()
        {
            if (!int.TryParse(Request.QueryString["commentId"], out commentId) || commentId <= 0)
            {
                ShowContextError("缺少有效的评论 ID，请从评论区的“回复”按钮打开窗口。");
                return false;
            }

            int.TryParse(Request.QueryString["replyId"], out replyId);
            var repository = new CommentRepository();
            CommentItem comment = repository.GetCommentById(commentId);
            if (comment == null)
            {
                ShowContextError("要回复的评论不存在或已被删除。");
                return false;
            }

            ArticleListItem article = new ArticleRepository().GetArticleById(comment.ArticleId);
            if (article == null)
            {
                ShowContextError("日志已被删除，无法回复。");
                return false;
            }

            articleId = article.Id;
            string targetName = comment.AuthorDisplay;
            string targetContent = comment.Content;
            contentPrefix = string.Empty;

            if (replyId > 0)
            {
                ReplyItem targetReply = repository.GetReplyById(replyId);
                if (targetReply == null || targetReply.CommentId != commentId)
                {
                    ShowContextError("要回复的那条回复不存在或已被删除。");
                    return false;
                }

                targetName = targetReply.AuthorDisplay;
                targetContent = targetReply.Content;
                contentPrefix = "回复 @" + targetName + "：";
            }

            maxInputLength = Math.Max(10, 255 - contentPrefix.Length);
            txtReply.MaxLength = maxInputLength;
            lblHeading.Text = replyId > 0 ? "回复该条回复" : "回复该条评论";
            lblContextArticle.Text = Server.HtmlEncode(article.Title);
            lblContextTarget.Text = Server.HtmlEncode(targetName);
            lblContextContent.Text = Server.HtmlEncode(targetContent);
            lblPrefixTip.Text = replyId > 0
                ? "提交时将自动加上“回复 @" + Server.HtmlEncode(targetName) + "：”前缀，剩余可输入："
                : "最多可输入 255 字，当前长度：";

            pnlError.Visible = false;
            return true;
        }

        private void ShowContextError(string message)
        {
            pnlReplyForm.Visible = false;
            pnlSuccess.Visible = false;
            lblError.Text = Server.HtmlEncode(message);
            pnlError.Visible = true;
        }

        private void ShowFormError(string message)
        {
            lblFormError.Text = Server.HtmlEncode(message);
            lblFormError.Visible = true;
        }
    }
}
