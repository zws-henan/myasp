<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="myasp.Login" %>

<!DOCTYPE html>
<html lang="zh-CN">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>用户登录 - 日志发布系统</title>
    <link rel="stylesheet" href="css/auth.css" />
</head>
<body class="auth-page">
    <main class="auth-shell">
        <section class="brand-panel">
            <div class="brand-badge">LOG · COMMUNITY</div>
            <h1>记录与分享<br />让每段思考被看见</h1>
            <p>一个温暖、开放的日志交流社区</p>
            <div class="brand-features">
                <div><span class="feature-dot"></span>分享日常与学习心得</div>
                <div><span class="feature-dot"></span>参与讨论，认识同好</div>
                <div><span class="feature-dot"></span>智能推荐你感兴趣的内容</div>
            </div>
            <div class="brand-orbit orbit-one"></div>
            <div class="brand-orbit orbit-two"></div>
        </section>

        <section class="form-panel">
            <div class="form-inner login-form-inner">
                <div class="mobile-brand">日志发布系统</div>
                <div class="form-heading">
                    <h2>欢迎回来</h2>
                    <p>登录账号，继续你的社区之旅</p>
                </div>

                <asp:Panel ID="pnlMessage" runat="server" CssClass="alert alert-error" Visible="false">
                    <asp:Label ID="lblMessage" runat="server" />
                </asp:Panel>

                <form id="loginForm" runat="server" class="auth-form" autocomplete="on">
                    <div class="field-group">
                        <label for="<%= txtAccount.ClientID %>">账号</label>
                        <div class="input-wrap">
                            <span class="input-icon user-icon" aria-hidden="true"></span>
                            <asp:TextBox ID="txtAccount" runat="server" CssClass="form-input" MaxLength="30" placeholder="请输入账号" autocomplete="username" />
                        </div>
                    </div>

                    <div class="field-group">
                        <label for="<%= txtPassword.ClientID %>">密码</label>
                        <div class="input-wrap">
                            <span class="input-icon lock-icon" aria-hidden="true"></span>
                            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-input" MaxLength="64" placeholder="请输入密码" autocomplete="current-password" />
                        </div>
                    </div>

                    <div class="field-group">
                        <label for="<%= txtCaptcha.ClientID %>">验证码</label>
                        <div class="captcha-row">
                            <div class="input-wrap captcha-input">
                                <span class="input-icon code-icon" aria-hidden="true"></span>
                                <asp:TextBox ID="txtCaptcha" runat="server" CssClass="form-input" MaxLength="4" placeholder="输入验证码" autocomplete="off" />
                            </div>
                            <asp:Image ID="imgCaptcha" runat="server" ImageUrl="~/Handlers/Captcha.ashx" CssClass="captcha-image" AlternateText="验证码" ToolTip="点击验证码可刷新" />
                            <button type="button" class="refresh-captcha" id="refreshCaptcha">换一张</button>
                        </div>
                    </div>

                    <div class="form-options">
                        <label class="checkbox-label">
                            <asp:CheckBox ID="chkRemember" runat="server" />
                            <span>记住我（7 天内免登录）</span>
                        </label>
                    </div>

                    <label class="checkbox-label terms-label">
                        <asp:CheckBox ID="chkTerms" runat="server" />
                        <span>我已阅读并同意<a href="#termsModal" id="openLoginTerms" class="terms-link">《服务条款》</a></span>
                    </label>

                    <asp:Button ID="btnLogin" runat="server" CssClass="primary-btn" Text="登 录" OnClick="btnLogin_Click" />
                    <div class="switch-page">还没有账号？<a href="Register.aspx">立即注册</a></div>
                </form>
            </div>
        </section>
    </main>

    <div class="terms-mask" id="termsModal" hidden>
        <div class="terms-dialog" role="dialog" aria-modal="true" aria-labelledby="termsTitle">
            <h3 id="termsTitle">社区服务条款</h3>
            <ol>
                <li>请文明发言，尊重其他用户，不发布违法或侵权内容。</li>
                <li>新注册账号需经管理员审核通过后，方可进入论坛。</li>
                <li>请妥善保管账号和密码，切勿与他人共享。</li>
                <li>登录即表示你理解并同意社区的基本使用规则。</li>
            </ol>
            <button type="button" class="terms-close" id="closeLoginTerms">我知道了</button>
        </div>
    </div>

    <script src="js/jquery.min.js"></script>
    <script>
        (function ($) {
            function syncLoginButton() {
                var checked = $('#<%= chkTerms.ClientID %>').prop('checked');
                $('#<%= btnLogin.ClientID %>').prop('disabled', !checked);
            }

            function refreshCaptcha() {
                var url = 'Handlers/Captcha.ashx?t=' + new Date().getTime();
                $('#<%= imgCaptcha.ClientID %>').attr('src', url);
                $('#<%= txtCaptcha.ClientID %>').val('');
            }

            window.refreshCaptchaOnServer = refreshCaptcha;

            $(function () {
                syncLoginButton();
                $('#<%= chkTerms.ClientID %>').on('change', syncLoginButton);
                $('#<%= imgCaptcha.ClientID %>, #refreshCaptcha').on('click', function (e) {
                    e.preventDefault();
                    refreshCaptcha();
                });

                $('#openLoginTerms').on('click', function (e) {
                    e.preventDefault();
                    e.stopPropagation();
                    $('#termsModal').prop('hidden', false);
                });
                $('#closeLoginTerms').on('click', function () {
                    $('#termsModal').prop('hidden', true);
                });
                $('#termsModal').on('click', function (e) {
                    if (e.target === this) {
                        $(this).prop('hidden', true);
                    }
                });
            });
        }(jQuery));
    </script>
</body>
</html>
