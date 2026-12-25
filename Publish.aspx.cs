using System;
using System.Web.UI;
using myasp.DAL;
using myasp.Models;
using myasp.Services;

namespace myasp
{
    public partial class Publish : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UserInfo currentUser = UserSession.GetApprovedCurrentUser();
            if (currentUser == null)
            {
                Response.Redirect("Login.aspx", true);
                return;
            }

            int id;
            if (int.TryParse(Request.QueryString["id"], out id) && id > 0)
            {
                ArticleListItem article = new ArticleRepository().GetArticleById(id);
                if (article == null)
                {
                    lblHeading.Text = "未找到要修改的日志";
                    lblDesc.Text = "该日志可能已被删除，请返回日志首页。";
                    return;
                }

                if (!currentUser.IsManager && article.UserId != currentUser.Id)
                {
                    lblHeading.Text = "没有修改权限";
                    lblDesc.Text = "只有管理员或日志发布人才能修改这篇日志。";
                    return;
                }

                Page.Title = "修改日志 - 日志发布系统";
                modeTag.InnerText = "修改日志 · 占位页";
                lblHeading.Text = "修改已有日志";
                lblDesc.Text = "已接收首页传入的日志 id 并加载原日志。后续在此接入标题编辑、KindEditor 富文本编辑器和更新保存逻辑。";
                BindArticle(article);
                return;
            }

            Page.Title = "发布日志 - 日志发布系统";
            modeTag.InnerText = "发布新日志 · 占位页";
            lblHeading.Text = "发布新日志";
            lblDesc.Text = "日志发布页已建立入口。后续将在这里实现标题输入、KindEditor 富文本编辑器以及新日志保存到 article 表。";
        }

        private void BindArticle(ArticleListItem article)
        {
            detailBox.Visible = true;
            lblArticleId.Text = article.Id.ToString();
            lblAuthor.Text = Server.HtmlEncode(article.AuthorDisplay);
            lblCreateTime.Text = article.CreateTime.HasValue ? article.CreateTime.Value.ToString("yyyy-MM-dd HH:mm") : "-";
            lblTitle.Text = Server.HtmlEncode(article.Title);
            preContent.InnerText = article.Content ?? string.Empty;
        }
    }
}
