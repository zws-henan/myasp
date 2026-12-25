param(
    [switch]$RebuildIndex
)

[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$OutputEncoding = [System.Text.Encoding]::UTF8
$ErrorActionPreference = 'Continue'

$root = $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($root)) {
    $root = Split-Path -Parent $MyInvocation.MyCommand.Path
}
$agentDir = Join-Path $root 'agentDemo'
$venvDir = Join-Path $agentDir '.venv'
$venvPy = Join-Path $venvDir 'Scripts\python.exe'
$reqFile = Join-Path $agentDir 'requirements.txt'
$modelDir = Join-Path $agentDir 'models\bge-small-zh-v1.5'
$baseUrl = 'http://127.0.0.1:8000'

Write-Host '========================================' -ForegroundColor Cyan
Write-Host '  RAG 向量检索服务一键启动脚本' -ForegroundColor Cyan
Write-Host '========================================' -ForegroundColor Cyan

# 1. 基础文件检查
if (-not (Test-Path -LiteralPath (Join-Path $agentDir 'api.py'))) {
    Write-Host "[错误] 未找到 $agentDir\api.py，请确认脚本放在项目根目录。" -ForegroundColor Red
    exit 1
}

# 2. 检查本地嵌入模型
$modelFiles = @('model.safetensors', 'config.json', 'modules.json', 'sentence_bert_config.json', 'tokenizer.json', 'tokenizer_config.json', 'vocab.txt')
$missingModel = @($modelFiles | Where-Object { -not (Test-Path -LiteralPath (Join-Path $modelDir $_)) })
if ($missingModel.Count -gt 0) {
    Write-Host ''
    Write-Host '[缺少嵌入模型] 模型权重文件较大，未放进 Git 仓库，需要先下载一次：' -ForegroundColor Yellow
    Write-Host "  缺少文件：$($missingModel -join ', ')"
    Write-Host '  模型名称：BAAI/bge-small-zh-v1.5（约 100MB）'
    Write-Host "  请放到目录：$modelDir" -ForegroundColor Green
    Write-Host '  下载方式任选其一：'
    Write-Host '    1) 命令行自动下载（推荐国内使用，自动装好目录结构）：'
    Write-Host '       python -m pip install modelscope -i https://pypi.tuna.tsinghua.edu.cn/simple'
    Write-Host "       modelscope download --model BAAI/bge-small-zh-v1.5 --local_dir `"$modelDir`""
    Write-Host '    2) 浏览器手动下载（把所有模型文件直接放进上面的目录，不要再多套一层 bge-small-zh-v1.5 文件夹）：'
    Write-Host '       https://www.modelscope.cn/models/BAAI/bge-small-zh-v1.5/files'
    Write-Host '       https://huggingface.co/BAAI/bge-small-zh-v1.5/tree/main'
    Write-Host ''
    Write-Host '下载完成后重新运行本脚本即可。' -ForegroundColor Yellow
    exit 1
}

# 3. 检测 FastAPI 服务是否已经在运行
function Test-RagService {
    try {
        $null = Invoke-RestMethod -Uri "$baseUrl/openapi.json" -Method Get -TimeoutSec 3
        return $true
    } catch {
        return $false
    }
}

# 4. 准备可用的 Python 3.12 解释器（如果 .venv 已损坏会自动重建）
function Test-Py312 {
    param([string]$exePath)
    if (-not (Test-Path -LiteralPath $exePath)) { return $false }
    try {
        $ver = (& $exePath --version 2>$null | Out-String).Trim()
        return ($LASTEXITCODE -eq 0 -and $ver -match '^Python 3\.12\.')
    } catch {
        return $false
    }
}

$needDeps = $false
$venvOk = Test-Py312 -exePath $venvPy
if ($venvOk) {
    $importTest = & $venvPy -c 'import fastapi, uvicorn, pymysql, torch, chromadb, langchain_core, langchain_chroma, langchain_huggingface, sentence_transformers' 2>&1 | Out-String
    if ($LASTEXITCODE -ne 0) {
        Write-Host '[提示] 现有 .venv 中部分依赖缺失，将自动补装。' -ForegroundColor Yellow
        $needDeps = $true
    }
} else {
    $needDeps = $true
    if (Test-Path -LiteralPath $venvDir) {
        Write-Host '[提示] 检测到现有的 .venv 路径失效（可能从其他电脑拷贝或移动过），正在重新生成 .venv（保留已有依赖包）…' -ForegroundColor Yellow
    } else {
        Write-Host '[提示] 未找到虚拟环境 .venv，准备自动创建…' -ForegroundColor Yellow
    }

    # 查找系统 Python 3.12
    $basePy = $null
    $pyLauncher = Get-Command py.exe -ErrorAction SilentlyContinue
    if ($pyLauncher) {
        $p = (& py -3.12 -c 'import sys; print(sys.executable)' 2>$null | Out-String).Trim()
        if (Test-Py312 -exePath $p) { $basePy = $p }
    }
    if (-not $basePy) {
        $pyCmd = Get-Command python.exe -ErrorAction SilentlyContinue
        if ($pyCmd -and $pyCmd.Source -notlike '*\WindowsApps\*') {
            if (Test-Py312 -exePath $pyCmd.Source) { $basePy = $pyCmd.Source }
        }
    }
    if (-not $basePy) {
        $localAppDataPy = Join-Path $env:LOCALAPPDATA 'Programs\Python\Python312\python.exe'
        if (Test-Py312 -exePath $localAppDataPy) { $basePy = $localAppDataPy }
    }

    if (-not $basePy) {
        Write-Host ''
        Write-Host '[缺少 Python 3.12] 电脑上没有找到 Python 3.12（64 位），请先安装：' -ForegroundColor Red
        Write-Host '  官方下载页：https://www.python.org/ftp/python/3.12.10/python-3.12.10-amd64.exe'
        Write-Host '  安装时请勾选 Add python.exe to PATH，并确认安装了 py launcher。'
        Write-Host '  装好后重新运行本脚本即可（.venv 会自动创建，依赖会自动安装）。'
        Write-Host ''
        exit 1
    }

    # 如果旧 .venv 的 pyvenv.cfg 指向别的路径，覆盖重建即可更新启动器并保留 Lib/site-packages
    & $basePy -m venv $venvDir
    if ($LASTEXITCODE -ne 0 -or -not (Test-Py312 -exePath $venvPy)) {
        # 覆盖失败时清空重建一次
        if ((Test-Path -LiteralPath $venvDir) -and ((Resolve-Path -LiteralPath $venvDir).Path.StartsWith($agentDir))) {
            Remove-Item -LiteralPath $venvDir -Recurse -Force -ErrorAction SilentlyContinue
        }
        & $basePy -m venv $venvDir
    }
    if ($LASTEXITCODE -ne 0 -or -not (Test-Py312 -exePath $venvPy)) {
        Write-Host "[错误] 自动创建 .venv 失败（路径：$venvDir）。" -ForegroundColor Red
        exit 1
    }
    Write-Host "[完成] 虚拟环境已就绪：$venvDir" -ForegroundColor Green
}

# 5. 安装依赖（清华镜像优先，失败回退官方源）
if ($needDeps) {
    Write-Host '[依赖安装] 正在安装/补齐依赖包（首次安装含 PyTorch，包较大，请耐心等待）…' -ForegroundColor Cyan
    & $venvPy -m pip install --disable-pip-version-check -i https://pypi.tuna.tsinghua.edu.cn/simple -r $reqFile
    if ($LASTEXITCODE -ne 0) {
        Write-Host '[提示] 国内镜像安装未成功，改用 PyPI 官方源重试…' -ForegroundColor Yellow
        & $venvPy -m pip install --disable-pip-version-check -r $reqFile
    }
    $importTest2 = & $venvPy -c 'import fastapi, uvicorn, pymysql, torch, chromadb, langchain_core, langchain_chroma, langchain_huggingface, sentence_transformers' 2>&1 | Out-String
    if ($LASTEXITCODE -ne 0) {
        Write-Host '[错误] 依赖安装后仍无法正常导入，请检查网络或上方 pip 报错信息。' -ForegroundColor Red
        exit 1
    }
    Write-Host '[完成] Python 依赖已全部安装并通过导入检查。' -ForegroundColor Green
}

# 6. 启动或复用 FastAPI 服务
$alreadyRunning = Test-RagService
if ($alreadyRunning) {
    Write-Host "[提示] 检测到 RAG 服务已经在 $baseUrl 运行。" -ForegroundColor Yellow
} else {
    $conn = Get-NetTCPConnection -LocalPort 8000 -State Listen -ErrorAction SilentlyContinue
    if ($conn) {
        Write-Host '[错误] 8000 端口已被其他程序占用（非本项目 RAG 接口）。请关闭占用 8000 端口的程序后重试。' -ForegroundColor Red
        exit 1
    }

    Write-Host '[启动] 正在新窗口中启动 FastAPI 服务…' -ForegroundColor Cyan
    Start-Process -FilePath $venvPy -ArgumentList '-m uvicorn api:app --host 127.0.0.1 --port 8000' -WorkingDirectory $agentDir

    $ready = $false
    for ($i = 0; $i -lt 90; $i++) {
        Start-Sleep -Seconds 1
        if (Test-RagService) { $ready = $true; break }
    }
    if (-not $ready) {
        Write-Host '[错误] 服务启动超时。请查看新弹出的 Python 窗口中的报错信息（常见问题：模型文件不完整或端口冲突）。' -ForegroundColor Red
        exit 1
    }
    Write-Host '[完成] FastAPI 服务已启动并加载本地模型完成。' -ForegroundColor Green
}

# 7. 首次启动或显式要求时，全量构建向量索引
$needIngest = $RebuildIndex
if (-not $needIngest) {
    try {
        $probe = Invoke-RestMethod -Uri "$baseUrl/search" -Method Post -ContentType 'application/json; charset=utf-8' -Body '{"query":"索引检测","k":1}' -TimeoutSec 30
        if (($probe | Measure-Object).Count -eq 0) { $needIngest = $true }
    } catch {
        $needIngest = $true
    }
}

if ($needIngest) {
    Write-Host '[向量库] 正在从 MySQL article 表全量构建向量索引（首次或手动重建）…' -ForegroundColor Cyan
    try {
        $res = Invoke-RestMethod -Uri "$baseUrl/ingest" -Method Post -TimeoutSec 600
        Write-Host "[完成] 向量索引已建立，共收录 $($res.indexed) 篇文章。" -ForegroundColor Green
    } catch {
        Write-Host "[错误] 向量索引构建失败：$($_.Exception.Message)" -ForegroundColor Red
        Write-Host '  请确认本机 MySQL 已启动、articlesystem 数据库已导入且账号密码为 root / 123456（与 api.py 中 _MYSQL 一致）。' -ForegroundColor Yellow
        exit 1
    }
}

Write-Host ''
Write-Host '========================================' -ForegroundColor Green
Write-Host '  RAG 服务运行正常！' -ForegroundColor Green
Write-Host "  接口地址：$baseUrl"
Write-Host "  接口文档：$baseUrl/docs"
Write-Host '  停止服务：直接关闭新弹出的 Python (uvicorn) 命令行窗口即可。'
Write-Host '  下一步：用 Visual Studio 启动 ASP.NET 网站并登录，右侧 AI 智能助手即可进行语义检索。'
Write-Host '  重新索引：以后若离线期间改过文章，可运行 start-rag.bat 时加 -RebuildIndex 参数全量刷新。'
Write-Host '========================================' -ForegroundColor Green
