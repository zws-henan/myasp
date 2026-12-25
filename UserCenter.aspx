<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserCenter.aspx.cs" Inherits="myasp.UserCenter" %>
<%@ Register Assembly="AspNetPager" Namespace="Wuqi.Webdiyer" TagPrefix="webdiyer" %>

<!DOCTYPE html>
<html lang="zh-CN">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>个人中心 - 日志发布系统</title>
    <link rel="stylesheet" href="css/index.css?v=5" />
    <link rel="stylesheet" href="css/likes.css?v=1" />
    <link rel="stylesheet" href="css/center.css?v=2" />
</head>
<body class="center-page">
    <form id="centerForm" runat="server">
        <header class="site-header">
            <div class="header-inner">
                <a class="site-brand" href="Index.aspx">
                    <span class="brand-mark">文</span>
                    <span>日志发布系统</span>
                </a>
                <nav class="header-nav">
                    <a class="nav-link" href="Index.aspx">日志首页</a>
                    <a class="nav-link" href="Publish.aspx">发布日志</a>
                    <a class="nav-link active" href="UserCenter.aspx">个人中心</a>
                </nav>
                <div class="header-user">
                    <span class="header-user-name"><asp:Label ID="lblHeaderAccount" runat="server" /></span>
                    <asp:Button ID="btnLogout" runat="server" CssClass="header-logout" Text="退出登录" OnClick="btnLogout_Click" />
                </div>
            </div>
        </header>

        <main class="center-container">
            <section class="center-hero">
                <div class="center-profile">
                    <img id="centerAvatar" runat="server" class="center-avatar" alt="我的头像" />
                    <div class="center-profile-text">
                        <div class="center-name-row">
                            <h1><asp:Label ID="lblAccount" runat="server" /></h1>
                            <span class="normal-user-badge">普通用户</span>
                            <a class="profile-edit-link" href="UserEdit.aspx">修改资料</a>
                        </div>
                        <p>在这里查看我的创作足迹、点赞记录和评论互动</p>
                        <div class="center-sub-meta">
                            <span>累计登录 <strong><asp:Label ID="lblLoginCount" runat="server" /></strong> 次</span>
                            <span>注册于 <strong><asp:Label ID="lblRegisterTime" runat="server" /></strong></span>
                        </div>
                    </div>
                </div>

                <div class="center-summary-cards">
                    <a class="summary-card" id="cardPublish" runat="server" href="UserCenter.aspx?tab=publish">
                        <span class="summary-label">我发布的文章</span>
                        <strong class="summary-number"><asp:Label ID="lblPublishSummary" runat="server" Text="0" /></strong>
                    </a>
                    <a class="summary-card" id="cardLike" runat="server" href="UserCenter.aspx?tab=like">
                        <span class="summary-label">我点赞过</span>
                        <strong class="summary-number"><asp:Label ID="lblLikeSummary" runat="server" Text="0" /></strong>
                    </a>
                    <a class="summary-card" id="cardComment" runat="server" href="UserCenter.aspx?tab=comment">
                        <span class="summary-label">我评论过</span>
                        <strong class="summary-number"><asp:Label ID="lblCommentSummary" runat="server" Text="0" /></strong>
                    </a>
                </div>
            </section>

            <section class="panel-card center-main-panel">
                <div class="center-tabs">
                    <a id="tabPublish" runat="server" href="UserCenter.aspx?tab=publish" class="center-tab">我发布的</a>
                    <a id="tabLike" runat="server" href="UserCenter.aspx?tab=like" class="center-tab">我点赞的</a>
                    <a id="tabComment" runat="server" href="UserCenter.aspx?tab=comment" class="center-tab">我评论过的</a>
                </div>

                <div class="center-section-head">
                    <div>
                        <h2><asp:Label ID="lblSectionTitle" runat="server" /></h2>
                        <p><asp:Label ID="lblSectionDesc" runat="server" /></p>
                    </div>
                    <span class="section-total">共 <strong><asp:Label ID="lblSectionTotal" runat="server" Text="0" /></strong> 条</span>
                </div>

                <div class="center-list" id="centerListContainer">
                    <asp:Repeater ID="rptItems" runat="server" OnItemDataBound="rptItems_ItemDataBound">
                        <ItemTemplate>
                            <article class="center-card" data-article-id='<%# Eval("ArticleId") %>' data-comment-id='<%# Eval("CommentId") %>'>
                                <div class="center-card-body">
                                    <asp:HyperLink ID="hlTitle" runat="server" CssClass="center-item-title" />
                                    <asp:Panel ID="pnlSummary" runat="server">
                                        <p class="center-item-summary"><%#: FormatSummary(Convert.ToString(Eval("Content"))) %></p>
                                    </asp:Panel>

                                    <asp:Panel ID="pnlCommentMeta" runat="server" CssClass="my-comment-box" Visible="false">
                                        <div class="quote-label">我的评论</div>
                                        <div class="quote-content"><%#: Eval("MyCommentContent") %></div>
                                    </asp:Panel>

                                    <div class="center-item-meta">
                                        <span><asp:Label ID="lblTimeLabel" runat="server" /> <strong><asp:Label ID="lblTimeValue" runat="server" /></strong></span>
                                        <asp:Panel ID="pnlStats" runat="server" CssClass="inline-stats">
                                            <span>阅读 <strong><%#: Eval("ReadCount") %></strong></span>
                                            <span>获赞 <strong><%#: Eval("LikesCount") %></strong></span>
                                        </asp:Panel>
                                        <asp:Panel ID="pnlAuthor" runat="server" CssClass="inline-stats" Visible="false">
                                            <span>日志作者：<strong><%#: Eval("AuthorDisplay") %></strong></span>
                                        </asp:Panel>
                                    </div>
                                </div>

                                <div class="center-card-actions">
                                    <asp:Panel ID="pnlLikeAction" runat="server" Visible="false">
                                        <button type="button" class="like-btn liked js-like-btn" data-article-id='<%# Eval("ArticleId") %>'><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 21.35l-1.45-1.32C5.4 15.36 2 12.28 2 8.5 2 5.42 4.42 3 7.5 3c1.74 0 3.41.81 4.5 2.09C13.09 3.81 14.76 3 16.5 3 19.58 3 22 5.42 22 8.5c0 3.78-3.4 6.86-8.55 11.54L12 21.35z" /></svg><span class="like-label">已点赞</span><span class="like-count"><%# Eval("LikesCount") %></span></button>
                                    </asp:Panel>
                                    <asp:HyperLink ID="hlView" runat="server" CssClass="center-action-btn view-btn" Text="查看详情" />
                                    <asp:HyperLink ID="hlEdit" runat="server" CssClass="center-action-btn edit-btn" Text="修改" />
                                </div>
                            </article>
                        </ItemTemplate>
                    </asp:Repeater>

                    <asp:Panel ID="pnlEmpty" runat="server" CssClass="center-empty" Visible="false">
                        <strong><asp:Label ID="lblEmptyTitle" runat="server" Text="暂无记录" /></strong>
                        <p><asp:Label ID="lblEmptyDesc" runat="server" /></p>
                        <a class="empty-link" href="Index.aspx">去日志首页看看</a>
                    </asp:Panel>
                </div>

                <div class="pager-bar" id="pagerWrap" runat="server" visible="false">
                    <div class="home-pager">
                        <webdiyer:AspNetPager ID="pager" runat="server"
                            PageSize="6"
                            LayoutType="Div"
                            PagingButtonType="Text"
                            ShowCustomInfoSection="Left"
                            CustomInfoHTML="第 %CurrentPageIndex% / %PageCount% 页"
                            ShowPageIndexBox="Never"
                            NumericButtonCount="5"
                            FirstPageText="首页"
                            PrevPageText="上一页"
                            NextPageText="下一页"
                            LastPageText="尾页"
                            ShowFirstLast="True"
                            ShowPrevNext="True"
                            OnPageChanged="pager_PageChanged" />
                    </div>
                </div>
            </section>
        </main>

        <asp:HiddenField ID="hfActiveTab" runat="server" />
    </form>

    <script src="js/jquery.min.js"></script>
    <script src="js/likes.js?v=2"></script>
    <script>
        (function ($) {
            $(document).on('like:changed', function (e, result, articleId) {
                if ($('#<%= hfActiveTab.ClientID %>').val() !== 'like' || !result || result.isLiked !== false) {
                    return;
                }

                var $target = $('.center-card').filter(function () {
                    return String($(this).data('article-id')) === String(articleId);
                });

                $target.slideUp(150, function () {
                    $(this).remove();
                    if ($('.center-card').length === 0) {
                        window.location.reload();
                    }
                });

                var $summary = $('#<%= lblLikeSummary.ClientID %>');
                var nextSummary = Math.max(0, (parseInt($summary.text(), 10) || 0) - 1);
                $summary.text(nextSummary);

                var $sectionTotal = $('#<%= lblSectionTotal.ClientID %>');
                var nextTotal = Math.max(0, (parseInt($sectionTotal.text(), 10) || 0) - 1);
                $sectionTotal.text(nextTotal);
            });
        }(jQuery));
    </script>
    <ai:AiAssistant ID="aiAssistant" runat="server" />
</body>
</html>
