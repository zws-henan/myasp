<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="AiAssistant.ascx.cs" Inherits="myasp.Controls.AiAssistant" %>

<link rel="stylesheet" href="<%= ResolveUrl("~/css/ai-assistant.css") %>?v=2" />

<div class="ai-assist-root" id="aiAssistantRoot">
    <button type="button" class="ai-assist-rail" id="aiAssistExpandRail" title="展开 AI 智能助手" aria-label="展开 AI 智能助手">
        <span class="ai-assist-rail-icon" aria-hidden="true">
            <svg viewBox="0 0 24 24"><path d="M12 2a2 2 0 0 1 2 2c0 .74-.4 1.38-1 1.72V7h4a3 3 0 0 1 3 3v7a3 3 0 0 1-3 3H7a3 3 0 0 1-3-3v-7a3 3 0 0 1 3-3h4V5.72A2 2 0 0 1 10 4a2 2 0 0 1 2-2zm-3.5 9.5A1.5 1.5 0 0 0 7 13v.5a1.5 1.5 0 0 0 3 0V13a1.5 1.5 0 0 0-1.5-1.5zm7 0A1.5 1.5 0 0 0 14 13v.5a1.5 1.5 0 0 0 3 0V13a1.5 1.5 0 0 0-1.5-1.5zM9 18h6v-1H9v1z"/></svg>
        </span>
        <span class="ai-assist-rail-text">AI 智能助手</span>
    </button>

    <aside class="ai-assist-panel" id="aiAssistPanel" aria-label="AI 智能助手对话框">
        <div class="ai-assist-resizer" id="aiAssistResizer" title="左右拖动调整宽度，拖窄自动折叠"></div>
        <header class="ai-assist-head">
            <div class="ai-assist-brand">
                <div class="ai-assist-avatar-icon" aria-hidden="true">
                    <svg viewBox="0 0 24 24"><path d="M12 2a2 2 0 0 1 2 2c0 .74-.4 1.38-1 1.72V7h4a3 3 0 0 1 3 3v7a3 3 0 0 1-3 3H7a3 3 0 0 1-3-3v-7a3 3 0 0 1 3-3h4V5.72A2 2 0 0 1 10 4a2 2 0 0 1 2-2zm-3.5 9.5A1.5 1.5 0 0 0 7 13v.5a1.5 1.5 0 0 0 3 0V13a1.5 1.5 0 0 0-1.5-1.5zm7 0A1.5 1.5 0 0 0 14 13v.5a1.5 1.5 0 0 0 3 0V13a1.5 1.5 0 0 0-1.5-1.5zM9 18h6v-1H9v1z"/></svg>
                </div>
                <div class="ai-assist-title-box">
                    <div class="ai-assist-title">AI 智能助手</div>
                    <div class="ai-assist-mode-line">
                        <span class="ai-assist-status-dot"></span>
                        <span id="aiAssistModeBadge">静态演示 · 未接入 RAG</span>
                    </div>
                </div>
            </div>
            <div class="ai-assist-head-actions">
                <button type="button" id="aiAssistClearBtn" class="ai-assist-icon-btn" title="清空对话" aria-label="清空对话">
                    <svg viewBox="0 0 24 24"><path d="M6 7h12v13a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2V7zm3 2v10h2V9H9zm4 0v10h2V9h-2zM4 5h4l1-2h6l1 2h4v2H4V5z"/></svg>
                </button>
                <button type="button" id="aiAssistCollapseBtn" class="ai-assist-icon-btn" title="收起侧边栏" aria-label="收起侧边栏">
                    <svg viewBox="0 0 24 24"><path d="M8.6 5.6L15 12l-6.4 6.4 1.4 1.4L17.8 12 10 4.2zM4.6 5.6L11 12l-6.4 6.4L6 19.8 13.8 12 6 4.2z"/></svg>
                </button>
            </div>
        </header>

        <div class="ai-assist-messages" id="aiAssistMessages" aria-live="polite"></div>

        <div class="ai-assist-quick" id="aiAssistQuick">
            <div class="ai-assist-quick-label">试试快捷问题</div>
            <div class="ai-assist-chips">
                <button type="button" class="ai-assist-chip">怎么发布或修改日志？</button>
                <button type="button" class="ai-assist-chip">为什么提示账号未审核？</button>
                <button type="button" class="ai-assist-chip">删除日志会删掉评论吗？</button>
                <button type="button" class="ai-assist-chip">推荐几篇日志看看</button>
            </div>
        </div>

        <div class="ai-assist-composer">
            <textarea id="aiAssistInput" class="ai-assist-textarea" rows="1" maxlength="500" placeholder="输入你的问题，Enter 发送…" aria-label="输入问题"></textarea>
            <button type="button" id="aiAssistSendBtn" class="ai-assist-send-btn" aria-label="发送">
                <svg viewBox="0 0 24 24"><path d="M3 20v-6l10-2-10-2V4l19 8-19 8z"/></svg>
            </button>
        </div>
        <div class="ai-assist-foot-hint">Enter 发送 · Shift+Enter 换行 · 为 RAG 检索预留接口</div>
    </aside>

    <script type="application/json" id="aiAssistSeedData"><%= DemoSeedJson %></script>
</div>

<script src="<%= ResolveUrl("~/js/ai-assistant.js") %>?v=3"></script>
