<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reply.aspx.cs" Inherits="myasp.Reply" %>

<!DOCTYPE html>
<html lang="zh-CN">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>回复评论 - 日志发布系统</title>
    <link rel="stylesheet" href="css/index.css?v=3" />
    <link rel="stylesheet" href="css/comment.css?v=1" />
</head>
<body class="reply-popup-page">
    <form id="replyForm" runat="server">
    <main class="popup-page-wrap">
        <asp:Panel ID="pnlError" runat="server" CssClass="popup-card popup-error-card" Visible="false">
            <div class="popup-badge">回复窗口</div>
            <h1>无法提交回复</h1>
            <p><asp:Label ID="lblError" runat="server" /></p>
            <button type="button" class="popup-cancel-btn" onclick="window.close(); return false;">关闭窗口</button>
        </asp:Panel>

        <asp:Panel ID="pnlSuccess" runat="server" CssClass="popup-card popup-success-card" Visible="false">
            <div class="success-icon-circle">✓</div>
            <h1>回复成功</h1>
            <p>窗口即将自动关闭，并刷新父页面显示最新回复。</p>
            <button type="button" class="popup-submit-btn" onclick="window.close(); return false;">立即关闭窗口</button>
        </asp:Panel>

        <asp:Panel ID="pnlReplyForm" runat="server" CssClass="popup-card">
            <div class="popup-badge">window.open 独立回复窗口</div>
            <h1><asp:Label ID="lblHeading" runat="server" Text="回复评论" /></h1>

            <div class="reply-context-box">
                <div class="context-article">所属日志：<asp:Label ID="lblContextArticle" runat="server" /></div>
                <div class="context-target">回复对象：<strong><asp:Label ID="lblContextTarget" runat="server" /></strong></div>
                <div class="context-quote"><asp:Label ID="lblContextContent" runat="server" /></div>
            </div>

            <label class="popup-label" for="<%= txtReply.ClientID %>">回复内容</label>
            <asp:TextBox ID="txtReply" runat="server" TextMode="MultiLine" Rows="5" MaxLength="255"
                CssClass="reply-editor" placeholder="输入你的回复内容…" />

            <div class="popup-counter-row">
                <span class="prefix-tip" id="popupPrefixTip"><asp:Label ID="lblPrefixTip" runat="server" /></span>
                <span class="char-counter" id="popupCharCounter">0</span>
            </div>

            <asp:Label ID="lblFormError" runat="server" CssClass="popup-form-error" Visible="false" />

            <div class="popup-buttons">
                <button type="button" class="popup-cancel-btn" id="btnCancelReply">取消</button>
                <asp:Button ID="btnSubmitReply" runat="server" CssClass="popup-submit-btn" Text="确定" OnClick="btnSubmitReply_Click" />
            </div>
        </asp:Panel>
    </main>
    </form>

    <script src="js/jquery.min.js"></script>
    <script>
        (function ($) {
            var maxLength = <%= maxInputLength %>;
            var $editor = $('#<%= txtReply.ClientID %>');

            function updateCounter() {
                $('#popupCharCounter').text($editor.val().length + ' / ' + maxLength);
            }

            $editor.on('input', function () {
                if (this.value.length > maxLength) {
                    this.value = this.value.substring(0, maxLength);
                }
                updateCounter();
            });

            $('#btnCancelReply').on('click', function () {
                window.close();
            });

            $editor.trigger('focus');
        }(jQuery));
    </script>
</body>
</html>
