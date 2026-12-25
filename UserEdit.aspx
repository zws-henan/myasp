<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserEdit.aspx.cs" Inherits="myasp.UserEdit" %>

<!DOCTYPE html>
<html lang="zh-CN">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>修改个人资料 - 日志发布系统</title>
    <link rel="stylesheet" href="css/index.css?v=5" />
    <link rel="stylesheet" href="css/user-edit.css?v=1" />
</head>
<body class="edit-profile-page">
    <form id="profileForm" runat="server" enctype="multipart/form-data">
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
                    <a class="nav-link active" href="UserEdit.aspx">修改资料</a>
                </nav>
                <div class="header-user">
                    <span class="header-user-name"><asp:Label ID="lblHeaderAccount" runat="server" /></span>
                    <asp:Button ID="btnLogout" runat="server" CssClass="header-logout" Text="退出登录" OnClick="btnLogout_Click" />
                </div>
            </div>
        </header>

        <main class="edit-container">
            <section class="panel-card edit-card">
                <div class="edit-card-head">
                    <div>
                        <h1>修改个人资料</h1>
                        <p>完善你的个人资料，点击确定后立即保存</p>
                    </div>
                    <a class="plain-back-link" href="Index.aspx">返回首页</a>
                </div>

                <asp:Panel ID="pnlNotice" runat="server" CssClass="notice-bar" Visible="false">
                    <asp:Label ID="lblNotice" runat="server" />
                </asp:Panel>

                <div class="edit-layout">
                    <aside class="avatar-side">
                        <div class="edit-avatar-ring">
                            <img id="editAvatar" runat="server" class="edit-avatar" alt="当前头像" />
                        </div>
                        <div class="edit-side-account"><asp:Label ID="lblSideAccount" runat="server" /></div>
                        <div class="edit-side-caption">当前头像</div>
                        <asp:FileUpload ID="fileAvatar" runat="server" CssClass="edit-file-input" accept=".jpg,.jpeg,.png,.gif" />
                        <div class="avatar-file-tip" id="editAvatarFileTip"></div>
                        <p class="avatar-side-hint">可重新上传头像，支持 JPG / PNG / GIF，不超过 2MB；保存时自动添加“河南科技大学”右下角水印。不选择文件则保留原头像。</p>
                    </aside>

                    <div class="edit-fields">
                        <div class="edit-grid">
                            <div class="edit-field">
                                <label for="<%= txtAccount.ClientID %>">登录账号</label>
                                <asp:TextBox ID="txtAccount" runat="server" CssClass="edit-input" ReadOnly="true" />
                                <span class="field-hint">登录账号只读，不可修改</span>
                            </div>
                            <div class="edit-field">
                                <label for="<%= ddlSex.ClientID %>">性别</label>
                                <asp:DropDownList ID="ddlSex" runat="server" CssClass="edit-select">
                                    <asp:ListItem Value="0" Text="男" />
                                    <asp:ListItem Value="1" Text="女" />
                                </asp:DropDownList>
                            </div>

                            <div class="edit-field">
                                <label for="<%= txtBirthday.ClientID %>">生日</label>
                                <asp:TextBox ID="txtBirthday" runat="server" TextMode="Date" CssClass="edit-input" />
                                <span class="field-hint">格式：年-月-日，可留空</span>
                            </div>
                            <div class="edit-field">
                                <label for="<%= txtPhone.ClientID %>">联系电话</label>
                                <asp:TextBox ID="txtPhone" runat="server" CssClass="edit-input" MaxLength="30" placeholder="手机号或固定电话" />
                            </div>

                            <div class="edit-field">
                                <label for="<%= txtQq.ClientID %>">QQ 号码</label>
                                <asp:TextBox ID="txtQq" runat="server" CssClass="edit-input" MaxLength="20" placeholder="5–12 位数字" />
                            </div>
                            <div class="edit-field">
                                <label for="<%= txtEmail.ClientID %>">电子邮箱</label>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="edit-input" MaxLength="100" placeholder="例如 name@example.com" />
                            </div>
                        </div>

                        <div class="region-block">
                            <label class="region-title">所在地区（省 / 市 / 区县）</label>
                            <div class="region-selects">
                                <select name="province" id="regionProvince" class="edit-select region-select" aria-label="省份"></select>
                                <select name="city" id="regionCity" class="edit-select region-select" aria-label="城市"></select>
                                <select name="district" id="regionDistrict" class="edit-select region-select" aria-label="区县"></select>
                            </div>
                            <div class="region-tip" id="regionTip"></div>
                        </div>

                        <div class="edit-actions">
                            <a class="edit-cancel-btn" href="Index.aspx">取消</a>
                            <asp:Button ID="btnSave" runat="server" CssClass="edit-save-btn" Text="确定并保存" OnClick="btnSave_Click" />
                        </div>
                    </div>
                </div>
            </section>
        </main>
    </form>

    <script src="js/jquery.min.js"></script>
    <script src="js/area-data.js"></script>
    <script src="js/region-cascader.js"></script>
    <script>
        (function ($) {
            window.RegionCascader.init({
                provinceSelector: '#regionProvince',
                citySelector: '#regionCity',
                districtSelector: '#regionDistrict',
                tipSelector: '#regionTip',
                initial: <%= InitialRegionJson %>
            });

            $('#<%= fileAvatar.ClientID %>').on('change', function () {
                var input = this;
                if (!input.files || !input.files.length) {
                    return;
                }
                var file = input.files[0];
                if (!/\.(jpe?g|png|gif)$/i.test(file.name) || file.size > 2 * 1024 * 1024) {
                    $('#editAvatarFileTip').text('文件不符合要求，请选择不超过 2MB 的 JPG/PNG/GIF 图片。');
                    $(input).val('');
                    return;
                }
                var reader = new FileReader();
                reader.onload = function (e) {
                    $('#<%= editAvatar.ClientID %>').attr('src', e.target.result);
                };
                reader.readAsDataURL(file);
            });

            $('#<%= btnSave.ClientID %>').on('click', function (e) {
                var p = $('#regionProvince').val();
                var c = $('#regionCity').val();
                var d = $('#regionDistrict').val();
                if (!p || !c || !d) {
                    e.preventDefault();
                    $('#regionTip').addClass('is-warning').text('请完整选择省、市、区县三项后再保存。');
                    $('html, body').animate({ scrollTop: $('.region-block').offset().top - 140 }, 180);
                }
            });
        }(jQuery));
    </script>
    <ai:AiAssistant ID="aiAssistant" runat="server" />
</body>
</html>
