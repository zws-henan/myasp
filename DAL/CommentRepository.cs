using System;
using System.Collections.Generic;
using System.Configuration;
using MySql.Data.MySqlClient;
using myasp.Models;

namespace myasp.DAL
{
    public class CommentRepository
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["ArticleSystem"].ConnectionString;

        public List<CommentItem> GetComments(int articleId)
        {
            const string commentSql = @"SELECT c.id, c.article_id, c.user_id, u.account, u.img_url, c.content, c.create_time
                                        FROM comment c
                                        LEFT JOIN users u ON u.id = c.user_id
                                        WHERE c.article_id = @articleId
                                        ORDER BY c.create_time ASC, c.id ASC";
            const string replySql = @"SELECT r.id, r.comment_id, r.user_id, u.account, r.content, r.create_time
                                      FROM reply r
                                      INNER JOIN comment c ON c.id = r.comment_id
                                      LEFT JOIN users u ON u.id = r.user_id
                                      WHERE c.article_id = @articleId
                                      ORDER BY r.create_time ASC, r.id ASC";

            var comments = new List<CommentItem>();
            var repliesByComment = new Dictionary<int, List<ReplyItem>>();

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (var commentCommand = new MySqlCommand(commentSql, connection))
                {
                    commentCommand.Parameters.Add("@articleId", MySqlDbType.Int32).Value = articleId;
                    using (var reader = commentCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            comments.Add(new CommentItem
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                ArticleId = Convert.ToInt32(reader["article_id"]),
                                UserId = reader["user_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["user_id"]),
                                Account = reader["account"] == DBNull.Value ? string.Empty : Convert.ToString(reader["account"]),
                                AvatarUrl = reader["img_url"] == DBNull.Value ? string.Empty : Convert.ToString(reader["img_url"]),
                                Content = reader["content"] == DBNull.Value ? string.Empty : Convert.ToString(reader["content"]),
                                CreateTime = reader["create_time"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["create_time"])
                            });
                        }
                    }
                }

