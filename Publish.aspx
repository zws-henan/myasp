<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Publish.aspx.cs" Inherits="myasp.Publish" %>

<!DOCTYPE html>
<html lang="zh-CN">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>日志发布 - 日志发布系统</title>
    <link rel="stylesheet" href="css/index.css" />
</head>
<body class="placeholder-page">
    <main class="placeholder-card">
        <div class="placeholder-tag" id="modeTag" runat="server">发布日志</div>
        <h1><asp:Label ID="lblHeading" runat="server" /></h1>
        <p class="placeholder-desc"><asp:Label ID="lblDesc" runat="server" /></p>
        <div class="placeholder-detail" id="detailBox" runat="server" Visible="false">
            <div class="detail-line"><strong>日志 ID：</strong><asp:Label ID="lblArticleId" runat="server" /></div>
            <div class="detail-line"><strong>当前作者：</strong><asp:Label ID="lblAuthor" runat="server" /></div>
            <div class="detail-line"><strong>发布时间：</strong><asp:Label ID="lblCreateTime" runat="server" /></div>
            <h3><asp:Label ID="lblTitle" runat="server" /></h3>
            <pre id="preContent" runat="server"></pre>
        </div>
        <div class="placeholder-actions">
            <a class="back-btn" href="Index.aspx">返回日志首页</a>
        </div>
    </main>
</body>
</html>
