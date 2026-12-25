/*
 * AI 智能助手对话框（当前默认静态演示，预留 RAG 向量检索接入）
 *
 * 后续 RAG 对接约定（Web.config 将 AiAssistantMode 改为 http 即可切换）：
 * - 默认请求地址：POST /Handlers/AiChat.ashx（同源 ASP.NET 代理，带 Cookie 登录态）
 * - 前端发送 JSON：
 *   { query: "用户问题", k: 5, conversationId: "...", history: [{ role: "user"|"assistant", content: "..." }] }
 * - 接口返回兼容以下两种形式：
 *   1) 标准代理结构：{ success: true, answer: "文字回答", results: [{ id, title, score, snippet }] }
 *   2) 直接透传 FastAPI /search 数组：[{ id, score, snippet }, ...]（或 { results: [...] }）
 * - results 中的 id 用于点击推荐卡跳转 Comment.aspx?id={id}
 */
(function (global) {
    'use strict';

    var STORAGE_KEY = 'myasp.aiAssistant.collapsed';
    var root = document.getElementById('aiAssistantRoot');
    if (!root || global.AiAssistant) {
        return;
    }

    var seed = { mode: 'static', endpoint: '/Handlers/AiChat.ashx', topK: 5, articles: [] };
    var seedEl = document.getElementById('aiAssistSeedData');
    if (seedEl) {
        try {
            seed = JSON.parse(seedEl.textContent || '{}');
        } catch (e) {
            seed = { mode: 'static', endpoint: '/Handlers/AiChat.ashx', topK: 5, articles: [] };
        }
    }

    var config = {
        mode: seed.mode === 'http' ? 'http' : 'static',
        endpoint: seed.endpoint || '/Handlers/AiChat.ashx',
        topK: seed.topK || 5,
        timeoutMs: 30000
    };

    var seedArticles = Array.isArray(seed.articles) ? seed.articles : [];
    var state = {
        collapsed: false,
        busy: false,
        conversationId: createId(),
        history: [],
        initialized: false
    };

    var panel = document.getElementById('aiAssistPanel');
    var rail = document.getElementById('aiAssistExpandRail');
    var collapseBtn = document.getElementById('aiAssistCollapseBtn');
    var clearBtn = document.getElementById('aiAssistClearBtn');
    var messagesEl = document.getElementById('aiAssistMessages');
    var quickEl = document.getElementById('aiAssistQuick');
    var inputEl = document.getElementById('aiAssistInput');
    var sendBtn = document.getElementById('aiAssistSendBtn');
    var modeBadge = document.getElementById('aiAssistModeBadge');
    var modeLine = root.querySelector('.ai-assist-mode-line');

    var robotSvg = '<svg viewBox="0 0 24 24"><path d="M12 2a2 2 0 0 1 2 2c0 .74-.4 1.38-1 1.72V7h4a3 3 0 0 1 3 3v7a3 3 0 0 1-3 3H7a3 3 0 0 1-3-3v-7a3 3 0 0 1 3-3h4V5.72A2 2 0 0 1 10 4a2 2 0 0 1 2-2zm-3.5 9.5A1.5 1.5 0 0 0 7 13v.5a1.5 1.5 0 0 0 3 0V13a1.5 1.5 0 0 0-1.5-1.5zm7 0A1.5 1.5 0 0 0 14 13v.5a1.5 1.5 0 0 0 3 0V13a1.5 1.5 0 0 0-1.5-1.5zM9 18h6v-1H9v1z"/></svg>';

    // ==================== 静态内容提供器（RAG 接入前使用） ====================
    var STATIC_RULES = [
        {
            keywords: ['发布', '写文章', '修改日志', '富文本', 'kindeditor', '上传图片', '配图'],
            reply: '发布或修改日志的方法：\n1. 点击顶部“发布日志”进入发布页，输入标题（1–100 字）和正文。\n2. 正文使用 KindEditor 富文本编辑器，支持排版、颜色、列表和本地配图。\n3. 点击“确定并保存”后会跳转到该日志详情页。\n4. 修改日志需点击对应文章的“修改”按钮，只有日志作者或管理员可以修改，且会保留原发布时间和阅读量。'
        },
        {
            keywords: ['审核', '未审核', '注册', '登录', '密码', '验证码', '忘记密码'],
            reply: '登录与审核相关说明：\n1. 新注册账号默认是“待审核”状态，需管理员在用户管理页点击“通过审核”后才能登录。\n2. 登录时需要勾选服务条款并填写图形验证码，密码按 MD5 校验。\n3. 如果管理员在后台“取消审核”，该账号即使已登录也会被重新校验并退回登录页。\n4. 勾选“记住我”后可在 7 天内免登录。'
        },
        {
            keywords: ['删除日志', '批量删除', '删掉评论', '评论', '回复'],
            reply: '日志与评论删除规则：\n1. 日志：只有日志发布人或管理员可删除，首页支持单条删除和勾选批量删除。\n2. 删除日志时会在事务中一并清理该日志下的评论与回复。\n3. 日志下的评论和回复：日志发布人可删楼内评论/回复；评论人可删自己的整条评论及其楼层回复；回复人可删自己的单条回复。'
        },
        {
            keywords: ['头像', '水印', '个人资料', '修改资料', '省', '市区', '电话', '邮箱'],
            reply: '头像与个人资料说明：\n1. 进入顶部“修改资料”可修改性别、生日、省市区、电话、QQ、邮箱和头像（登录账号只读）。\n2. 头像支持 JPG/PNG/GIF 且不超过 2MB，保存时会自动在右下角加上“河南科技大学”水印。\n3. 省市区三联动兼容“河南郑州”这类旧简称地址，缺少区县时需手动补选。'
        },
        {
            keywords: ['个人中心', '我发布', '我点赞', '我评论', '收藏', '点赞'],
            reply: '普通用户登录后可在顶部“个人中心”查看三类记录：我发布的、我点赞的、我评论过的。取消“我点赞的”中的已点赞按钮会直接移除该条记录并同步更新点赞数；点击“我评论过的”条目可跳转到详情页对应评论位置。'
        },
        {
            keywords: ['用户管理', '管理员', '禁删', '注销'],
            reply: '用户管理仅管理员可访问：管理员账号不可删除，只有普通用户支持单条或全选批量删除。删除普通用户后其文章与评论会保留，作者统一显示为“用户已注销”。普通用户使用系统时看到的是“个人中心”。'
        },
        {
            keywords: ['推荐', '文章', '看看', '检索', '向量', 'rag', '语义'],
            isRecommendDemo: true
        }
    ];

    function staticReply(question) {
        var lower = question.toLowerCase();
        for (var i = 0; i < STATIC_RULES.length; i++) {
            var rule = STATIC_RULES[i];
            for (var j = 0; j < rule.keywords.length; j++) {
                if (lower.indexOf(rule.keywords[j]) >= 0) {
                    if (rule.isRecommendDemo) {
                        var picks = seedArticles.slice(0, config.topK).map(function (a) {
                            return { id: a.id, title: a.title, snippet: a.snippet, score: null };
                        });
                        return {
                            answer: picks.length
                                ? '当前是静态演示回复（尚未调用向量数据库）。我从当前最新发布的日志中挑选了以下真实文章作为候选卡片示例，点击卡片可以打开对应详情：'
                                : '当前是静态演示回复。推荐卡片的数据结构已准备好，但暂时没有候选文章数据。',
                            results: picks,
                            resultsLabel: '相关文章推荐 · 静态演示候选'
                        };
                    }
                    return { answer: rule.reply, results: [], resultsLabel: '' };
                }
            }
        }

        return {
            answer: '收到你的问题：「' + question + '」。\n当前侧边栏处于静态演示模式，暂未连接后端大模型和 Chroma 向量库，因此只返回预设说明。\n后续接入 RAG 后，这里会调用预留的 ' + config.endpoint + '，并把检索到的相关文章以卡片形式展示在回答下方。',
            results: [],
            resultsLabel: ''
        };
    }

    // ==================== 预留 HTTP 提供器（对接 ASP.NET 代理 / FastAPI） ====================
    function httpReply(question) {
        var historySnapshot = state.history.slice(-6).map(function (m) {
            return { role: m.role, content: m.content };
        });
        var body = JSON.stringify({
            query: question,
            k: config.topK,
            conversationId: state.conversationId,
            history: historySnapshot
        });

        var controller = typeof AbortController !== 'undefined' ? new AbortController() : null;
        var timer = controller ? setTimeout(function () { controller.abort(); }, config.timeoutMs) : null;
        var options = {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            credentials: 'same-origin',
            body: body
        };
        if (controller) {
            options.signal = controller.signal;
        }

        return fetch(config.endpoint, options)
            .then(function (resp) {
                if (!resp.ok) {
                    throw new Error('RAG 服务返回 HTTP ' + resp.status);
                }
                return resp.json();
            })
            .catch(function (err) {
                if (err && err.name === 'AbortError') {
                    throw new Error('RAG 检索请求超时，请稍后重试。');
                }
                if (err instanceof TypeError) {
                    throw new Error('暂时无法连接 RAG 服务（' + config.endpoint + '），请确认 ASP.NET 代理或 FastAPI 服务是否已启动。');
                }
                throw err;
            })
            .then(function (raw) {
                if (timer) clearTimeout(timer);
                return normalizeResponse(raw);
            }, function (err) {
                if (timer) clearTimeout(timer);
                throw err;
            });
    }

    function normalizeResponse(raw) {
        if (Array.isArray(raw)) {
            return {
                answer: raw.length ? '为你检索到 ' + raw.length + ' 篇相关文章：' : '没有找到语义相近的文章，可以换个描述再试试。',
                results: normalizeResults(raw),
                resultsLabel: '语义检索相关文章'
            };
        }

        raw = raw || {};
        if (raw.success === false) {
            throw new Error(raw.message || raw.error || 'RAG 服务处理失败');
        }

        var list = raw.results || raw.articles || raw.sources || [];
        var answer = raw.answer || raw.reply || raw.content || '';
        if (!answer) {
            answer = list.length ? '为你检索到 ' + list.length + ' 篇相关文章：' : '已收到回复。';
        }
        return {
            answer: answer,
            results: normalizeResults(list),
            resultsLabel: raw.resultsLabel || '相关文章推荐'
        };
    }

    function normalizeResults(list) {
        if (!Array.isArray(list)) return [];
        var normalized = [];
        for (var i = 0; i < list.length; i++) {
            var item = list[i] || {};
            var id = parseInt(item.id || item.articleId, 10);
            if (!id || id <= 0) continue;
            var score = (typeof item.score === 'number' && !isNaN(item.score)) ? item.score : null;
            var rawSnippet = item.snippet || item.summary || '';
            var title = item.title || '';
            var displaySnippet = rawSnippet;
            if (!title && rawSnippet) {
                var firstLine = rawSnippet.split(/\r?\n/)[0].replace(/\s+/g, ' ').trim();
                if (firstLine) {
                    title = firstLine.length > 32 ? firstLine.substring(0, 32) + '…' : firstLine;
                    if (/\r?\n/.test(rawSnippet)) {
                        displaySnippet = rawSnippet.replace(/^[^\r\n]*\r?\n/, '');
                    }
                }
            }
            normalized.push({
                id: id,
                title: title || ('日志 #' + id),
                score: score,
                snippet: displaySnippet
            });
        }
        return normalized;
    }

    function requestReply(question) {
        return config.mode === 'http' ? httpReply(question) : Promise.resolve(staticReply(question));
    }

    // ==================== 渲染与交互 ====================
    function createId() {
        return 'conv-' + Date.now().toString(36) + '-' + Math.random().toString(36).slice(2, 8);
    }

    function formatTime(date) {
        var h = date.getHours();
        var m = date.getMinutes();
        return (h < 10 ? '0' + h : h) + ':' + (m < 10 ? '0' + m : m);
    }

    function formatScore(score) {
        if (score === null || typeof score === 'undefined') return '';
        if (score >= 0 && score <= 1) {
            return '相关度 ' + (score * 100).toFixed(1) + '%';
        }
        return 'Score ' + score.toFixed(3);
    }

    function scrollToBottom() {
        messagesEl.scrollTop = messagesEl.scrollHeight;
    }

    function appendMessage(role, content, results, resultsLabel, isError) {
        var row = document.createElement('div');
        row.className = 'ai-assist-msg-row ' + (role === 'user' ? 'user' : 'assistant');

        if (role !== 'user') {
            var avatar = document.createElement('div');
            avatar.className = 'ai-assist-mini-avatar';
            avatar.innerHTML = robotSvg;
            row.appendChild(avatar);
        }

        var wrap = document.createElement('div');
        wrap.className = 'ai-assist-bubble-wrap';

        var bubble = document.createElement('div');
        bubble.className = 'ai-assist-bubble' + (isError ? ' error' : '');
        bubble.textContent = content;
        wrap.appendChild(bubble);

        if (Array.isArray(results) && results.length > 0) {
            var box = document.createElement('div');
            box.className = 'ai-assist-results';
            var label = document.createElement('div');
            label.className = 'ai-assist-results-label';
            label.textContent = resultsLabel || '相关文章推荐';
            box.appendChild(label);

            results.forEach(function (item) {
                var card = document.createElement('a');
                card.className = 'ai-assist-result-card';
                card.href = 'Comment.aspx?id=' + encodeURIComponent(item.id);

                var titleLine = document.createElement('div');
                titleLine.className = 'ai-assist-result-title';
                var titleSpan = document.createElement('span');
                titleSpan.className = 'ai-assist-result-title-text';
                titleSpan.textContent = item.title;
                titleLine.appendChild(titleSpan);

                var scoreText = formatScore(item.score);
                if (scoreText) {
                    var scoreSpan = document.createElement('span');
                    scoreSpan.className = 'ai-assist-result-score';
                    scoreSpan.textContent = scoreText;
                    titleLine.appendChild(scoreSpan);
                }
                card.appendChild(titleLine);

                if (item.snippet) {
                    var snip = document.createElement('div');
                    snip.className = 'ai-assist-result-snippet';
                    snip.textContent = item.snippet;
                    card.appendChild(snip);
                }
                box.appendChild(card);
            });
            wrap.appendChild(box);
        }

        var time = document.createElement('div');
        time.className = 'ai-assist-bubble-time';
        time.textContent = formatTime(new Date());
        wrap.appendChild(time);

        row.appendChild(wrap);
        messagesEl.appendChild(row);
        scrollToBottom();
        return row;
    }

    function addTypingRow() {
        var row = document.createElement('div');
        row.className = 'ai-assist-msg-row assistant ai-assist-typing-row';
        var avatar = document.createElement('div');
        avatar.className = 'ai-assist-mini-avatar';
        avatar.innerHTML = robotSvg;
        var wrap = document.createElement('div');
        wrap.className = 'ai-assist-bubble-wrap';
        var bubble = document.createElement('div');
        bubble.className = 'ai-assist-bubble';
        bubble.innerHTML = '<span class="ai-assist-typing"><i></i><i></i><i></i></span>';
        wrap.appendChild(bubble);
        row.appendChild(avatar);
        row.appendChild(wrap);
        messagesEl.appendChild(row);
        scrollToBottom();
        return row;
    }

    function setBusy(busy) {
        state.busy = busy;
        sendBtn.disabled = busy;
        inputEl.disabled = busy;
        var chips = root.querySelectorAll('.ai-assist-chip');
        for (var i = 0; i < chips.length; i++) chips[i].disabled = busy;
    }

    function ask(question) {
        question = (question || '').trim();
        if (!question || state.busy) {
            return Promise.resolve(false);
        }

        appendMessage('user', question, null, '', false);
        state.history.push({ role: 'user', content: question });
        inputEl.value = '';
        autoResizeInput();
        setBusy(true);
        var typing = addTypingRow();
        var delay = config.mode === 'static' ? 420 : 0;

        return new Promise(function (resolve) {
            setTimeout(resolve, delay);
        }).then(function () {
            return requestReply(question);
        }).then(function (data) {
            if (typing.parentNode) typing.parentNode.removeChild(typing);
            appendMessage('assistant', data.answer, data.results, data.resultsLabel, false);
            state.history.push({ role: 'assistant', content: data.answer });
            setBusy(false);
            inputEl.focus();
            return true;
        }, function (err) {
            if (typing.parentNode) typing.parentNode.removeChild(typing);
            var message = (err && err.message) ? err.message : '请求失败，请稍后重试。';
            appendMessage('assistant', message, null, '', true);
            setBusy(false);
            return false;
        });
    }

    function resetConversation() {
        state.history = [];
        state.conversationId = createId();
        messagesEl.innerHTML = '';
        var greeting = config.mode === 'http'
            ? '你好！我是 AI 智能助手，已接入语义检索（RAG）。\n告诉我你想了解的技术问题或感兴趣的主题，我会从日志知识库中检索相关内容，并推荐可点击的文章卡片。'
            : '你好！我是 AI 智能助手。\n当前为静态演示版本，可以点击下方快捷问题或输入“发布、审核、删除、头像、个人中心”等关键词体验对话。';
        appendMessage('assistant', greeting, null, '', false);
    }

    function updateModeBadge() {
        var footHint = root.querySelector('.ai-assist-foot-hint');
        if (config.mode === 'http') {
            modeBadge.textContent = 'RAG 检索模式';
            modeLine.classList.add('http-mode');
            if (footHint) footHint.textContent = 'Enter 发送 · Shift+Enter 换行 · 已连接语义检索';
        } else {
            modeBadge.textContent = '静态演示 · 未接入 RAG';
            modeLine.classList.remove('http-mode');
            if (footHint) footHint.textContent = 'Enter 发送 · Shift+Enter 换行 · 静态演示模式';
        }
    }

    var WIDTH_STORAGE_KEY = 'myasp.aiAssistant.width';
    var DEFAULT_WIDTH = 320;
    var MIN_WIDTH = 280;
    var MAX_WIDTH_LIMIT = 680;
    var COLLAPSE_THRESHOLD = 240;

    function getMaxWidth() {
        var vw = global.innerWidth || document.documentElement.clientWidth || 1024;
        return Math.max(MIN_WIDTH, Math.min(MAX_WIDTH_LIMIT, vw - 48));
    }

    function clampWidth(width) {
        var w = parseFloat(width);
        if (isNaN(w)) w = DEFAULT_WIDTH;
        return Math.min(getMaxWidth(), Math.max(MIN_WIDTH, Math.round(w)));
    }

    function applyWidth(width, persist) {
        var w = clampWidth(width);
        panel.style.width = w + 'px';
        state.lastWidth = w;
        if (persist !== false) {
            try { global.localStorage.setItem(WIDTH_STORAGE_KEY, String(w)); } catch (e) { }
        }
        return w;
    }

    function readSavedWidth() {
        try {
            var raw = global.localStorage.getItem(WIDTH_STORAGE_KEY);
            if (raw) {
                var v = parseFloat(raw);
                if (!isNaN(v) && v >= MIN_WIDTH) return clampWidth(v);
            }
        } catch (e) { }
        return DEFAULT_WIDTH;
    }

    function applyCollapsed(collapsed, persist) {
        state.collapsed = !!collapsed;
        if (!state.collapsed) {
            applyWidth(state.lastWidth || DEFAULT_WIDTH, false);
        }
        document.body.classList.remove('ai-assist-expanded', 'ai-assist-collapsed');
        document.body.classList.add(state.collapsed ? 'ai-assist-collapsed' : 'ai-assist-expanded');
        if (persist !== false) {
            try {
                global.localStorage.setItem(STORAGE_KEY, state.collapsed ? '1' : '0');
            } catch (e) { /* 隐私模式下忽略本地存储异常 */ }
        }
    }

    function initResizeHandle() {
        var resizer = document.getElementById('aiAssistResizer');
        if (!resizer) return;

        var dragging = false;
        var startX = 0;
        var startW = 0;

        function cleanupDrag(e) {
            if (!dragging) return;
            dragging = false;
            document.body.classList.remove('ai-assist-resizing');
            global.removeEventListener('pointermove', onMove);
            global.removeEventListener('pointerup', onUp);
            global.removeEventListener('pointercancel', onUp);
            if (e && typeof e.pointerId === 'number' && resizer.releasePointerCapture) {
                try { resizer.releasePointerCapture(e.pointerId); } catch (err) { }
            }
            applyWidth(state.lastWidth, true);
        }

        function onMove(e) {
            if (!dragging || state.collapsed) return;
            var nextW = startW + (startX - e.clientX);
            if (nextW < COLLAPSE_THRESHOLD) {
                // 拖窄到阈值以下：自动折叠到右侧窄条，保留折叠前宽度供恢复
                cleanupDrag(null);
                applyCollapsed(true, true);
                return;
            }
            applyWidth(Math.min(getMaxWidth(), nextW), false);
        }

        function onUp(e) {
            cleanupDrag(e);
        }

        resizer.addEventListener('pointerdown', function (e) {
            if (state.collapsed || (typeof e.button === 'number' && e.button !== 0)) return;
            e.preventDefault();
            e.stopPropagation();
            dragging = true;
            startX = e.clientX;
            startW = panel.getBoundingClientRect().width || DEFAULT_WIDTH;
            state.lastWidth = clampWidth(startW);
            document.body.classList.add('ai-assist-resizing');
            if (resizer.setPointerCapture) {
                try { resizer.setPointerCapture(e.pointerId); } catch (err) { }
            }
            global.addEventListener('pointermove', onMove);
            global.addEventListener('pointerup', onUp);
            global.addEventListener('pointercancel', onUp);
        });

        // 双击手柄恢复默认 320px 宽度
        resizer.addEventListener('dblclick', function () {
            if (!state.collapsed) applyWidth(DEFAULT_WIDTH, true);
        });
    }

    function autoResizeInput() {
        inputEl.style.height = 'auto';
        inputEl.style.height = Math.min(96, Math.max(40, inputEl.scrollHeight)) + 'px';
    }

    function init() {
        if (state.initialized) return;
        state.initialized = true;
        var initialCollapsed = false;
        try {
            initialCollapsed = global.localStorage.getItem(STORAGE_KEY) === '1';
        } catch (e) { initialCollapsed = false; }
        state.lastWidth = readSavedWidth();

        updateModeBadge();
        applyWidth(state.lastWidth, false);
        applyCollapsed(initialCollapsed, false);
        initResizeHandle();
        if (global.requestAnimationFrame) {
            global.requestAnimationFrame(function () {
                document.body.classList.add('ai-assist-body-ready');
            });
        } else {
            document.body.classList.add('ai-assist-body-ready');
        }
        resetConversation();

        rail.addEventListener('click', function () { applyCollapsed(false, true); });
        collapseBtn.addEventListener('click', function () { applyCollapsed(true, true); });
        clearBtn.addEventListener('click', function () {
            if (!state.busy) {
                resetConversation();
                inputEl.focus();
            }
        });
        sendBtn.addEventListener('click', function () { ask(inputEl.value); });

        inputEl.addEventListener('keydown', function (e) {
            if (e.key === 'Enter' && !e.shiftKey) {
                e.preventDefault();
                ask(inputEl.value);
            }
        });
        inputEl.addEventListener('input', autoResizeInput);

        quickEl.addEventListener('click', function (e) {
            var chip = e.target;
            while (chip && chip !== quickEl && chip.tagName !== 'BUTTON') {
                chip = chip.parentNode;
            }
            if (chip && chip.tagName === 'BUTTON') {
                ask(chip.textContent);
            }
        });
    }

    global.AiAssistant = {
        open: function () { applyCollapsed(false, true); },
        close: function () { applyCollapsed(true, true); },
        ask: ask,
        getMode: function () { return config.mode; },
        getConfig: function () {
            return { mode: config.mode, endpoint: config.endpoint, topK: config.topK, timeoutMs: config.timeoutMs };
        },
        setMode: function (mode, options) {
            options = options || {};
            config.mode = mode === 'http' ? 'http' : 'static';
            if (options.endpoint) config.endpoint = options.endpoint;
            if (options.topK) config.topK = options.topK;
            if (options.timeoutMs) config.timeoutMs = options.timeoutMs;
            updateModeBadge();
        },
        normalizeResponse: normalizeResponse
    };

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
}(window));
