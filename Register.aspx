<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="myasp.Register" %>

<!DOCTYPE html>
<html lang="zh-CN">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>用户注册 - 日志发布系统</title>
    <link rel="stylesheet" href="css/auth.css" />
</head>
<body class="auth-page register-page">
    <main class="auth-shell register-shell">
        <section class="brand-panel register-brand">
            <div class="brand-badge">JOIN · US</div>
            <h1>创建账号<br />开启你的日志记录</h1>
            <p>加入社区，和志同道合的朋友分享想法</p>
            <ul class="register-tips">
                <li>姓名即登录账号，支持中文、字母、数字和下划线</li>
                <li>密码需同时包含英文字母和数字</li>
                <li>头像支持 JPG、PNG、GIF，大小不超过 2MB</li>
                <li>注册后需等待管理员审核通过</li>
            </ul>
            <div class="brand-orbit orbit-one"></div>
            <div class="brand-orbit orbit-two"></div>
        </section>

        <section class="form-panel">
            <div class="form-inner register-form-inner">
                <div class="mobile-brand">日志发布系统</div>
                <div class="form-heading register-heading">
                    <h2>注册新账号</h2>
                    <p>填写以下信息完成注册</p>
                </div>

                <asp:Panel ID="pnlMessage" runat="server" CssClass="alert alert-error" Visible="false">
                    <asp:Label ID="lblMessage" runat="server" />
                </asp:Panel>

                <asp:Panel ID="pnlSuccess" runat="server" CssClass="success-panel" Visible="false">
                    <div class="success-check">✓</div>
                    <h3>注册成功！</h3>
                    <p>账号 <strong><asp:Label ID="lblSuccessAccount" runat="server" /></strong> 已创建，当前状态为<strong>未审核</strong>。</p>
                    <p class="success-sub">管理员审核通过后，你才能登录论坛。你的注册时间已记录到数据库。</p>
                    <a class="primary-btn link-button" href="Login.aspx?registered=1">返回登录</a>
                </asp:Panel>

                <form id="registerForm" runat="server" enctype="multipart/form-data" class="auth-form register-form" autocomplete="off">
                    <div class="field-group">
                        <label for="<%= txtAccount.ClientID %>">姓名 <span class="label-note">（用于登录的账号）</span></label>
                        <div class="input-wrap">
                            <asp:TextBox ID="txtAccount" runat="server" CssClass="form-input" MaxLength="30" placeholder="2–30 位中文、字母、数字或下划线" />
                        </div>
                        <div class="field-tip" id="accountTip">输入后自动检测姓名（账号）是否可用</div>
                    </div>

                    <div class="register-grid">
                        <div class="field-group">
                            <label for="<%= txtPassword.ClientID %>">密码</label>
                            <div class="input-wrap">
                                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-input" MaxLength="32" placeholder="6–32 位，数字+英文" />
                            </div>
                            <div class="field-tip" id="passwordTip">需同时包含英文字母和数字</div>
                        </div>
                        <div class="field-group">
                            <label for="<%= txtConfirmPassword.ClientID %>">确认密码</label>
                            <div class="input-wrap">
                                <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" CssClass="form-input" MaxLength="32" placeholder="再次输入密码" />
                            </div>
                            <div class="field-tip" id="confirmTip">两次输入需保持一致</div>
                        </div>
                    </div>

                    <div class="field-group">
                        <label for="<%= fileAvatar.ClientID %>">头像上传 <span class="label-note">（选填）</span></label>
                        <div class="avatar-upload-row">
                            <div class="avatar-preview-box">
                                <img id="avatarPreview" src="images/avatar-default.gif" alt="头像预览" />
                            </div>
                            <div class="upload-control-box">
                                <asp:FileUpload ID="fileAvatar" runat="server" accept=".jpg,.jpeg,.png,.gif" CssClass="file-input" />
                                <div class="field-tip">支持 JPG / PNG / GIF，最大 2MB；保存时会自动添加右下角“河南科技大学”水印</div>
                            </div>
                        </div>
                    </div>

                    <label class="checkbox-label terms-label">
                        <asp:CheckBox ID="chkTerms" runat="server" />
                        <span>我已阅读并同意<a href="#termsModal" id="openRegisterTerms" class="terms-link">《服务条款》</a>，理解新账号需审核</span>
                    </label>

                    <asp:Button ID="btnRegister" runat="server" CssClass="primary-btn" Text="注 册" OnClick="btnRegister_Click" />
                    <div class="switch-page">已有账号？<a href="Login.aspx">返回登录</a></div>
                </form>
            </div>
        </section>
    </main>

    <div class="terms-mask" id="termsModal" hidden>
        <div class="terms-dialog" role="dialog" aria-modal="true" aria-labelledby="termsTitle">
            <h3 id="termsTitle">社区服务条款</h3>
            <ol>
                <li>请文明发言，尊重其他用户，不发布违法或侵权内容。</li>
                <li>新注册账号默认为未审核状态，需管理员审核后方可登录。</li>
                <li>头像与昵称应文明友善，不得冒用他人身份。</li>
            </ol>
            <button type="button" class="terms-close" id="closeRegisterTerms">我知道了</button>
        </div>
    </div>

    <script src="js/jquery.min.js"></script>
    <script>
        (function ($) {
            var accountTimer = null;
            var checkSequence = 0;

            function syncRegisterButton() {
                $('#<%= btnRegister.ClientID %>').prop('disabled', !$('#<%= chkTerms.ClientID %>').prop('checked'));
            }

            function checkAccountNow() {
                var account = $.trim($('#<%= txtAccount.ClientID %>').val());
                var $tip = $('#accountTip');
                checkSequence++;
                var currentSequence = checkSequence;

                if (!account) {
                    $tip.removeClass('tip-success tip-error').text('输入后自动检测姓名（账号）是否可用');
                    return;
                }

                $tip.removeClass('tip-success tip-error').text('正在检查账号是否可用…');
                $.ajax({
                    url: 'Handlers/CheckAccount.ashx',
                    type: 'GET',
                    dataType: 'json',
                    cache: false,
                    data: { account: account }
                }).done(function (result) {
                    if (currentSequence !== checkSequence) {
                        return;
                    }
                    $tip.toggleClass('tip-success', result.available)
                        .toggleClass('tip-error', !result.available)
                        .text(result.message);
                }).fail(function () {
                    if (currentSequence === checkSequence) {
                        $tip.removeClass('tip-success').addClass('tip-error').text('账号检测请求失败，请稍后重试');
                    }
                });
            }

            $(function () {
                syncRegisterButton();
                $('#<%= chkTerms.ClientID %>').on('change', syncRegisterButton);

                $('#<%= txtAccount.ClientID %>').on('input', function () {
                    clearTimeout(accountTimer);
                    accountTimer = setTimeout(checkAccountNow, 350);
                }).on('blur', function () {
                    clearTimeout(accountTimer);
                    checkAccountNow();
                });

                $('#<%= txtPassword.ClientID %>, #<%= txtConfirmPassword.ClientID %>').on('input', function () {
                    var password = $('#<%= txtPassword.ClientID %>').val();
                    var confirmPassword = $('#<%= txtConfirmPassword.ClientID %>').val();
                    var $passwordTip = $('#passwordTip');
                    var $confirmTip = $('#confirmTip');

                    if (!password) {
                        $passwordTip.removeClass('tip-success tip-error').text('需同时包含英文字母和数字');
                    } else if (/^(?=.*[A-Za-z])(?=.*\d)[^\s]{6,32}$/.test(password)) {
                        $passwordTip.removeClass('tip-error').addClass('tip-success').text('密码复杂度符合要求');
                    } else {
                        $passwordTip.removeClass('tip-success').addClass('tip-error').text('密码需为 6–32 位且同时包含英文和数字');
                    }

                    if (!confirmPassword) {
                        $confirmTip.removeClass('tip-success tip-error').text('两次输入需保持一致');
                    } else if (password === confirmPassword) {
                        $confirmTip.removeClass('tip-error').addClass('tip-success').text('两次密码一致');
                    } else {
                        $confirmTip.removeClass('tip-success').addClass('tip-error').text('两次输入的密码不一致');
                    }
                });

                $('#<%= fileAvatar.ClientID %>').on('change', function () {
                    var input = this;
                    if (!input.files || !input.files.length) {
                        return;
                    }
                    var file = input.files[0];
                    var extOk = /\.(jpe?g|png|gif)$/i.test(file.name);
                    if (!extOk || file.size > 2 * 1024 * 1024) {
                        alert(!extOk ? '只支持 JPG、PNG、GIF 图片。' : '图片大小不能超过 2MB。');
                        $(input).val('');
                        $('#avatarPreview').attr('src', 'images/avatar-default.gif');
                        return;
                    }

                    var reader = new FileReader();
                    reader.onload = function (e) {
                        $('#avatarPreview').attr('src', e.target.result);
                    };
                    reader.readAsDataURL(file);
                });

                $('#openRegisterTerms').on('click', function (e) {
                    e.preventDefault();
                    e.stopPropagation();
                    $('#termsModal').prop('hidden', false);
                });
                $('#closeRegisterTerms').on('click', function () {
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
