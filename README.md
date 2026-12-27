# myasp — 基于 RAG 向量语义检索的论坛系统

ASP.NET Web Forms（.NET Framework 4.7.2）+ MySQL 的论坛系统，配套 Python FastAPI + LangChain + ChromaDB + `bge-small-zh-v1.5` 的语义检索服务（RAG），网站右侧内置 AI 智能助手对话框。

## 一、功能概览

- **论坛核心**：注册/登录（MD5、图形验证码、服务条款、记住我 7 天、账号审核拦截、姓名 AJAX 查重、头像 2MB 与“河南科技大学”水印）、日志首页（分页、全选/反选、权限单删/批删、高德天气）、日志详情（阅读量、评论/回复、弹窗回复）、点赞（联合唯一索引防重复、AJAX 不刷新）、个人中心（仅普通用户）、资料修改（省市区三联动）、用户管理（仅管理员、禁删管理员、删除用户保留文章并显示“用户已注销”、双向审核、最后登录时间）。
- **日志发布**：KindEditor 本地富文本 + 本地图片上传（服务端 XSS 清洗，详情页安全渲染富文本/纯文本），发布或修改后跳转详情页。
- **AI 智能助手与向量检索**：
  - 右侧固定（`fixed`）悬浮对话框，支持左边缘拖拽调宽（280–680px，双击手柄恢复默认 320px）；往右拖窄到 240px 以下自动折叠为右侧窄条，点击窄条恢复之前的宽度；折叠状态与宽度自动记忆。
  - 通过 ASP.NET 同源代理 `Handlers/AiChat.ashx` 调用 FastAPI `/search`，避免跨域；`Web.config` 的 `AiAssistantMode` 支持 `http`（真实 RAG）与 `static`（静态演示）。
  - **自动增量同步**：发布、修改、删除（含批量删除）日志时，SQL 事务提交成功后自动调用向量库增量接口，实时更新语义索引；同步失败不影响网站数据库业务。
- **内置帮助文章**：数据库脚本已包含以 `admin` 身份发布的 3 篇说明文章（《怎么发布或修改日志？》《为什么提示账号未审核？》《删除日志会删掉评论吗？》），与侧边栏快捷问题一一对应，入库后即可检索推荐。

## 二、为什么拉下代码不能直接跑 RAG？

为了保持 Git 仓库轻量且跨机器可用，以下本地产物**未放进仓库**（已在 `.gitignore` 忽略）：

| 目录/文件 | 原因 | 如何获得 |
|---|---|---|
| `agentDemo/.venv/` | Python 虚拟环境体积大，且启动器写死本机绝对路径 | 脚本自动创建（或手动 `python -m venv .venv`） |
| `agentDemo/models/` | `bge-small-zh-v1.5` 权重文件约 91MB，不适合放代码仓库 | 从 ModelScope / HuggingFace 下载一次（见下文） |
| `agentDemo/chroma_article_db/` | 本地向量索引数据库，属于生成数据 | 首次启动脚本会自动调用 `/ingest` 从 MySQL 生成 |

网站代码和 Python 源码（`agentDemo/api.py` 等）、依赖版本清单（`agentDemo/requirements.txt`）、完整数据库导出文件（根目录 `database.sql`）以及一键启动脚本均已包含在仓库中。

## 三、环境准备

- **Visual Studio 2022（较新版本）或 Visual Studio 2026**：安装“.NET 桌面开发 / ASP.NET 和 Web 开发”工作负载，包含 **.NET Framework 4.7.2 目标包**。项目解决方案为 `myasp.slnx`（也可用 MSBuild 直接编译 `myasp.csproj`）。
- **MySQL 8.0+**：本机运行，默认端口 `3306`。代码默认连接账号为 `root`、密码为 `123456`、数据库名为 `articlesystem`（若你的密码不同，需按下文同步修改）。
- **Python 3.12.x（64 位）**：推荐 `3.12.10`。安装时勾选 `Add python.exe to PATH` 及 `py launcher`（Windows 安装包默认包含）。官方安装包：`https://www.python.org/ftp/python/3.12.10/python-3.12.10-amd64.exe`。
  - 不建议用 3.13+：仓库依赖锁定版本中的部分包按 3.12 验证过。
  - 不要直接装微软商店占位 `python.exe`。

## 四、配置步骤（按顺序做一遍即可）

### 1. 导入 MySQL 数据库

根目录的 `database.sql` 是符合课程作业规范的完整一键建库脚本（文件头注释含测试账号说明；SQL 内含 `CREATE DATABASE IF NOT EXISTS articlesystem` 与 `USE articlesystem`），包含全部 5 张表（`article`、`comment`、`likes`、`reply`、`users`）的建表语句、主键、`likes` 唯一约束、**4 组外键关联**、`category` 分类字段，以及当前基础数据（60 篇文章、3 篇 `admin` 说明文章、演示用户等）。

- **命令行导入**（在项目根目录执行）：

  ```powershell
  mysql -uroot -p123456 --default-character-set=utf8mb4 < database.sql
  ```

  > 已在旧版库上导入过数据的电脑，如需补加分类字段与外键，可执行 `Database/AddCategoryAndForeignKeys.sql`（迁移脚本只能执行一次，不要重复执行）。

  如果你的 root 密码不同，把 `-p123456` 换成你的密码。
