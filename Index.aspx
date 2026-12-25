<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="myasp.Index" %>

<!DOCTYPE html>
<html lang="zh-CN">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>日志首页（占位） - 日志发布系统</title>
    <link rel="stylesheet" href="css/auth.css" />
</head>
<body class="index-page">
    <div class="index-card">
        <div class="index-topline">
            <span class="status-pill">已登录 · 已通过审核</span>
            <form runat="server">
                <asp:Button ID="btnLogout" runat="server" CssClass="logout-btn" Text="退出登录" OnClick="btnLogout_Click" />
            </form>
        </div>

        <div class="profile-header">
            <img id="profileAvatar" runat="server" class="profile-avatar" alt="用户头像" />
            <div>
                <h1>你好，<asp:Label ID="lblAccount" runat="server" /></h1>
                <p>欢迎进入日志社区</p>
            </div>
        </div>

        <div class="info-grid">
            <div class="info-item"><span>账号 ID</span><strong><asp:Label ID="lblUserId" runat="server" /></strong></div>
            <div class="info-item"><span>用户角色</span><strong><asp:Label ID="lblRole" runat="server" /></strong></div>
            <div class="info-item"><span>累计登录次数</span><strong><asp:Label ID="lblLoginCount" runat="server" /></strong></div>
            <div class="info-item"><span>注册时间</span><strong><asp:Label ID="lblCreateTime" runat="server" /></strong></div>
        </div>

        <div class="coming-soon">
            <h3>日志首页占位页</h3>
            <p>登录、免登录验证、审核拦截和登录次数累加已生效。后续可在这里开发日志列表、分页、天气和批量操作等功能。</p>
        </div>
    </div>
</body>
</html>
