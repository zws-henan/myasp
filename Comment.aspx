<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Comment.aspx.cs" Inherits="myasp.Comment" %>

<!DOCTYPE html>
<html lang="zh-CN">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>日志详情与评论 - 日志发布系统</title>
    <link rel="stylesheet" href="css/index.css?v=5" />
    <link rel="stylesheet" href="css/comment.css?v=2" />
    <link rel="stylesheet" href="css/likes.css?v=1" />
</head>
<body class="detail-page">
    <form id="detailForm" runat="server">
        <header class="site-header">
            <div class="header-inner">
                <a class="site-brand" href="Index.aspx">
                    <span class="brand-mark">文</span>
                    <span>日志发布系统</span>
                </a>
                <nav class="header-nav">
                    <a class="nav-link" href="Index.aspx">日志首页</a>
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

        <main class="detail-container">
            <div class="detail-back-row">
                <a class="back-link" href="Index.aspx">&lsaquo; 返回日志首页</a>
            </div>

            <asp:Panel ID="pnlErrorState" runat="server" CssClass="panel-card detail-missing" Visible="false">
                <h2>无法查看该日志</h2>
                <p><asp:Label ID="lblErrorText" runat="server" Text="日志不存在或已被删除。" /></p>
                <a class="back-btn" href="Index.aspx">返回日志首页</a>
            </asp:Panel>

            <asp:Panel ID="pnlDetailContent" runat="server" Visible="true">
                <article class="panel-card article-detail-card">
                    <div class="detail-author-bar">
                        <div class="detail-author-left">
                            <img id="imgArticleAuthor" runat="server" class="detail-author-avatar" alt="作者头像" />
                            <div>
                                <div class="detail-author-name"><asp:Label ID="lblAuthorName" runat="server" /></div>
                                <div class="detail-sub-info">日志发布人</div>
                            </div>
                        </div>
                        <div class="detail-stats">
                            <span>发布于 <strong><asp:Label ID="lblPublishTime" runat="server" /></strong></span>
                            <span class="stat-dot">&middot;</span>
                            <span>阅读 <strong><asp:Label ID="lblReadCount" runat="server" /></strong> 次</span>
                            <span class="stat-dot">&middot;</span>
                            <span>评论 <strong><asp:Label ID="lblTopCommentCount" runat="server" /></strong> 条</span>
                        </div>
                    </div>
                    <h1 class="detail-title"><asp:Label ID="lblArticleTitle" runat="server" /></h1>
                    <div class="detail-content"><asp:Literal ID="litArticleContent" runat="server" /></div>
                    <div class="detail-action-row">
                        <button type="button" runat="server" id="btnLikeDetail" class="detail-like-btn js-like-btn"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 21.35l-1.45-1.32C5.4 15.36 2 12.28 2 8.5 2 5.42 4.42 3 7.5 3c1.74 0 3.41.81 4.5 2.09C13.09 3.81 14.76 3 16.5 3 19.58 3 22 5.42 22 8.5c0 3.78-3.4 6.86-8.55 11.54L12 21.35z" /></svg><span class="like-label"><asp:Literal ID="litLikeLabel" runat="server" Text="点赞" /></span><span class="like-count"><asp:Literal ID="litLikeCount" runat="server" Text="0" /></span></button>
                        <span class="like-hint">喜欢这篇日志就给作者点个赞吧（再次点击可取消）</span>
                    </div>
                </article>

                <section id="commentEditor" class="panel-card comment-composer-card">
                    <div class="composer-heading">
                        <h2>发布评论</h2>
                        <span>友善交流，理性表达</span>
                    </div>
                    <asp:TextBox ID="txtComment" runat="server" TextMode="MultiLine" MaxLength="255" Rows="4"
                        CssClass="comment-editor" placeholder="写下你的想法，参与讨论…" />
                    <div class="composer-footer">
                        <span class="char-counter" id="commentCharCount">0 / 255</span>
                        <asp:Button ID="btnPostComment" runat="server" CssClass="primary-comment-btn" Text="发布评论" OnClick="btnPostComment_Click" />
                    </div>
                </section>

                <section class="panel-card comment-list-card" id="commentSection">
                    <div class="comment-section-head">
                        <h2>全部评论 <span class="count-pill"><asp:Label ID="lblCommentCount" runat="server" Text="0" /></span></h2>
                        <span class="reply-tip">点击“回复”会在新窗口打开回复页</span>
                    </div>

                    <asp:Panel ID="pnlNotice" runat="server" CssClass="notice-bar" Visible="false">
                        <asp:Label ID="lblNotice" runat="server" />
                    </asp:Panel>

                    <div class="comment-list">
                        <asp:Repeater ID="rptComments" runat="server" OnItemDataBound="rptComments_ItemDataBound">
                            <ItemTemplate>
                                <div class="comment-item" id="comment-<%# Eval("Id") %>">
                                    <img class="comment-avatar" src='<%# FormatAvatar(Eval("AvatarUrl")) %>' alt="评论人头像" />
                                    <div class="comment-body">
                                        <div class="comment-author-line">
                                            <span class="comment-author"><%#: Eval("AuthorDisplay") %></span>
                                            <asp:Label ID="lblOwnerBadge" runat="server" CssClass="owner-badge" Text="楼主" Visible="false" />
                                        </div>
                                        <div class="comment-text"><%#: Eval("Content") %></div>
                                        <div class="comment-meta">
                                            <span class="comment-time"><%#: FormatTime(Eval("CreateTime")) %></span>
                                            <span class="comment-actions">
                                                <button type="button" class="action-text js-open-reply"
                                                    data-comment-id='<%# Eval("Id") %>' data-reply-id="">回复</button>
                                                <button type="button" runat="server" id="btnDeleteComment" class="action-text danger-text delete-comment-btn"
                                                    data-comment-id='<%# Eval("Id") %>'>删除</button>
                                            </span>
                                        </div>

                                        <asp:Panel ID="pnlReplies" runat="server" CssClass="replies-panel">
                                            <asp:Repeater ID="rptReplies" runat="server" OnItemDataBound="rptReplies_ItemDataBound">
                                                <ItemTemplate>
                                                    <div class="reply-item" id="reply-<%# Eval("Id") %>">
                                                        <div class="reply-main"><span class="reply-author"><%#: Eval("AuthorDisplay") %></span><span class="reply-colon">：</span><span class="reply-text"><%#: Eval("Content") %></span></div>
                                                        <div class="reply-meta">
                                                            <span class="reply-time"><%#: FormatTime(Eval("CreateTime")) %></span>
                                                            <span class="reply-actions">
                                                                <button type="button" class="action-text js-open-reply"
                                                                    data-comment-id='<%# Eval("CommentId") %>' data-reply-id='<%# Eval("Id") %>'>回复</button>
                                                                <button type="button" runat="server" id="btnDeleteReply" class="action-text danger-text delete-reply-btn"
                                                                    data-reply-id='<%# Eval("Id") %>'>删除</button>
                                                            </span>
                                                        </div>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                    <asp:Panel ID="pnlEmptyComments" runat="server" CssClass="empty-comments" Visible="false">
                        还没有评论，来发表第一条评论吧。
                    </asp:Panel>
                </section>
            </asp:Panel>
        </main>

        <asp:HiddenField ID="hfArticleId" runat="server" />
        <asp:HiddenField ID="hfDeleteType" runat="server" />
        <asp:HiddenField ID="hfTargetId" runat="server" />
        <asp:Button ID="btnExecuteDelete" runat="server" CssClass="hidden-submit" Text="确认删除" OnClick="btnExecuteDelete_Click" />
    </form>

    <div class="confirm-bubble detail-confirm-bubble" id="detailDeleteBubble" hidden role="dialog" aria-labelledby="detailBubbleTitle">
        <div class="bubble-title" id="detailBubbleTitle">确认删除</div>
        <p class="bubble-text" id="detailBubbleText">确定要删除这条内容吗？</p>
        <p class="bubble-warning" id="detailBubbleWarning">此操作不可撤销。</p>
        <div class="bubble-actions">
            <button type="button" class="bubble-cancel" id="cancelDetailDelete">取消</button>
            <button type="button" class="bubble-confirm" id="confirmDetailDelete">确认删除</button>
        </div>
    </div>

    <script src="js/jquery.min.js"></script>
    <script src="js/likes.js?v=1"></script>
    <script>
        (function ($) {
            function openReplyPopup(commentId, replyId) {
                var url = 'Reply.aspx?commentId=' + encodeURIComponent(commentId);
                if (replyId) {
                    url += '&replyId=' + encodeURIComponent(replyId);
                }
                var width = 560;
                var height = 590;
                var left = Math.max(0, (window.screen.width - width) / 2);
                var top = Math.max(0, (window.screen.height - height) / 2 - 20);
                window.open(url, '_blank', 'width=' + width + ',height=' + height + ',left=' + left + ',top=' + top + ',resizable=yes,scrollbars=yes');
            }

            $(function () {
                $('#<%= txtComment.ClientID %>').on('input', function () {
                    var len = $(this).val().length;
                    $('#commentCharCount').text(len + ' / 255');
                });

                $(document).on('click', '.js-open-reply', function (e) {
                    e.preventDefault();
                    openReplyPopup($(this).data('comment-id'), $(this).data('reply-id'));
                });

                function hideBubble() {
                    $('#detailDeleteBubble').prop('hidden', true);
                }

                function showBubble(anchor, type, id) {
                    var bubble = $('#detailDeleteBubble');
                    $('#hfDeleteType').val(type);
                    $('#hfTargetId').val(id);
                    if (type === 'comment') {
                        $('#detailBubbleText').text('确定删除这条评论吗？');
                        $('#detailBubbleWarning').text('该评论下的所有回复也会一并删除，此操作不可撤销。');
                    } else {
                        $('#detailBubbleText').text('确定删除这条回复吗？');
                        $('#detailBubbleWarning').text('删除后无法恢复。');
                    }

                    bubble.prop('hidden', false);
                    var rect = anchor.getBoundingClientRect();
                    var bw = bubble.outerWidth();
                    var bh = bubble.outerHeight();
                    var left = Math.max(12, Math.min(window.innerWidth - bw - 12, rect.left + rect.width / 2 - bw / 2));
                    var top = rect.bottom + 10;
                    if (top + bh > window.innerHeight - 12) {
                        top = Math.max(12, rect.top - bh - 10);
                    }
                    bubble.css({ top: top + 'px', left: left + 'px' });
                }

                $(document).on('click', '.delete-comment-btn', function (e) {
                    e.stopPropagation();
                    showBubble(this, 'comment', $(this).data('comment-id'));
                });

                $(document).on('click', '.delete-reply-btn', function (e) {
                    e.stopPropagation();
                    showBubble(this, 'reply', $(this).data('reply-id'));
                });

                $('#cancelDetailDelete').on('click', hideBubble);
                $(document).on('click', function (e) {
                    if (!$(e.target).closest('#detailDeleteBubble').length) {
                        hideBubble();
                    }
                });
                $(document).on('keydown', function (e) {
                    if (e.key === 'Escape') {
                        hideBubble();
                    }
                });

                $('#confirmDetailDelete').on('click', function () {
                    $(this).prop('disabled', true).text('处理中…');
                    $('#<%= btnExecuteDelete.ClientID %>').click();
                });
            });
        }(jQuery));
    </script>
    <ai:AiAssistant ID="aiAssistant" runat="server" />
</body>
</html>