- **图形工具导入**：也可以用 Navicat / DataGrip / DBeaver 直接对数据库连接运行该 SQL 文件（文件内已含建库和 `USE`，导入时会重建这 5 张表，注意不要往已有同名表的重要数据上重复导入）。

导入后默认包含的可用演示账号（密码均为 `123456`）：

| 账号 | 角色 | 审核状态 | 说明 |
|---|---|---|---|
| `王晓明` | 普通用户 | 已审核 | 可正常登录测试发布、点赞、个人中心 |
| `李思雨` | 普通用户 | 已审核 | 同上 |
| `陈宇航` | 普通用户 | 待审核 | 用于测试“账号未审核”拦截 |
| `赵一诺` | 普通用户 | 待审核 | 同上 |
| `教研管理员` | 管理员 | 已审核 | 可进入用户管理页审核/删除用户 |
| `运营管理员` | 管理员 | 已审核 | 同上 |

> 说明：导出库中原有的 `admin`（ID=1 的内置管理员）和 `zhangsan` 密码不是 `123456`，密码哈希原样保留。如果不清楚它们的原密码，可用上面的演示账号登录；`admin` 发布的文章仍然显示作者为 `admin`。

如果你的 MySQL **root 密码不是 `123456`**（或数据库名/地址不同），需要同步改这 3 处：
1. `Web.config` 里 `<add name="ArticleSystem" connectionString="...Pwd=123456..." />`
2. `agentDemo/api.py` 顶部的 `_MYSQL` 字典（`password="123456"`）
3. `agentDemo/ingest.py` 里的 `pymysql.connect(... password="123456" ...)`

### 2. 下载嵌入模型 `bge-small-zh-v1.5`

模型需放在固定路径 **`agentDemo/models/bge-small-zh-v1.5/`** 下（注意：模型文件直接放在这个目录里，不要再多套一层 `bge-small-zh-v1.5` 子文件夹）。

**方式 A：命令行下载（推荐，自动放好全部文件）**

在 `agentDemo` 目录下执行（使用 modelscope 官方 CLI）：

```powershell
cd agentDemo
python -m pip install modelscope -i https://pypi.tuna.tsinghua.edu.cn/simple
modelscope download --model BAAI/bge-small-zh-v1.5 --local_dir ./models/bge-small-zh-v1.5
```

**方式 B：浏览器手动下载**

从以下任一页面进入“文件 / Files”列表下载：
- ModelScope（国内访问快）：https://www.modelscope.cn/models/BAAI/bge-small-zh-v1.5/files
- HuggingFace：https://huggingface.co/BAAI/bge-small-zh-v1.5/tree/main

下载后放进 `agentDemo/models/bge-small-zh-v1.5/`，目录结构应如下（`README.md` 可不下）：

```text
agentDemo/models/bge-small-zh-v1.5/
├── config.json
├── config_sentence_transformers.json
├── model.safetensors          ← 约 91MB 的模型权重
├── modules.json
├── sentence_bert_config.json
├── special_tokens_map.json
├── tokenizer.json
├── tokenizer_config.json
└── vocab.txt
```

### 3. 一键启动 Python RAG 服务（推荐）

在仓库根目录**双击 `start-rag.bat`**（或在 PowerShell 中执行 `.\start-rag.ps1`）。脚本会自动完成：

1. 检查本地模型文件是否齐全（缺文件会打印明确的下载地址和放置路径）；
2. 检测 `agentDemo\.venv` 是否存在且指向有效解释器；若不存在或从别的电脑拷来导致路径失效，自动用本机 Python 3.12 重新生成；
3. 检测核心依赖是否可导入，缺失时自动通过清华 PyPI 镜像（失败自动回退官方源）按 `requirements.txt` 安装；
4. 在**新命令行窗口**中启动 FastAPI（监听 `http://127.0.0.1:8000`），并等待模型与向量库初始化完成；
5. 检测向量库是否为空（或用 `-RebuildIndex` 参数强制重建），若为空自动从 MySQL `article` 表调 `/ingest` 全量建立向量索引。

常用命令：

```powershell
# 正常一键启动
.\start-rag.bat

# 强制从 MySQL 全量重建向量库（若服务已在运行，也会直接执行全量重建）
powershell -ExecutionPolicy Bypass -File .\start-rag.ps1 -RebuildIndex
```

**停止 RAG 服务**：直接关闭新弹出的运行 `uvicorn` 的 Python 命令行窗口即可。

**手动启动方式（备用）**：

```powershell
cd agentDemo
py -3.12 -m venv .venv
.\.venv\Scripts\python.exe -m pip install -r requirements.txt -i https://pypi.tuna.tsinghua.edu.cn/simple
.\.venv\Scripts\python.exe -m uvicorn api:app --host 127.0.0.1 --port 8000
```

