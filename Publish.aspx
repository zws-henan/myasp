<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Publish.aspx.cs" Inherits="myasp.Publish" ValidateRequest="false" %>

<!DOCTYPE html>
<html lang="zh-CN">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>发布日志 - 日志发布系统</title>
    <link rel="stylesheet" href="css/index.css?v=5" />
    <link rel="stylesheet" href="KindEditor/themes/default/default.css" />
    <link rel="stylesheet" href="css/publish.css?v=2" />
</head>
<body class="publish-page">
    <form id="publishForm" runat="server">
        <header class="site-header">
            <div class="header-inner">
                <a class="site-brand" href="Index.aspx">
                    <span class="brand-mark">文</span>
                    <span>日志发布系统</span>
                </a>
                <nav class="header-nav">
                    <a class="nav-link" href="Index.aspx">日志首页</a>
                    <a class="nav-link active" href="Publish.aspx">发布日志</a>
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

        <main class="publish-container">
            <section class="panel-card publish-panel">
                <div class="publish-head">
                    <div>
                        <span class="publish-mode-tag" id="modeTag" runat="server">发布日志</span>
                        <h1><asp:Label ID="lblHeading" runat="server" /></h1>
                        <p class="publish-subtitle">使用富文本编辑器撰写正文，支持排版样式、链接和图片上传</p>
                    </div>
                    <a id="backLink" runat="server" class="publish-back-link" href="Index.aspx">返回日志首页</a>
                </div>

                <asp:Panel ID="pnlEditMeta" runat="server" CssClass="publish-meta-bar" Visible="false">
                    <span>日志 ID：<strong><asp:Label ID="lblArticleId" runat="server" /></strong></span>
                    <span>原作者：<strong><asp:Label ID="lblAuthor" runat="server" /></strong></span>
                    <span>发布时间：<strong><asp:Label ID="lblCreateTime" runat="server" /></strong></span>
                    <span>阅读/获赞：<strong><asp:Label ID="lblMetaStats" runat="server" /></strong></span>
                </asp:Panel>

                <asp:Panel ID="pnlNotice" runat="server" CssClass="notice-bar" Visible="false">
                    <asp:Label ID="lblNotice" runat="server" />
                </asp:Panel>

                <asp:Panel ID="pnlEditorForm" runat="server" CssClass="publish-body">
                    <div class="publish-field">
                        <div class="publish-label-row">
                            <label for="<%= ddlCategory.ClientID %>" class="publish-label">日志分类</label>
                            <span class="publish-counter">用于首页分类筛选与检索归类</span>
                        </div>
                        <asp:DropDownList ID="ddlCategory" runat="server" ClientIDMode="Static" CssClass="publish-category-select">
                            <asp:ListItem Value="技术编程" Text="技术编程" Selected="True" />
                            <asp:ListItem Value="校园学习" Text="校园学习" />
                            <asp:ListItem Value="新闻资讯" Text="新闻资讯" />
                            <asp:ListItem Value="文体生活" Text="文体生活" />
                            <asp:ListItem Value="系统帮助" Text="系统帮助" />
                        </asp:DropDownList>
                    </div>

                    <div class="publish-field">
                        <div class="publish-label-row">
                            <label for="<%= txtTitle.ClientID %>" class="publish-label">日志标题</label>
                            <span class="publish-counter" id="titleCounter">0 / 100</span>
                        </div>
                        <asp:TextBox ID="txtTitle" runat="server" MaxLength="100" ClientIDMode="Static" CssClass="publish-title-input" placeholder="请输入日志标题（1–100 个字）" />
                    </div>

                    <div class="publish-field publish-content-field">
                        <div class="publish-label-row">
                            <label for="txtContent" class="publish-label">正文内容</label>
                            <span class="publish-editor-hint">可拖拽调整编辑器高度，点击“图片”可上传本地配图</span>
                        </div>
                        <asp:TextBox ID="txtContent" runat="server" TextMode="MultiLine" Rows="18" ClientIDMode="Static" CssClass="publish-content-textarea" />
                    </div>

                    <div class="publish-client-tip" id="clientTitleTip" style="display:none;"></div>
                    <div class="publish-actions">
                        <asp:HyperLink ID="hlCancel" runat="server" CssClass="publish-cancel-btn" Text="取消" NavigateUrl="~/Index.aspx" />
                        <asp:Button ID="btnSave" runat="server" CssClass="publish-save-btn" Text="确定并保存" OnClick="btnSave_Click" />
                    </div>
                </asp:Panel>
            </section>
        </main>

        <asp:HiddenField ID="hfArticleId" runat="server" Value="0" />
    </form>

    <script src="js/jquery.min.js"></script>
    <script src="KindEditor/kindeditor-all-min.js"></script>
    <script src="KindEditor/lang/zh-CN.js"></script>
    <script>
        KindEditor.ready(function (K) {
            window.keEditor = K.create('#txtContent', {
                themeType: 'default',
                uploadJson: 'Handlers/KindEditorUpload.ashx',
                allowFileManager: false,
                filterMode: true,
                urlType: '',
                width: '100%',
                height: '430px',
                resizeType: 1,
                items: [
                    'source', '|', 'formatblock', 'fontname', 'fontsize', '|',
                    'forecolor', 'hilitecolor', 'bold', 'italic', 'underline', 'strikethrough', '|',
                    'justifyleft', 'justifycenter', 'justifyright', 'justifyfull', 'lineheight',
                    'insertorderedlist', 'insertunorderedlist', 'indent', 'outdent', '|',
                    'image', 'link', 'unlink', 'table', 'code', 'hr', '|',
                    'plainpaste', 'wordpaste', 'clearhtml', 'removeformat', '|', 'preview', 'fullscreen'
                ]
            });
        });

        (function ($) {
            function updateTitleCounter() {
                $('#titleCounter').text(($('#txtTitle').val() || '').length + ' / 100');
            }

            $('#txtTitle').on('input change', function () {
                $('#clientTitleTip').hide();
                updateTitleCounter();
            });
            updateTitleCounter();

            $('#<%= btnSave.ClientID %>').on('click', function (e) {
                if (window.keEditor) {
                    window.keEditor.sync();
                }
                var title = ($('#txtTitle').val() || '').replace(/^\s+|\s+$/g, '');
                if (!title) {
                    e.preventDefault();
                    $('#txtTitle').focus();
                    $('#clientTitleTip').text('请输入日志标题后再保存。').show();
                }
            });
        }(jQuery));
    </script>
    <ai:AiAssistant ID="aiAssistant" runat="server" />
</body>
</html>
