namespace myasp
{
    public partial class Comment
    {
        protected global::System.Web.UI.WebControls.Label lblHeaderAccount;
        protected global::myasp.Controls.AiAssistant aiAssistant;
        protected global::System.Web.UI.WebControls.Button btnLogout;
        protected global::System.Web.UI.WebControls.HyperLink hlUserManage;
        protected global::System.Web.UI.WebControls.HyperLink hlUserCenter;
        protected global::System.Web.UI.WebControls.Panel pnlErrorState;
        protected global::System.Web.UI.WebControls.Label lblErrorText;
        protected global::System.Web.UI.WebControls.Panel pnlDetailContent;
        protected global::System.Web.UI.HtmlControls.HtmlImage imgArticleAuthor;
        protected global::System.Web.UI.WebControls.Label lblAuthorName;
        protected global::System.Web.UI.WebControls.Label lblPublishTime;
        protected global::System.Web.UI.WebControls.Label lblReadCount;
        protected global::System.Web.UI.WebControls.Label lblTopCommentCount;
        protected global::System.Web.UI.WebControls.Label lblArticleTitle;
        protected global::System.Web.UI.WebControls.Literal litArticleContent;
        protected global::System.Web.UI.HtmlControls.HtmlButton btnLikeDetail;
        protected global::System.Web.UI.WebControls.Literal litLikeLabel;
        protected global::System.Web.UI.WebControls.Literal litLikeCount;
        protected global::System.Web.UI.WebControls.TextBox txtComment;
        protected global::System.Web.UI.WebControls.Button btnPostComment;
        protected global::System.Web.UI.WebControls.Label lblCommentCount;
        protected global::System.Web.UI.WebControls.Panel pnlNotice;
        protected global::System.Web.UI.WebControls.Label lblNotice;
        protected global::System.Web.UI.WebControls.Repeater rptComments;
        protected global::System.Web.UI.WebControls.Panel pnlEmptyComments;
        protected global::System.Web.UI.WebControls.HiddenField hfArticleId;
        protected global::System.Web.UI.WebControls.HiddenField hfDeleteType;
        protected global::System.Web.UI.WebControls.HiddenField hfTargetId;
        protected global::System.Web.UI.WebControls.Button btnExecuteDelete;
    }
}