> 首次全量索引可手动调用接口触发：`Invoke-RestMethod -Method Post -Uri http://127.0.0.1:8000/ingest`（或在终端执行 `curl.exe -X POST http://127.0.0.1:8000/ingest`）。
> 若离线期间手动改过数据库里的文章导致向量不一致，调用一次 `/ingest` 全量刷新即可（日常网页内的发布/修改/删除会自动增量同步，不需要手动 ingest）。

### 4. 启动 ASP.NET 网站并验证

1. 用 Visual Studio 打开 `myasp.slnx`，等待 NuGet 自动还原 `packages.config` 中的包（`MySql.Data 6.10.9`、`AspNetPager 7.5.1`、`Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1`）。
2. 确认 `Web.config` 的 AI 配置（默认已开启真实 RAG）：
   - `AiAssistantMode` = `http`
   - `AiAssistantEndpoint` = `/Handlers/AiChat.ashx`
   - `AiRagSearchUrl` = `http://127.0.0.1:8000/search`
   - `AiRagUpsertUrl` = `http://127.0.0.1:8000/article/upsert`
   - `AiRagDeleteUrl` = `http://127.0.0.1:8000/article/delete`
3. 按 `Ctrl+F5` 运行网站（端口由你本机 Visual Studio / IIS Express 分配），用 `王晓明 / 123456` 登录。
4. 在右侧 AI 智能助手点击快捷问题（如“怎么发布或修改日志？”）或输入技术问题，会返回文字说明与推荐文章卡片，点击卡片进入 `Comment.aspx` 详情页。
5. 自行发布一篇带特定关键词的日志，稍等片刻后即可在侧边栏通过语义检索搜到；修改或删除该日志也会实时同步到向量库。

## 五、可选本地配置

- **高德天气 Key**：仓库根目录已附带 `appSettings.local.config`（内含演示用的高德 Web 服务 Key），`Web.config` 通过 `<appSettings file="appSettings.local.config">` 自动合并读取，**克隆拉下来无需任何配置即可显示天气**。若该 Key 过期、超额或你想换成自己的 Key，直接修改 `appSettings.local.config` 中的 `value` 即可：
  ```xml
  <?xml version="1.0" encoding="utf-8"?>
  <appSettings>
    <add key="AmapWebServiceKey" value="你的高德Web服务Key" />
  </appSettings>
  ```
- **纯静态演示模式**：不想跑 Python 只想看网页界面时，把 `Web.config` 中 `AiAssistantMode` 的值改为 `static`，侧边栏即使用本地预设回复，不依赖 FastAPI。

## 六、常见问题排查

| 现象 | 原因与解决办法 |
|---|---|
| 脚本提示缺少 `model.safetensors` 等模型文件 | 模型权重未入 Git，按“第四步-2”下载 `bge-small-zh-v1.5` 放到 `agentDemo/models/bge-small-zh-v1.5/` |
| 脚本提示“没有找到 Python 3.12” | 电脑只装了商店占位 `python.exe` 或其他版本，按“三、环境准备”安装官方 Python 3.12.10 |
| 侧边栏气泡提示“暂时无法连接 RAG 检索服务” | FastAPI 没启动，先运行 `start-rag.bat`；若 8000 端口被其他程序占用需先释放 |
| 侧边栏能回复但“没有找到语义相近的日志” | 向量库为空（首次未建索引），运行 `start-rag.ps1 -RebuildIndex` 或调用 `POST /ingest` |
| 首次安装依赖很慢或失败 | 脚本默认使用清华镜像，PyTorch 包体较大；网络差时可配置代理或换网络后重跑脚本 |
| 导入数据库报字符集排序规则错误 | SQL 使用 `utf8mb4_0900_ai_ci`，请使用 **MySQL 8.0 及以上**（不要用 5.7 导入） |

## 七、目录结构说明（关键部分）

```text
myasp/
├── Index.aspx / Comment.aspx / Publish.aspx   # 首页、详情、发布页
├── Handlers/AiChat.ashx(.cs)                  # AI 侧边栏同源代理（转发 FastAPI /search 并包装卡片结构）
├── Handlers/KindEditorUpload.ashx(.cs)        # 富文本图片上传接口
├── Controls/AiAssistant.ascx(.cs)             # 右侧共享 AI 助手用户控件
├── js/ai-assistant.js                         # 侧边栏交互、拖拽调宽、折叠与响应适配
├── Services/VectorSyncHelper.cs               # 日志增删改后调用向量库增量接口
├── DAL/ArticleRepository.cs                   # 文章数据访问（事务提交后触发向量同步）
├── database.sql                               # 完整数据库一键建库脚本（含外键与测试账号说明）
├── Database/                                  # 历次增量迁移 SQL（加外键与分类、加 likes 等）
├── start-rag.bat / start-rag.ps1              # 一键启动 RAG 服务脚本
└── agentDemo/                                 # Python RAG 服务
    ├── api.py                                 # FastAPI 入口：/search、/ingest、/article/upsert、/article/delete
    ├── ingest.py                              # 独立全量入库脚本（注意为追加模式，日常请用 /ingest）
    ├── search.py                              # 命令行检索测试脚本
    └── requirements.txt                       # Python 依赖精确版本清单
```
