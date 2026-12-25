import os

from langchain_huggingface import HuggingFaceEmbeddings
from langchain_chroma import Chroma

# 使用项目本地模型目录，完全离线，不依赖网络 / HuggingFace 缓存
_MODEL_DIR = os.path.join(os.path.dirname(os.path.abspath(__file__)), "models", "bge-small-zh-v1.5")

embeddings = HuggingFaceEmbeddings(
    model_name=_MODEL_DIR,
    model_kwargs={"device": "cpu"},
    encode_kwargs={"normalize_embeddings": True}
)

vectorstore = Chroma(
    persist_directory="./chroma_article_db",
    embedding_function=embeddings,
    collection_name="articles"
)

# 语义搜索（返回相关性分数，越大越相似）
query = "如何连接mysql"
results = vectorstore.similarity_search_with_relevance_scores(query, k=3)

for doc, score in results:
    print(f"文章ID: {doc.metadata['id']}, 相似度: {score:.4f}")
    print(doc.page_content[:100])
    print("---")