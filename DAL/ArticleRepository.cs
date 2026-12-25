using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using myasp.Models;
using myasp.Services;

namespace myasp.DAL
{
    public class ArticleRepository
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["ArticleSystem"].ConnectionString;

        public int GetArticleCount()
        {
            const string sql = "SELECT COUNT(1) FROM article";
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public List<ArticleListItem> GetPagedArticles(int offset, int pageSize, int currentUserId = 0)
        {
            const string sql = @"SELECT a.id, a.title, a.content, a.create_time, IFNULL(a.read_count, 0) AS read_count,
                                        IFNULL(a.likes, 0) AS likes_count,
                                        a.user_id, u.account AS author_account, u.img_url AS author_avatar,
                                        (SELECT COUNT(1) FROM comment c WHERE c.article_id = a.id) AS comment_count,
                                        EXISTS (SELECT 1 FROM `likes` l WHERE l.article_id = a.id AND l.user_id = @currentUserId) AS is_liked
                                 FROM article a
                                 LEFT JOIN users u ON u.id = a.user_id
                                 ORDER BY a.create_time DESC, a.id DESC
                                 LIMIT @offset, @pageSize";
            return QueryList(sql, command =>
            {
                command.Parameters.Add("@offset", MySqlDbType.Int32).Value = Math.Max(0, offset);
                command.Parameters.Add("@pageSize", MySqlDbType.Int32).Value = pageSize;
                command.Parameters.Add("@currentUserId", MySqlDbType.Int32).Value = currentUserId;
            });
        }

        public ArticleListItem GetArticleById(int id, int currentUserId = 0)
        {
            const string sql = @"SELECT a.id, a.title, a.content, a.create_time, IFNULL(a.read_count, 0) AS read_count,
                                        IFNULL(a.likes, 0) AS likes_count,
                                        a.user_id, u.account AS author_account, u.img_url AS author_avatar,
                                        (SELECT COUNT(1) FROM comment c WHERE c.article_id = a.id) AS comment_count,
                                        EXISTS (SELECT 1 FROM `likes` l WHERE l.article_id = a.id AND l.user_id = @currentUserId) AS is_liked
                                 FROM article a
                                 LEFT JOIN users u ON u.id = a.user_id
                                 WHERE a.id = @id LIMIT 1";
            List<ArticleListItem> items = QueryList(sql, command =>
            {
                command.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
                command.Parameters.Add("@currentUserId", MySqlDbType.Int32).Value = currentUserId;
            });
            return items.Count > 0 ? items[0] : null;
        }

        public int CreateArticle(int userId, string title, string content)
        {
            const string sql = @"INSERT INTO article (title, content, create_time, read_count, likes, user_id)
                                 VALUES (@title, @content, NOW(), 0, 0, @userId);
                                 SELECT LAST_INSERT_ID();";
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.Add("@title", MySqlDbType.VarChar, 255).Value = title;
                command.Parameters.Add("@content", MySqlDbType.Text).Value = content;
                command.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;
                connection.Open();
                int newId = Convert.ToInt32(command.ExecuteScalar());
                VectorSyncHelper.UpsertArticle(newId, title, content);
                return newId;
            }
        }

