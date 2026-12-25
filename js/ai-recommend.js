/* AI 文章推荐泡泡 —— 静态演示版
   原理：本地文章数据 + 关键词匹配打分，取 Top3 作为推荐
   接入后端时：把 recommend() 换成 ajax 请求即可 */
(function () {

    // ============ 文章数据（演示数据，title 与 show.html 展示的文章保持同风格） ============
    var ARTICLES = [
        { id: 1, title: "怎么做好网站的百度优化工作？", tags: ["SEO", "网站运营"], keywords: ["seo", "优化", "百度", "推广", "网站", "搜索", "营销", "运营", "流量"] },
        { id: 2, title: "关于学校的一些报道", tags: ["校园", "教育"], keywords: ["学校", "校园", "教育", "大学", "学生", "活动", "素质", "报道"] },
        { id: 3, title: "传感器如何改变物联网世界", tags: ["科技", "智能硬件"], keywords: ["传感器", "物联网", "硬件", "科技", "智能", "设备", "iot", "互联网"] },
        { id: 4, title: "前端开发入门：从 HTML 到 Bootstrap", tags: ["编程", "前端"], keywords: ["前端", "html", "css", "bootstrap", "编程", "开发", "网页", "代码", "javascript"] },
        { id: 5, title: "摄影入门：用光是有技巧的", tags: ["摄影", "生活"], keywords: ["摄影", "拍照", "相机", "光影", "照片", "构图"] },
        { id: 6, title: "程序员的自我修养与成长", tags: ["编程", "职场"], keywords: ["程序员", "编程", "代码", "成长", "职场", "工作", "修养", "学习"] },
        { id: 7, title: "周末去哪玩？洛阳周边小众景点推荐", tags: ["旅游", "周末"], keywords: ["旅游", "旅行", "洛阳", "景点", "周末", "出游", "玩", "风景"] },
        { id: 8, title: "健身入门：一个月找回好状态", tags: ["健身", "健康"], keywords: ["健身", "运动", "跑步", "锻炼", "减肥", "健康", "身体"] }
    ];

    // 快捷话题标签（点击即发送）
    var QUICK_TOPICS = ["编程开发", "校园生活", "科技数码", "旅游健身"];

    // ============ 样式（扁平简约，与全站 #4f6bed 主色一致） ============
    var css = [
        ".ai-bubble{position:fixed;right:24px;bottom:24px;z-index:9999;width:52px;height:52px;border-radius:50%;",
        "background:#4f6bed;color:#fff;font-size:22px;text-align:center;line-height:52px;cursor:pointer;",
        "box-shadow:0 6px 16px rgba(79,107,237,.35);transition:all .2s;user-select:none;}",
        ".ai-bubble:hover{background:#3f5ae0;transform:translateY(-2px);}",
        ".ai-panel{position:fixed;right:24px;bottom:88px;z-index:9999;width:340px;height:470px;background:#fff;",
        "border:1px solid #e9ecf1;border-radius:12px;box-shadow:0 12px 32px rgba(16,24,40,.12);",
        "display:flex;flex-direction:column;overflow:hidden;opacity:0;visibility:hidden;",
        "transform:translateY(12px) scale(.98);transition:all .2s;}",
        ".ai-panel.open{opacity:1;visibility:visible;transform:translateY(0) scale(1);}",
        ".ai-head{background:#4f6bed;color:#fff;padding:12px 16px;font-size:14px;font-weight:600;",
        "display:flex;align-items:center;justify-content:space-between;}",
        ".ai-close{cursor:pointer;opacity:.8;font-size:16px;}",
        ".ai-close:hover{opacity:1;}",
        ".ai-msgs{flex:1;overflow-y:auto;padding:14px;background:#f8fafc;}",
        ".ai-msg{max-width:88%;margin-bottom:10px;padding:8px 12px;font-size:13px;line-height:20px;",
        "border-radius:8px;background:#fff;border:1px solid #e9ecf1;color:#374151;word-break:break-all;clear:both;}",
        ".ai-msg.ai{float:left;border-bottom-left-radius:2px;}",
        ".ai-msg.user{float:right;background:#4f6bed;border:none;color:#fff;border-bottom-right-radius:2px;}",
        ".ai-typing{float:left;margin-bottom:10px;padding:10px 14px;background:#fff;border:1px solid #e9ecf1;",
        "border-radius:8px;border-bottom-left-radius:2px;clear:both;}",
        ".ai-typing i{display:inline-block;width:6px;height:6px;border-radius:50%;background:#b6c0f5;margin:0 2px;",
        "animation:aiBlink 1.2s infinite;}",
        ".ai-typing i:nth-child(2){animation-delay:.2s;}",
        ".ai-typing i:nth-child(3){animation-delay:.4s;}",
        "@keyframes aiBlink{0%,80%,100%{opacity:.3}40%{opacity:1}}",
        ".ai-list{list-style:none;margin:4px 0 0;padding:0;clear:both;}",
        ".ai-list li{padding:8px 10px;margin-bottom:6px;background:#fff;border:1px solid #e9ecf1;border-radius:8px;",
        "cursor:pointer;transition:all .15s;font-size:13px;}",
        ".ai-list li:hover{border-color:#4f6bed;background:#f6f8ff;}",
        ".ai-list .t{display:block;color:#1f2937;font-weight:600;line-height:18px;}",
        ".ai-list .t:before{content:'›';color:#4f6bed;font-weight:700;margin-right:6px;}",
        ".ai-list .tg{display:inline-block;margin:6px 6px 0 0;padding:1px 8px;font-size:11px;",
        "background:#eef2ff;color:#4f6bed;border-radius:4px;}",
        ".ai-chips{clear:both;padding:2px 0 6px;}",
        ".ai-chips span{display:inline-block;margin:0 6px 6px 0;padding:3px 10px;font-size:12px;",
        "border:1px solid #d9dfe7;border-radius:999px;color:#475467;cursor:pointer;background:#fff;transition:all .15s;}",
        ".ai-chips span:hover{border-color:#4f6bed;color:#4f6bed;background:#f6f8ff;}",
        ".ai-foot{display:flex;gap:8px;padding:10px;border-top:1px solid #e9ecf1;background:#fff;}",
        ".ai-foot input{flex:1;height:34px;padding:0 12px;font-size:13px;border:1px solid #d9dfe7;",
        "border-radius:6px;outline:none;font-family:微软雅黑;color:#1f2937;}",
        ".ai-foot input:focus{border-color:#4f6bed;box-shadow:0 0 0 3px rgba(79,107,237,.12);}",
        ".ai-foot button{height:34px;padding:0 16px;border:none;border-radius:6px;background:#4f6bed;",
        "color:#fff;font-size:13px;cursor:pointer;font-family:微软雅黑;transition:background .15s;}",
        ".ai-foot button:hover{background:#3f5ae0;}"
    ].join("");

    var style = document.createElement("style");
    style.textContent = css;
    document.head.appendChild(style);

    // ============ DOM 构建 ============
    var bubble = document.createElement("div");
    bubble.className = "ai-bubble";
    bubble.title = "文章推荐助手";
    bubble.innerHTML = '<span class="glyphicon glyphicon-comment"></span>';

    var panel = document.createElement("div");
    panel.className = "ai-panel";
    panel.innerHTML =
        '<div class="ai-head"><span><span class="glyphicon glyphicon-education"></span> 文章推荐助手</span><span class="ai-close">×</span></div>' +
        '<div class="ai-msgs"></div>' +
        '<div class="ai-foot"><input type="text" placeholder="说说你喜欢看什么…" maxlength="50"><button>发送</button></div>';

    document.body.appendChild(bubble);
    document.body.appendChild(panel);

    var msgs = panel.querySelector(".ai-msgs");
    var input = panel.querySelector("input");
    var sendBtn = panel.querySelector("button");

    // ============ 消息渲染 ============
    function addMsg(html, who) {
        var div = document.createElement("div");
        div.className = "ai-msg " + who;
        div.innerHTML = html;
        msgs.appendChild(div);
        msgs.scrollTop = msgs.scrollHeight;
        return div;
    }

    function addTyping() {
        var div = document.createElement("div");
        div.className = "ai-typing";
        div.innerHTML = "<i></i><i></i><i></i>";
        msgs.appendChild(div);
        msgs.scrollTop = msgs.scrollHeight;
        return div;
    }

    function renderList(list) {
        var lis = list.map(function (a) {
            return '<li data-id="' + a.id + '">' +
                '<span class="t">' + a.title + '</span>' +
                a.tags.map(function (t) { return '<span class="tg">' + t + '</span>'; }).join("") +
                '</li>';
        }).join("");
        return '<ul class="ai-list">' + lis + '</ul>';
    }

    // ============ 推荐逻辑：关键词命中打分，取 Top3 ============
    function recommend(text) {
        var lower = text.toLowerCase();
        var scored = ARTICLES.map(function (a) {
            var s = 0;
            a.keywords.forEach(function (k) { if (lower.indexOf(k) > -1) s++; });
            return { a: a, s: s };
        }).filter(function (x) { return x.s > 0; })
          .sort(function (x, y) { return y.s - x.s; })
          .slice(0, 3);

        if (scored.length > 0) {
            return "根据你的喜好，为你挑了 " + scored.length + " 篇文章：" + renderList(scored.map(function (x) { return x.a; })) +
                '<div style="color:#98a2b3;font-size:12px;margin-top:2px;">点击标题即可阅读全文～</div>';
        }
        // 没命中时推荐热门，并引导换话题
        var hot = [ARTICLES[3], ARTICLES[6], ARTICLES[0]];
        return "暂时没找到和你说的完全匹配的文章，先看看大家都在读的热门内容吧：" + renderList(hot) +
            '<div style="color:#98a2b3;font-size:12px;margin-top:2px;">也可以换个说法，比如「我喜欢看编程或旅游的内容」～</div>';
    }

    // ============ 发送流程 ============
    function send(text) {
        text = (text || "").trim();
        if (!text) return;
        addMsg(text, "user");
        input.value = "";
        var t = addTyping();
        setTimeout(function () {
            t.remove();
            addMsg(recommend(text), "ai");
        }, 600);
    }

    function greet() {
        if (msgs.children.length > 0) return; // 只问候一次
        addMsg('你好，我是你的专属推荐助手～告诉我你喜欢看什么，我来帮你挑文章：' +
            '<div class="ai-chips">' + QUICK_TOPICS.map(function (t) { return "<span>" + t + "</span>"; }).join("") + '</div>', "ai");
    }

    // ============ 事件 ============
    bubble.addEventListener("click", function () {
        panel.classList.toggle("open");
        if (panel.classList.contains("open")) {
            greet();
            input.focus();
        }
    });
    panel.querySelector(".ai-close").addEventListener("click", function () {
        panel.classList.remove("open");
    });
    sendBtn.addEventListener("click", function () { send(input.value); });
    input.addEventListener("keydown", function (e) {
        if (e.key === "Enter") send(input.value);
    });
    // 快捷话题标签：点击即发送
    msgs.addEventListener("click", function (e) {
        var chip = e.target.closest(".ai-chips span");
        if (chip) { send(chip.textContent); return; }
        // 推荐项点击 → 跳转 show 页面
        var li = e.target.closest(".ai-list li");
        if (li) { window.location.href = "show.html?id=" + li.getAttribute("data-id"); }
    });

})();
