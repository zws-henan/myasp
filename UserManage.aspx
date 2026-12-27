<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserManage.aspx.cs" Inherits="myasp.UserManage" %>
<%@ Register Assembly="AspNetPager" Namespace="Wuqi.Webdiyer" TagPrefix="webdiyer" %>

<!DOCTYPE html>
<html lang="zh-CN">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>用户管理 - 日志发布系统</title>
    <link rel="stylesheet" href="css/index.css?v=5" />
    <link rel="stylesheet" href="css/user-manage.css?v=2" />
</head>
<body class="um-page">
    <form id="umForm" runat="server">
        <header class="site-header">
            <div class="header-inner">
                <a class="site-brand" href="Index.aspx">
                    <span class="brand-mark">文</span>
                    <span>日志发布系统</span>
                </a>
                <nav class="header-nav">
                    <a class="nav-link" href="Index.aspx">日志首页</a>
                    <a class="nav-link" href="Publish.aspx">发布日志</a>
                    <a class="nav-link active" href="UserManage.aspx">用户管理</a>
                </nav>
                <div class="header-user">
                    <a class="header-edit-link" href="UserEdit.aspx">修改资料</a>
                    <span class="header-user-name"><asp:Label ID="lblHeaderAccount" runat="server" /></span>
                    <asp:Button ID="btnLogout" runat="server" CssClass="header-logout" Text="退出登录" OnClick="btnLogout_Click" />
                </div>
            </div>
        </header>

        <main class="um-container">
            <section class="um-summary">
                <div class="um-stat-card">
                    <span>全部用户</span>
                    <strong><asp:Label ID="lblTotalCount" runat="server" Text="0" /></strong>
                </div>
                <div class="um-stat-card">
                    <span>普通用户</span>
                    <strong><asp:Label ID="lblNormalCount" runat="server" Text="0" /></strong>
                </div>
                <div class="um-stat-card pending">
                    <span>待审核用户</span>
                    <strong><asp:Label ID="lblPendingCount" runat="server" Text="0" /></strong>
                </div>
                <div class="um-stat-card admin">
                    <span>管理员账号</span>
                    <strong><asp:Label ID="lblAdminCount" runat="server" Text="0" /></strong>
                </div>
            </section>

            <section class="panel-card um-panel">
                <div class="um-toolbar">
                    <div class="um-status-tabs">
                        <a id="tabAll" runat="server" href="UserManage.aspx" class="um-tab">全部用户</a>
                        <a id="tabPending" runat="server" href="UserManage.aspx?status=pending" class="um-tab">待审核</a>
                        <a id="tabApproved" runat="server" href="UserManage.aspx?status=approved" class="um-tab">已通过审核</a>
                    </div>
                    <div class="um-search">
                        <asp:TextBox ID="txtKeyword" runat="server" CssClass="um-search-input" placeholder="搜索账号或电话" MaxLength="50" />
                        <asp:Button ID="btnSearch" runat="server" CssClass="um-search-btn" Text="搜索" OnClick="btnSearch_Click" />
                        <asp:HyperLink ID="hlClearSearch" runat="server" NavigateUrl="~/UserManage.aspx" CssClass="um-clear-link" Text="重置" Visible="false" />
                    </div>
                </div>

                <asp:Panel ID="pnlNotice" runat="server" CssClass="notice-bar" Visible="false">
                    <asp:Label ID="lblNotice" runat="server" />
                </asp:Panel>

                <div class="um-batch-bar">
                    <label class="um-select-all">
                        <input type="checkbox" id="chkSelectAll" />
                        <span>全选当前页普通用户</span>
                    </label>
                    <span class="um-selected-info">已选 <strong id="selectedCount">0</strong> 个</span>
                    <button type="button" id="btnBatchDelete" class="um-batch-delete">批量删除</button>
                    <span class="um-rule-hint">管理员账号不可删除；删除普通用户后其日志与评论保留</span>
                </div>

                <div class="um-table-wrap">
                    <table class="um-table">
                        <thead>
                            <tr>
                                <th style="width:48px;">选择</th>
                                <th>用户</th>
                                <th>联系方式</th>
                                <th>生日与地区</th>
                                <th>审核状态</th>
                                <th>角色</th>
                                <th>登录次数</th>
                                <th>最后登录时间</th>
                                <th>注册时间</th>
                                <th>操作</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand" OnItemDataBound="rptUsers_ItemDataBound">
                                <ItemTemplate>
                                    <tr data-user-id='<%# Eval("Id") %>'>
                                        <td>
                                            <asp:Panel ID="pnlCheck" runat="server">
                                                <input type="checkbox" class="user-select-chk" value='<%# Eval("Id") %>' />
                                            </asp:Panel>
                                            <asp:Label ID="lblNoCheck" runat="server" CssClass="um-dash" Text="—" Visible="false" />
                                        </td>
                                        <td>
                                            <div class="um-user-cell">
                                                <img class="um-avatar" src='<%# FormatAvatar(Eval("ImageUrl")) %>' alt="头像" />
                                                <div>
                                                    <div class="um-account"><%#: Eval("Account") %></div>
                                                    <div class="um-sex"><%# FormatSex(Eval("Sex")) %></div>
                                                </div>
                                            </div>
                                        </td>
                                        <td>
                                            <div class="um-contact-line">电话：<span><%#: FormatDash(Eval("Phone")) %></span></div>
                                            <div class="um-contact-line">QQ：<%#: FormatDash(Eval("Qq")) %></div>
                                            <div class="um-contact-line um-email">邮箱：<%#: FormatDash(Eval("Email")) %></div>
                                        </td>
                                        <td>
                                            <div class="um-contact-line">生日：<span><%# FormatDate(Eval("Birthday")) %></span></div>
                                            <div class="um-address"><%#: FormatDash(Eval("Address")) %></div>
                                        </td>
                                        <td><span id="statusBadge" runat="server" class="um-status-badge"></span></td>
                                        <td><span id="roleBadge" runat="server" class="um-role-badge"></span></td>
                                        <td><strong class="um-login-count"><%# Eval("LoginCount") %></strong></td>
                                        <td class="um-time"><%# FormatTime(Eval("LastLoginTime")) %></td>
                                        <td class="um-time"><%# FormatTime(Eval("CreateTime")) %></td>
                                        <td>
                                            <div class="um-actions">
                                                <asp:Panel ID="pnlApproveAction" runat="server" Visible="false">
                                                    <asp:LinkButton ID="lnkApprove" runat="server" CssClass="um-action-link approve" Text="通过审核" CommandName="Approve" CommandArgument='<%# Eval("Id") %>' />
                                                </asp:Panel>
                                                <asp:Panel ID="pnlUnapproveAction" runat="server" Visible="false">
                                                    <asp:LinkButton ID="lnkUnapprove" runat="server" CssClass="um-action-link warn" Text="取消审核" CommandName="Unapprove" CommandArgument='<%# Eval("Id") %>' />
                                                </asp:Panel>
                                                <asp:Panel ID="pnlDeleteAction" runat="server" Visible="false">
                                                    <a href="javascript:void(0)" class="um-action-link danger js-row-delete" data-user-id='<%# Eval("Id") %>'>删除</a>
                                                </asp:Panel>
                                                <asp:Panel ID="pnlAdminProtected" runat="server" CssClass="um-protected-text" Visible="false">
                                                    <span>管理员禁删</span>
                                                </asp:Panel>
                                            </div>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>

                <asp:Panel ID="pnlEmpty" runat="server" CssClass="um-empty" Visible="false">
                    没有符合条件的用户记录。
                </asp:Panel>

                <div class="pager-bar" id="pagerWrap" runat="server" visible="false">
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

            <section class="panel-card um-panel um-article-panel">
                <div class="um-art-toolbar">
                    <div>
                        <h2>日志内容管理</h2>
                        <p>管理员可查看与修改全站日志（GridView 数据绑定展示，点击标题查看详情）</p>
                    </div>
                    <div class="um-art-filter">
                        <label for="<%= ddlArticleCategory.ClientID %>">按分类筛选</label>
                        <asp:DropDownList ID="ddlArticleCategory" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlArticleCategory_Changed" CssClass="um-art-select">
                            <asp:ListItem Value="" Text="全部分类" Selected="True" />
                            <asp:ListItem Value="技术编程" Text="技术编程" />
                            <asp:ListItem Value="校园学习" Text="校园学习" />
                            <asp:ListItem Value="新闻资讯" Text="新闻资讯" />
                            <asp:ListItem Value="文体生活" Text="文体生活" />
                            <asp:ListItem Value="系统帮助" Text="系统帮助" />
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="um-gv-wrap">
                    <asp:GridView ID="gvArticles" runat="server" AutoGenerateColumns="False" AllowPaging="True" PageSize="8"
                        CssClass="um-gv" Width="100%" GridLines="None" EmptyDataText="当前分类下暂无日志数据"
                        OnPageIndexChanging="gvArticles_PageIndexChanging" PagerStyle-CssClass="um-gv-pager">
                        <Columns>
                            <asp:BoundField DataField="Id" HeaderText="ID" ItemStyle-Width="56px" />
                            <asp:TemplateField HeaderText="日志标题">
                                <ItemTemplate>
                                    <a class="um-gv-link" href='<%# "Comment.aspx?id=" + Eval("Id") %>'><%#: Eval("Title") %></a>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Category" HeaderText="分类" ItemStyle-Width="90px" />
                            <asp:BoundField DataField="AuthorDisplay" HeaderText="作者" ItemStyle-Width="110px" />
                            <asp:BoundField DataField="ReadCount" HeaderText="阅读" ItemStyle-Width="70px" />
                            <asp:BoundField DataField="LikesCount" HeaderText="点赞" ItemStyle-Width="70px" />
                            <asp:BoundField DataField="CreateTime" HeaderText="发布时间" DataFormatString="{0:yyyy-MM-dd HH:mm}" ItemStyle-Width="145px" />
                            <asp:TemplateField HeaderText="操作" ItemStyle-Width="80px">
                                <ItemTemplate>
                                    <a class="um-action-link" href='<%# "Publish.aspx?id=" + Eval("Id") %>'>修改</a>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>

                <div class="um-dv-block">
                    <div class="um-dv-title">站点核心数据概览（DetailsView 数据绑定展示）</div>
                    <asp:DetailsView ID="dvSiteStats" runat="server" AutoGenerateRows="False" CssClass="um-dv" Width="100%" GridLines="None" EmptyDataText="暂无统计数据">
                        <Fields>
                            <asp:BoundField DataField="ArticleCount" HeaderText="日志总数（篇）" HeaderStyle-Width="240px" />
                            <asp:BoundField DataField="UserCount" HeaderText="用户总数（人）" HeaderStyle-Width="240px" />
                            <asp:BoundField DataField="CommentCount" HeaderText="评论总数（条）" HeaderStyle-Width="240px" />
                            <asp:BoundField DataField="LikeCount" HeaderText="点赞记录数（条）" HeaderStyle-Width="240px" />
                        </Fields>
                    </asp:DetailsView>
                </div>
            </section>

            <div class="um-bubble" id="deleteBubble" style="display:none;">
                <div class="um-bubble-title" id="bubbleTitle">删除确认</div>
                <div class="um-bubble-body" id="bubbleText"></div>
                <div class="um-bubble-actions">
                    <button type="button" class="um-bubble-cancel" id="btnBubbleCancel">取消</button>
                    <button type="button" class="um-bubble-confirm" id="btnBubbleConfirm">确认删除</button>
                </div>
            </div>

            <asp:HiddenField ID="hfDeleteIds" runat="server" />
            <asp:LinkButton ID="lnkExecuteDelete" runat="server" CssClass="um-hidden-postback" OnClick="lnkExecuteDelete_Click" />
        </main>
    </form>

    <script src="js/jquery.min.js"></script>
    <script>
        (function ($) {
            function syncSelection() {
                var total = $('.user-select-chk').length;
                var checked = $('.user-select-chk:checked').length;
                $('#selectedCount').text(checked);
                $('#chkSelectAll').prop('checked', total > 0 && checked === total);
            }

            $('#chkSelectAll').on('change', function () {
                var checked = $(this).prop('checked');
                $('.user-select-chk').prop('checked', checked);
                syncSelection();
            });

            $(document).on('change', '.user-select-chk', syncSelection);

            function showBubble(title, text, canDelete) {
                $('#bubbleTitle').text(title);
                $('#bubbleText').text(text);
                $('#btnBubbleConfirm').toggle(canDelete === true);
                $('#deleteBubble').stop(true, true).fadeIn(120);
            }

            $(document).on('click', '.js-row-delete', function () {
                var id = $(this).data('user-id');
                $('#<%= hfDeleteIds.ClientID %>').val(id);
                showBubble('删除用户确认', '确定删除这个普通用户吗？其发布的日志和评论会保留，作者将显示为“用户已注销”。', true);
            });

            $('#btnBatchDelete').on('click', function () {
                var ids = $('.user-select-chk:checked').map(function () { return $(this).val(); }).get();
                if (ids.length === 0) {
                    showBubble('请先选择用户', '请勾选要删除的普通用户（管理员账号不可删除，不会被勾选）。', false);
                    return;
                }
                $('#<%= hfDeleteIds.ClientID %>').val(ids.join(','));
                showBubble('批量删除确认', '确定删除选中的 ' + ids.length + ' 个普通用户吗？其发布的日志和评论会保留，作者将显示为“用户已注销”。', true);
            });

            $('#btnBubbleCancel').on('click', function () {
                $('#deleteBubble').fadeOut(120);
            });

            $('#btnBubbleConfirm').on('click', function () {
                $('#deleteBubble').hide();
                __doPostBack('<%= lnkExecuteDelete.UniqueID %>', '');
            });

            $(document).on('keyup', function (e) {
                if (e.keyCode === 27) {
                    $('#deleteBubble').fadeOut(120);
                }
            });
        }(jQuery));
    </script>
    <ai:AiAssistant ID="aiAssistant" runat="server" />
</body>
</html>