        public bool UpdateArticle(int articleId, int currentUserId, bool isManager, string title, string content)
        {
            const string sql = @"UPDATE article
                                 SET title = @title, content = @content
                                 WHERE id = @id AND (@isManager = 1 OR user_id = @currentUserId)";
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.Add("@title", MySqlDbType.VarChar, 255).Value = title;
                command.Parameters.Add("@content", MySqlDbType.Text).Value = content;
                command.Parameters.Add("@id", MySqlDbType.Int32).Value = articleId;
                command.Parameters.Add("@currentUserId", MySqlDbType.Int32).Value = currentUserId;
                command.Parameters.Add("@isManager", MySqlDbType.Int32).Value = isManager ? 1 : 0;
                connection.Open();
                bool updated = command.ExecuteNonQuery() == 1;
                if (updated)
                {
                    VectorSyncHelper.UpsertArticle(articleId, title, content);
                }
                return updated;
            }
        }

        public void IncrementReadCount(int articleId)
        {
            const string sql = "UPDATE article SET read_count = IFNULL(read_count, 0) + 1 WHERE id = @id";
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.Add("@id", MySqlDbType.Int32).Value = articleId;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public int DeleteArticles(IList<int> requestedIds, int currentUserId, bool isManager, out int skippedCount)
        {
            var ids = SanitizeIds(requestedIds);
            if (ids.Count == 0)
            {
                skippedCount = 0;
                return 0;
            }

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var authorizedIds = new List<int>();
                        string selectSql = "SELECT id FROM article WHERE id IN (" +
                                           BuildParameters(ids, "sel", out List<MySqlParameter> selectParams) + ") " +
                                           "AND (@isManager = 1 OR user_id = @currentUserId) FOR UPDATE";

                        using (var selectCommand = new MySqlCommand(selectSql, connection, transaction))
                        {
                            selectCommand.Parameters.AddRange(selectParams.ToArray());
                            selectCommand.Parameters.Add("@isManager", MySqlDbType.Int32).Value = isManager ? 1 : 0;
                            selectCommand.Parameters.Add("@currentUserId", MySqlDbType.Int32).Value = currentUserId;
                            using (var reader = selectCommand.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    authorizedIds.Add(Convert.ToInt32(reader["id"]));
                                }
                            }
                        }

                        skippedCount = ids.Count - authorizedIds.Count;
                        if (authorizedIds.Count == 0)
                        {
                            transaction.Commit();
                            return 0;
                        }

                        string inReply = BuildParameters(authorizedIds, "rep", out List<MySqlParameter> repParams);
                        using (var deleteReplies = new MySqlCommand(
                            "DELETE r FROM reply r INNER JOIN comment c ON r.comment_id = c.id WHERE c.article_id IN (" + inReply + ")",
                            connection, transaction))
                        {
                            deleteReplies.Parameters.AddRange(repParams.ToArray());
                            deleteReplies.ExecuteNonQuery();
                        }

                        string inComment = BuildParameters(authorizedIds, "cmt", out List<MySqlParameter> cmtParams);
                        using (var deleteComments = new MySqlCommand(
                            "DELETE FROM comment WHERE article_id IN (" + inComment + ")",
                            connection, transaction))
                        {
                            deleteComments.Parameters.AddRange(cmtParams.ToArray());
                            deleteComments.ExecuteNonQuery();
                        }

                        string inArticle = BuildParameters(authorizedIds, "art", out List<MySqlParameter> artParams);
                        int deleted;
                        using (var deleteArticles = new MySqlCommand(
                            "DELETE FROM article WHERE id IN (" + inArticle + ") AND (@isManager = 1 OR user_id = @currentUserId)",
                            connection, transaction))
                        {
                            deleteArticles.Parameters.AddRange(artParams.ToArray());
                            deleteArticles.Parameters.Add("@isManager", MySqlDbType.Int32).Value = isManager ? 1 : 0;
                            deleteArticles.Parameters.Add("@currentUserId", MySqlDbType.Int32).Value = currentUserId;
                            deleted = deleteArticles.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        VectorSyncHelper.DeleteArticles(authorizedIds);
                        return deleted;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private List<ArticleListItem> QueryList(string sql, Action<MySqlCommand> addParameters)
        {
            var result = new List<ArticleListItem>();
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                addParameters(command);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new ArticleListItem
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Title = reader["title"] == DBNull.Value ? string.Empty : Convert.ToString(reader["title"]),
                            Content = reader["content"] == DBNull.Value ? string.Empty : Convert.ToString(reader["content"]),
                            CreateTime = reader["create_time"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["create_time"]),
                            ReadCount = Convert.ToInt32(reader["read_count"]),
                            UserId = reader["user_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["user_id"]),
                            AuthorAccount = reader["author_account"] == DBNull.Value ? string.Empty : Convert.ToString(reader["author_account"]),
                            AuthorAvatarUrl = reader["author_avatar"] == DBNull.Value ? string.Empty : Convert.ToString(reader["author_avatar"]),
                            CommentCount = Convert.ToInt32(reader["comment_count"]),
                            LikesCount = Convert.ToInt32(reader["likes_count"]),
                            IsLiked = Convert.ToBoolean(reader["is_liked"])
                        });
                    }
                }
            }

            return result;
        }

        private static List<int> SanitizeIds(IEnumerable<int> ids)
        {
            var result = new List<int>();
            if (ids == null)
            {
                return result;
            }

            foreach (int id in ids)
            {
                if (id > 0 && !result.Contains(id))
                {
                    result.Add(id);
                }
            }

            return result;
        }

        private static string BuildParameters(IList<int> ids, string prefix, out List<MySqlParameter> parameters)
        {
            var names = new List<string>();
            parameters = new List<MySqlParameter>();
            for (int i = 0; i < ids.Count; i++)
            {
                string name = "@" + prefix + i;
                names.Add(name);
                parameters.Add(new MySqlParameter(name, MySqlDbType.Int32) { Value = ids[i] });
            }

            return string.Join(",", names.ToArray());
        }
    }
}