                using (var replyCommand = new MySqlCommand(replySql, connection))
                {
                    replyCommand.Parameters.Add("@articleId", MySqlDbType.Int32).Value = articleId;
                    using (var reader = replyCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var reply = new ReplyItem
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                CommentId = Convert.ToInt32(reader["comment_id"]),
                                UserId = reader["user_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["user_id"]),
                                Account = reader["account"] == DBNull.Value ? string.Empty : Convert.ToString(reader["account"]),
                                Content = reader["content"] == DBNull.Value ? string.Empty : Convert.ToString(reader["content"]),
                                CreateTime = reader["create_time"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["create_time"])
                            };
                            if (!repliesByComment.ContainsKey(reply.CommentId))
                            {
                                repliesByComment[reply.CommentId] = new List<ReplyItem>();
                            }

                            repliesByComment[reply.CommentId].Add(reply);
                        }
                    }
                }
            }

            foreach (CommentItem comment in comments)
            {
                if (repliesByComment.ContainsKey(comment.Id))
                {
                    comment.Replies = repliesByComment[comment.Id];
                }
            }

            return comments;
        }

        public int AddComment(int articleId, int userId, string content)
        {
            const string sql = @"INSERT INTO comment (user_id, content, create_time, article_id)
                                 VALUES (@userId, @content, NOW(), @articleId);
                                 SELECT LAST_INSERT_ID();";
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;
                command.Parameters.Add("@content", MySqlDbType.VarChar, 255).Value = content;
                command.Parameters.Add("@articleId", MySqlDbType.Int32).Value = articleId;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public bool AddReply(int commentId, int articleId, int userId, string content)
        {
            const string checkSql = "SELECT COUNT(1) FROM comment WHERE id = @commentId AND article_id = @articleId";
            const string insertSql = @"INSERT INTO reply (content, user_id, comment_id, create_time)
                                       VALUES (@content, @userId, @commentId, NOW())";

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (var checkCommand = new MySqlCommand(checkSql, connection))
                {
                    checkCommand.Parameters.Add("@commentId", MySqlDbType.Int32).Value = commentId;
                    checkCommand.Parameters.Add("@articleId", MySqlDbType.Int32).Value = articleId;
                    if (Convert.ToInt32(checkCommand.ExecuteScalar()) == 0)
                    {
                        return false;
                    }
                }

                using (var insertCommand = new MySqlCommand(insertSql, connection))
                {
                    insertCommand.Parameters.Add("@content", MySqlDbType.VarChar, 255).Value = content;
                    insertCommand.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;
                    insertCommand.Parameters.Add("@commentId", MySqlDbType.Int32).Value = commentId;
                    return insertCommand.ExecuteNonQuery() == 1;
                }
            }
        }

        public bool DeleteComment(int commentId, int articleId, int currentUserId)
        {
            const string selectSql = @"SELECT c.id FROM comment c
                                       INNER JOIN article a ON a.id = c.article_id
                                       WHERE c.id = @commentId AND c.article_id = @articleId
                                       AND (a.user_id = @userId OR c.user_id = @userId)
                                       FOR UPDATE";
            const string deleteRepliesSql = "DELETE FROM reply WHERE comment_id = @commentId";
            const string deleteCommentSql = "DELETE FROM comment WHERE id = @commentId AND article_id = @articleId";

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (var selectCommand = new MySqlCommand(selectSql, connection, transaction))
                        {
                            selectCommand.Parameters.Add("@commentId", MySqlDbType.Int32).Value = commentId;
                            selectCommand.Parameters.Add("@articleId", MySqlDbType.Int32).Value = articleId;
                            selectCommand.Parameters.Add("@userId", MySqlDbType.Int32).Value = currentUserId;
                            if (selectCommand.ExecuteScalar() == null)
                            {
                                transaction.Rollback();
                                return false;
                            }
                        }

                        using (var deleteReplies = new MySqlCommand(deleteRepliesSql, connection, transaction))
                        {
                            deleteReplies.Parameters.Add("@commentId", MySqlDbType.Int32).Value = commentId;
                            deleteReplies.ExecuteNonQuery();
                        }

                        using (var deleteComment = new MySqlCommand(deleteCommentSql, connection, transaction))
                        {
                            deleteComment.Parameters.Add("@commentId", MySqlDbType.Int32).Value = commentId;
                            deleteComment.Parameters.Add("@articleId", MySqlDbType.Int32).Value = articleId;
                            deleteComment.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool DeleteReply(int replyId, int articleId, int currentUserId)
        {
            const string sql = @"DELETE r FROM reply r
                                 INNER JOIN comment c ON c.id = r.comment_id
                                 INNER JOIN article a ON a.id = c.article_id
                                 WHERE r.id = @replyId AND c.article_id = @articleId
                                 AND (a.user_id = @userId OR c.user_id = @userId OR r.user_id = @userId)";

            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.Add("@replyId", MySqlDbType.Int32).Value = replyId;
                command.Parameters.Add("@articleId", MySqlDbType.Int32).Value = articleId;
                command.Parameters.Add("@userId", MySqlDbType.Int32).Value = currentUserId;
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }

        public CommentItem GetCommentById(int commentId)
        {
            const string sql = @"SELECT c.id, c.article_id, c.user_id, u.account, u.img_url, c.content, c.create_time
                                 FROM comment c
                                 LEFT JOIN users u ON u.id = c.user_id
                                 WHERE c.id = @commentId LIMIT 1";
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.Add("@commentId", MySqlDbType.Int32).Value = commentId;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new CommentItem
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        ArticleId = Convert.ToInt32(reader["article_id"]),
                        UserId = reader["user_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["user_id"]),
                        Account = reader["account"] == DBNull.Value ? string.Empty : Convert.ToString(reader["account"]),
                        AvatarUrl = reader["img_url"] == DBNull.Value ? string.Empty : Convert.ToString(reader["img_url"]),
                        Content = reader["content"] == DBNull.Value ? string.Empty : Convert.ToString(reader["content"]),
                        CreateTime = reader["create_time"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["create_time"])
                    };
                }
            }
        }

        public ReplyItem GetReplyById(int replyId)
        {
            const string sql = @"SELECT r.id, r.comment_id, r.user_id, u.account, r.content, r.create_time
                                 FROM reply r
                                 LEFT JOIN users u ON u.id = r.user_id
                                 WHERE r.id = @replyId LIMIT 1";
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.Add("@replyId", MySqlDbType.Int32).Value = replyId;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new ReplyItem
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        CommentId = Convert.ToInt32(reader["comment_id"]),
                        UserId = reader["user_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["user_id"]),
                        Account = reader["account"] == DBNull.Value ? string.Empty : Convert.ToString(reader["account"]),
                        Content = reader["content"] == DBNull.Value ? string.Empty : Convert.ToString(reader["content"]),
                        CreateTime = reader["create_time"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["create_time"])
                    };
                }
            }
        }
    }
}
