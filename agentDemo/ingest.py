import os

import pymysql
from langchain_core.documents import Document
from langchain_huggingface import HuggingFaceEmbeddings
from langchain_chroma import Chroma

# 使用项目本地模型目录，完全离线，不依赖网络 / HuggingFace 缓存
_MODEL_DIR = os.path.join(os.path.dirname(os.path.abspath(__file__)), "models", "bge-small-zh-v1.5")

# 1. 读 MySQL 的 article 表
conn = pymysql.connect(host="localhost", user="root", password="123456", database="articlesystem")
cursor = conn.cursor()
cursor.execute("SELECT id, title, content FROM article")
rows = cursor.fetchall()
conn.close()

# 2. 转成 LangChain 的 Document
docs = [
    Document(page_content=f"{title}\n{content}", metadata={"id": aid})
    for aid, title, content in rows
]

# 3. 本地嵌入模型（中文模型，已放在项目 models/ 目录，完全离线加载）
embeddings = HuggingFaceEmbeddings(
    model_name=_MODEL_DIR,
    model_kwargs={"device": "cpu"},
    encode_kwargs={"normalize_embeddings": True}
)

# 4. 存入本地 Chroma，指定持久化目录；使用 cosine 距离，方便后续按相似度排序
vectorstore = Chroma.from_documents(
    documents=docs,
    embedding=embeddings,
    persist_directory="./chroma_article_db",
    collection_name="articles",
    collection_metadata={"hnsw:space": "cosine"}
)
print(f"已索引 {len(docs)} 篇文章")
