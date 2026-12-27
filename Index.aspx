<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="myasp.Index" %>
<%@ Register Assembly="AspNetPager" Namespace="Wuqi.Webdiyer" TagPrefix="webdiyer" %>

<!DOCTYPE html>
<html lang="zh-CN">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>日志首页 - 日志发布系统</title>
    <link rel="stylesheet" href="css/index.css?v=6" />
    <link rel="stylesheet" href="css/likes.css?v=1" />
</head>
<body class="home-page">
    <form id="homeForm" runat="server">
        <header class="site-header">
            <div class="header-inner">
                <a class="site-brand" href="Index.aspx">
                    <span class="brand-mark">文</span>
                    <span>日志发布系统</span>
                </a>
                <nav class="header-nav">
                    <a class="nav-link active" href="Index.aspx">日志首页</a>
                    <a class="nav-link" href="Publish.aspx">发布日志</a>
                    <asp:HyperLink ID="hlUserManage" runat="server" NavigateUrl="~/UserManage.aspx" CssClass="nav-link" Text="用户管理" Visible="false" />
                    <asp:HyperLink ID="hlUserCenter" runat="server" NavigateUrl="~/UserCenter.aspx" CssClass="nav-link" Text="个人中心" Visible="false" />
                </nav>
                <div class="header-user">
                    <a class="header-edit-link" href="UserEdit.aspx">修改资料</a>
                    <span class="header-user-name"><asp:Label ID="lblHeaderAccount" runat="server" /></span>
                    <asp:Button ID="btnLogout" runat="server" CssClass="header-logout" Text="退出登录" OnClick="btnLogout_Click" />
                </div>
            </div>
        </header>

        <main class="home-container">
            <section class="overview-grid">
                <div class="user-panel panel-card">
                    <img id="profileAvatar" runat="server" class="home-avatar" alt="当前用户头像" />
                    <div class="user-main">
                        <div class="user-name-row">
                            <h1><asp:Label ID="lblAccount" runat="server" /></h1>
                            <span class="role-badge"><asp:Label ID="lblRole" runat="server" /></span>
                        </div>
                        <p class="welcome-line">欢迎回到社区，今天也来记录和分享吧</p>
                        <div class="user-stats">
                            <span>累计登录 <strong><asp:Label ID="lblLoginCount" runat="server" /></strong> 次</span>
                            <span>注册于 <strong><asp:Label ID="lblCreateTime" runat="server" /></strong></span>
                        </div>
                    </div>
                </div>

                <div class="weather-panel panel-card">
                    <div class="weather-top">
                        <span class="weather-source">高德实时天气</span>
                        <strong class="weather-city"><asp:Label ID="lblWeatherCity" runat="server" Text="洛阳" /></strong>
                    </div>
                    <div class="weather-body">
                        <div class="weather-temp"><asp:Label ID="lblWeatherTemp" runat="server" Text="--" /></div>
                        <div class="weather-detail">
                            <div class="weather-text"><asp:Label ID="lblWeatherText" runat="server" Text="加载中" /></div>
                            <div class="weather-date"><asp:Label ID="lblWeatherDate" runat="server" /></div>
                            <div class="weather-update"><asp:Label ID="lblWeatherUpdate" runat="server" /></div>
                        </div>
                    </div>
                </div>
            </section>

            <section class="article-section panel-card">
                <div class="section-head">
                    <div>
                        <h2>社区日志</h2>
                        <p>共 <strong><asp:Label ID="lblTotalCount" runat="server" Text="0" /></strong> 篇日志，按发布时间从新到旧排列</p>
                    </div>
                    <span class="permission-hint"><asp:Label ID="lblPermissionHint" runat="server" /></span>
                </div>

                <div class="article-filter-bar">
                    <label class="filter-label" for="<%= ddlCategoryFilter.ClientID %>">分类筛选</label>
                    <asp:DropDownList ID="ddlCategoryFilter" runat="server" CssClass="filter-select">
                        <asp:ListItem Value="" Text="全部分类" Selected="True" />
                        <asp:ListItem Value="技术编程" Text="技术编程" />
                        <asp:ListItem Value="校园学习" Text="校园学习" />
                        <asp:ListItem Value="新闻资讯" Text="新闻资讯" />
                        <asp:ListItem Value="文体生活" Text="文体生活" />
                        <asp:ListItem Value="系统帮助" Text="系统帮助" />
                    </asp:DropDownList>
                    <label class="filter-label" for="txtKeyword">关键字</label>
                    <asp:TextBox ID="txtKeyword" runat="server" ClientIDMode="Static" CssClass="filter-input" MaxLength="50" placeholder="输入标题或正文关键字" />
                    <asp:Button ID="btnFilterSearch" runat="server" CssClass="filter-btn primary" Text="查询" OnClick="btnFilterSearch_Click" />
                    <asp:Button ID="btnFilterReset" runat="server" CssClass="filter-btn" Text="重置" OnClick="btnFilterReset_Click" />
                    <asp:Label ID="lblFilterTip" runat="server" CssClass="filter-tip" />
                </div>

                <asp:Panel ID="pnlNotice" runat="server" CssClass="notice-bar" Visible="false">
                    <asp:Label ID="lblNotice" runat="server" />
                </asp:Panel>

                <div class="list-toolbar">
                    <div class="select-actions">
                        <button type="button" class="tool-btn" id="btnSelectAll">全选</button>
                        <button type="button" class="tool-btn" id="btnSelectNone">全不选</button>
                        <button type="button" class="tool-btn" id="btnSelectInvert">反选</button>
                        <span class="selected-info">已选 <strong id="selectedCount">0</strong> 篇</span>
                    </div>
                    <button type="button" class="batch-delete-btn" id="btnBatchDelete">批量删除</button>
                </div>

                <div class="article-list">
                    <asp:Repeater ID="rptArticles" runat="server" OnItemDataBound="rptArticles_ItemDataBound">
                        <HeaderTemplate>
                            <div class="article-head-row">
                                <div class="head-check">选择</div>
                                <div>日志标题与内容摘要</div>
                                <div>作者与发布时间</div>
                                <div class="head-actions">操作</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <article class="article-item">
                                <div class="col-check">
                                    <input type="checkbox" runat="server" id="chkSelect" class="article-check" />
                                    <span runat="server" id="spanNoPermission" class="no-permission-mark">—</span>
                                </div>
                                <div class="col-main">
                                    <h3 class="article-title">
                                        <span class="category-pill"><%#: Eval("Category") %></span>
                                        <a href='<%# "Comment.aspx?id=" + Eval("Id") %>'><%#: Eval("Title") %></a>
                                    </h3>
                                    <p class="article-summary"><%#: FormatSummary(Convert.ToString(Eval("Content"))) %></p>
                                </div>
                                <div class="col-author">
                                    <div class="author-name"><%#: Eval("AuthorDisplay") %></div>
                                    <div class="meta-text"><%#: FormatTime(Eval("CreateTime")) %></div>
                                    <div class="meta-text">阅读 <%#: Eval("ReadCount") %> · 评论 <%#: Eval("CommentCount") %></div>
                                </div>
                                <div class="col-actions">
                                    <button type="button" class="row-btn like-btn js-like-btn <%# (bool)Eval("IsLiked") ? "liked" : "" %>" data-article-id='<%# Eval("Id") %>'><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 21.35l-1.45-1.32C5.4 15.36 2 12.28 2 8.5 2 5.42 4.42 3 7.5 3c1.74 0 3.41.81 4.5 2.09C13.09 3.81 14.76 3 16.5 3 19.58 3 22 5.42 22 8.5c0 3.78-3.4 6.86-8.55 11.54L12 21.35z" /></svg><span class="like-label"><%# (bool)Eval("IsLiked") ? "已点赞" : "点赞" %></span><span class="like-count"><%# Eval("LikesCount") %></span></button>
                                    <a class="row-btn view-btn" href='<%# "Comment.aspx?id=" + Eval("Id") %>'>查看</a>
                                    <asp:Panel ID="pnlManage" runat="server" CssClass="manage-actions">
                                        <a class="row-btn edit-btn" href='<%# "Publish.aspx?id=" + Eval("Id") %>'>修改</a>
                                        <button type="button" class="row-btn delete-btn delete-trigger" data-id='<%# Eval("Id") %>'>删除</button>
                                    </asp:Panel>
                                </div>
                            </article>
                        </ItemTemplate>
                    </asp:Repeater>

                    <asp:Panel ID="pnlEmpty" runat="server" CssClass="empty-state" Visible="false">
                        <strong>暂时没有日志</strong>
                        <p>可以点击右上角“发布日志”写下第一篇内容。</p>
                    </asp:Panel>
                </div>

                <div class="pager-bar">
                    <div class="home-pager">
                        <webdiyer:AspNetPager ID="pager" runat="server"
                            PageSize="8"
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

        <asp:HiddenField ID="hfDeleteIds" runat="server" />
        <asp:Button ID="btnExecuteDelete" runat="server" CssClass="hidden-submit" Text="执行删除" OnClick="btnExecuteDelete_Click" />
    </form>

    <div class="confirm-bubble" id="deleteBubble" hidden role="dialog" aria-labelledby="bubbleTitle">
        <div class="bubble-title" id="bubbleTitle">确认删除日志</div>
        <p class="bubble-text" id="bubbleText">确定要删除选中的日志吗？</p>
        <p class="bubble-warning">日志下的评论和回复也会一并删除，此操作不可撤销。</p>
        <div class="bubble-actions">
            <button type="button" class="bubble-cancel" id="cancelDeleteBtn">取消</button>
            <button type="button" class="bubble-confirm" id="confirmDeleteBtn">确认删除</button>
        </div>
    </div>

    <script src="js/jquery.min.js"></script>
    <script src="js/likes.js?v=1"></script>
    <script>
        (function ($) {
            var pendingIds = [];

            function selectableChecks() {
                return $('.article-check:visible:not(:disabled)');
            }

            function refreshSelectedCount() {
                $('#selectedCount').text(selectableChecks().filter(':checked').length);
            }

            function hideBubble() {
                $('#deleteBubble').prop('hidden', true);
                pendingIds = [];
            }

            function positionBubble(anchor) {
                var bubble = $('#deleteBubble');
                bubble.prop('hidden', false);
                var rect = anchor.getBoundingClientRect();
                var bubbleWidth = bubble.outerWidth();
                var bubbleHeight = bubble.outerHeight();
                var left = rect.left + rect.width / 2 - bubbleWidth / 2;
                left = Math.max(12, Math.min(window.innerWidth - bubbleWidth - 12, left));
                var top = rect.bottom + 10;
                if (top + bubbleHeight > window.innerHeight - 12) {
                    top = Math.max(12, rect.top - bubbleHeight - 10);
                }
                bubble.css({ top: top + 'px', left: left + 'px' });
            }

            function showDeleteBubble(anchor, ids) {
                pendingIds = ids;
                if (pendingIds.length === 0) {
                    $('#bubbleText').text('请先勾选要删除的日志。');
                    $('#confirmDeleteBtn').prop('hidden', true);
                } else {
                    $('#bubbleText').text('确定要删除选中的 ' + pendingIds.length + ' 篇日志吗？');
                    $('#confirmDeleteBtn').prop('hidden', false);
                }
                $('#confirmDeleteBtn').prop('disabled', false).text('确认删除');
                positionBubble(anchor);
            }

            $(function () {
                $('#btnSelectAll').on('click', function () {
                    selectableChecks().prop('checked', true);
                    refreshSelectedCount();
                });
                $('#btnSelectNone').on('click', function () {
                    selectableChecks().prop('checked', false);
                    refreshSelectedCount();
                });
                $('#btnSelectInvert').on('click', function () {
                    selectableChecks().each(function () {
                        $(this).prop('checked', !$(this).prop('checked'));
                    });
                    refreshSelectedCount();
                });
                $(document).on('change', '.article-check', refreshSelectedCount);

                $('.delete-trigger').on('click', function (e) {
                    e.stopPropagation();
                    showDeleteBubble(this, [$(this).data('id')]);
                });
                $('#btnBatchDelete').on('click', function (e) {
                    e.stopPropagation();
                    var ids = selectableChecks().filter(':checked').map(function () {
                        return parseInt($(this).val(), 10);
                    }).get();
                    showDeleteBubble(this, ids);
                });

                $('#cancelDeleteBtn').on('click', hideBubble);
                $(document).on('click', function (e) {
                    if (!$(e.target).closest('#deleteBubble').length) {
                        hideBubble();
                    }
                });
                $(document).on('keydown', function (e) {
                    if (e.key === 'Escape') {
                        hideBubble();
                    }
                });

                $('#confirmDeleteBtn').on('click', function () {
                    if (pendingIds.length === 0) {
                        hideBubble();
                        return;
                    }
                    $('#<%= hfDeleteIds.ClientID %>').val(pendingIds.join(','));
                    $('#confirmDeleteBtn').prop('disabled', true).text('处理中…');
                    $('#<%= btnExecuteDelete.ClientID %>').click();
                });
            });
        }(jQuery));
    </script>
    <ai:AiAssistant ID="aiAssistant" runat="server" />
</body>
</html>
