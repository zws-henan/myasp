namespace myasp
{
    public partial class UserManage
    {
        protected global::System.Web.UI.WebControls.Label lblHeaderAccount;
        protected global::myasp.Controls.AiAssistant aiAssistant;
        protected global::System.Web.UI.WebControls.Button btnLogout;
        protected global::System.Web.UI.WebControls.Label lblTotalCount;
        protected global::System.Web.UI.WebControls.Label lblNormalCount;
        protected global::System.Web.UI.WebControls.Label lblPendingCount;
        protected global::System.Web.UI.WebControls.Label lblAdminCount;
        protected global::System.Web.UI.HtmlControls.HtmlAnchor tabAll;
        protected global::System.Web.UI.HtmlControls.HtmlAnchor tabPending;
        protected global::System.Web.UI.HtmlControls.HtmlAnchor tabApproved;
        protected global::System.Web.UI.WebControls.TextBox txtKeyword;
        protected global::System.Web.UI.WebControls.Button btnSearch;
        protected global::System.Web.UI.WebControls.HyperLink hlClearSearch;
        protected global::System.Web.UI.WebControls.Panel pnlNotice;
        protected global::System.Web.UI.WebControls.Label lblNotice;
        protected global::System.Web.UI.WebControls.DropDownList ddlArticleCategory;
        protected global::System.Web.UI.WebControls.GridView gvArticles;
        protected global::System.Web.UI.WebControls.DetailsView dvSiteStats;
        protected global::System.Web.UI.WebControls.Repeater rptUsers;
        protected global::System.Web.UI.WebControls.Panel pnlEmpty;
        protected global::System.Web.UI.HtmlControls.HtmlGenericControl pagerWrap;
        protected global::Wuqi.Webdiyer.AspNetPager pager;
        protected global::System.Web.UI.WebControls.HiddenField hfDeleteIds;
        protected global::System.Web.UI.WebControls.LinkButton lnkExecuteDelete;
    }
}
