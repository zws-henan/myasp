import html
import os
import re
import threading

import pymysql
from fastapi import FastAPI, HTTPException
from pydantic import BaseModel, Field
from langchain_core.documents import Document
from langchain_huggingface import HuggingFaceEmbeddings
from langchain_chroma import Chroma

# 路径配置：都用绝对路径，避免受启动目录影响
_BASE = os.path.dirname(os.path.abspath(__file__))
_MODEL_DIR = os.path.join(_BASE, "models", "bge-small-zh-v1.5")
_PERSIST_DIR = os.path.join(_BASE, "chroma_article_db")
_COLLECTION = "articles"

# MySQL 连接配置（与 ingest.py 保持一致）
_MYSQL = dict(host="localhost", user="root", password="123456", database="articlesystem")

# 写向量库串行锁，避免并发发布/删除时 SQLite 写冲突
_write_lock = threading.Lock()

_TAG_RE = re.compile(r"<[^>]+>")
_BR_RE = re.compile(r"(?i)<br\s*/?>")
_BLOCK_END_RE = re.compile(r"(?i)</(p|div|li|h[1-6]|tr)>")
_WS_RE = re.compile(r"[ \t\f\v]+")

# 启动时加载一次嵌入模型与向量库
embeddings = HuggingFaceEmbeddings(
    model_name=_MODEL_DIR,
    model_kwargs={"device": "cpu"},
    encode_kwargs={"normalize_embeddings": True}
)

vectorstore = Chroma(
    persist_directory=_PERSIST_DIR,
    embedding_function=embeddings,
    collection_name=_COLLECTION
)

app = FastAPI(title="RAG 文章检索 API")


class SearchRequest(BaseModel):
    query: str
    k: int = Field(5, ge=1, le=50)


class ArticleResult(BaseModel):
    id: int
    score: float
    snippet: str


class UpsertArticleRequest(BaseModel):
    id: int = Field(gt=0)
    title: str
    content: str = ""


class DeleteArticlesRequest(BaseModel):
    ids: list[int] = Field(min_length=1, max_length=500)


def _clean_html(text: str) -> str:
    """把富文本 HTML 转成干净纯文本（保留段落换行，去掉标签与 HTML 实体）。"""
    if not text:
        return ""
    text = _BR_RE.sub("\n", text)
    text = _BLOCK_END_RE.sub("\n", text)
    text = _TAG_RE.sub(" ", text)
    text = html.unescape(text)
    lines = [_WS_RE.sub(" ", line).strip() for line in text.splitlines()]
    return "\n".join(line for line in lines if line).strip()


def _build_article_doc(aid: int, title: str, content: str) -> Document:
    """标题压成单行放第一行（供 snippet 拆标题用），正文清成纯文本。"""
    clean_title = " ".join(_clean_html(title).split()) or f"日志 #{aid}"
    clean_body = _clean_html(content)
    return Document(
        page_content=f"{clean_title}\n{clean_body}",
        metadata={"id": int(aid)}
    )


def _doc_id(aid: int) -> str:
    return f"article-{aid}"


def _load_articles_from_mysql() -> list[Document]:
    """从 MySQL 读取文章表，转成 LangChain Document 列表。"""
    conn = pymysql.connect(**_MYSQL)
    try:
        cursor = conn.cursor()
        cursor.execute("SELECT id, title, content FROM article")
        rows = cursor.fetchall()
    finally:
        conn.close()
    return [
        _build_article_doc(aid, title or "", content or "")
        for aid, title, content in rows
    ]


@app.post("/ingest")
def ingest():
    """从 MySQL 读取文章并全量重建向量索引。"""
    global vectorstore

    try:
        docs = _load_articles_from_mysql()
    except Exception as e:
        raise HTTPException(status_code=500, detail=f"读取 MySQL 失败: {e}")

    try:
        with _write_lock:
            try:
                # 删除旧 collection，重建，保证每次 ingest 都是全量刷新、不产生重复
                vectorstore.delete_collection()
            except Exception:
                pass

            vectorstore = Chroma.from_documents(
                documents=docs,
                embedding=embeddings,
                persist_directory=_PERSIST_DIR,
                collection_name=_COLLECTION,
                collection_metadata={"hnsw:space": "cosine"},
                ids=[_doc_id(d.metadata["id"]) for d in docs]
            )
    except Exception as e:
        raise HTTPException(status_code=500, detail=f"写入向量库失败: {e}")

    return {"status": "ok", "indexed": len(docs)}


@app.post("/article/upsert")
def upsert_article(request: UpsertArticleRequest):
    """增量同步单篇文章：按 metadata id 删除旧向量后再写入，保证不重复。"""
    try:
        doc = _build_article_doc(request.id, request.title, request.content)
        with _write_lock:
            vectorstore.delete(where={"id": request.id})
            vectorstore.add_documents(documents=[doc], ids=[_doc_id(request.id)])
    except Exception as e:
        raise HTTPException(status_code=500, detail=f"同步单篇文章向量失败: {e}")

    return {"status": "ok", "action": "upsert", "id": request.id}


@app.post("/article/delete")
def delete_articles(request: DeleteArticlesRequest):
    """增量删除指定文章 ID 的向量（支持批量）。"""
    ids = sorted({int(i) for i in request.ids if i > 0})
    if not ids:
        return {"status": "ok", "action": "delete", "count": 0}

    try:
        with _write_lock:
            vectorstore.delete(where={"id": {"$in": ids}})
    except Exception as e:
        raise HTTPException(status_code=500, detail=f"删除文章向量失败: {e}")

    return {"status": "ok", "action": "delete", "count": len(ids)}


@app.post("/search", response_model=list[ArticleResult])
def search(request: SearchRequest):
    """语义检索，返回相似度从高到低的文章列表。"""
    try:
        results = vectorstore.similarity_search_with_relevance_scores(
            request.query, k=request.k
        )
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

    return [
        ArticleResult(
            id=doc.metadata["id"],
            score=score,
            snippet=doc.page_content[:200],
        )
        for doc, score in results
    ]


if __name__ == "__main__":
    import uvicorn

    uvicorn.run(app, host="127.0.0.1", port=8000)
