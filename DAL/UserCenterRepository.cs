using System;
using System.Collections.Generic;
using System.Configuration;
using MySql.Data.MySqlClient;
using myasp.Models;

namespace myasp.DAL
{
    public class UserCenterRepository
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["ArticleSystem"].ConnectionString;

        public UserCenterCounts GetCounts(int userId)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                return new UserCenterCounts
                {
                    PublishCount = QueryCount(connection, "SELECT COUNT(1) FROM article WHERE user_id = @userId", userId),
                    LikeCount = QueryCount(connection, "SELECT COUNT(1) FROM `likes` WHERE user_id = @userId", userId),
                    CommentCount = QueryCount(connection, "SELECT COUNT(1) FROM comment WHERE user_id = @userId", userId)
                };
            }
        }

        public int GetTabCount(int userId, string tab)
        {
            string sql;
            switch (tab)
            {
                case "like":
                    sql = "SELECT COUNT(1) FROM `likes` WHERE user_id = @userId";
                    break;
                case "comment":
                    sql = "SELECT COUNT(1) FROM comment WHERE user_id = @userId";
                    break;
                default:
                    sql = "SELECT COUNT(1) FROM article WHERE user_id = @userId";
                    break;
            }

            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public List<CenterItem> GetItems(int userId, string tab, int offset, int pageSize)
        {
            string sql;
            switch (tab)
            {
                case "like":
                    sql = @"SELECT a.id AS article_id, 0 AS comment_id, a.title, a.content,
                                   a.create_time AS article_create_time, IFNULL(a.read_count, 0) AS read_count,
                                   IFNULL(a.likes, 0) AS likes_count, a.user_id AS author_user_id, u.account AS author_account, 1 AS is_liked,
                                   NULL AS my_comment_content, l.create_time AS action_time
                            FROM article a
                            INNER JOIN `likes` l ON l.article_id = a.id AND l.user_id = @userId
                            LEFT JOIN users u ON u.id = a.user_id
                            ORDER BY l.create_time DESC, l.id DESC
                            LIMIT @offset, @pageSize";
                    break;
                case "comment":
                    sql = @"SELECT a.id AS article_id, c.id AS comment_id, a.title, a.content,
                                   a.create_time AS article_create_time, IFNULL(a.read_count, 0) AS read_count,
                                   IFNULL(a.likes, 0) AS likes_count, a.user_id AS author_user_id, u.account AS author_account,
                                   EXISTS (SELECT 1 FROM `likes` l2 WHERE l2.article_id = a.id AND l2.user_id = @userId) AS is_liked,
                                   c.content AS my_comment_content, c.create_time AS action_time
                            FROM article a
                            INNER JOIN comment c ON c.article_id = a.id AND c.user_id = @userId
                            LEFT JOIN users u ON u.id = a.user_id
                            ORDER BY c.create_time DESC, c.id DESC
                            LIMIT @offset, @pageSize";
                    break;
                default:
                    sql = @"SELECT a.id AS article_id, 0 AS comment_id, a.title, a.content,
                                   a.create_time AS article_create_time, IFNULL(a.read_count, 0) AS read_count,
                                   IFNULL(a.likes, 0) AS likes_count, a.user_id AS author_user_id, u.account AS author_account,
                                   EXISTS (SELECT 1 FROM `likes` l2 WHERE l2.article_id = a.id AND l2.user_id = @userId) AS is_liked,
                                   NULL AS my_comment_content, a.create_time AS action_time
                            FROM article a
                            LEFT JOIN users u ON u.id = a.user_id
                            WHERE a.user_id = @userId
                            ORDER BY a.create_time DESC, a.id DESC
                            LIMIT @offset, @pageSize";
                    break;
            }

            var items = new List<CenterItem>();
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;
                command.Parameters.Add("@offset", MySqlDbType.Int32).Value = Math.Max(0, offset);
                command.Parameters.Add("@pageSize", MySqlDbType.Int32).Value = pageSize;
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new CenterItem
                        {
                            ArticleId = Convert.ToInt32(reader["article_id"]),
                            CommentId = Convert.ToInt32(reader["comment_id"]),
                            Title = reader["title"] == DBNull.Value ? string.Empty : Convert.ToString(reader["title"]),
                            Content = reader["content"] == DBNull.Value ? string.Empty : Convert.ToString(reader["content"]),
                            ArticleCreateTime = reader["article_create_time"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["article_create_time"]),
                            ReadCount = Convert.ToInt32(reader["read_count"]),
                            LikesCount = Convert.ToInt32(reader["likes_count"]),
                            IsLiked = Convert.ToBoolean(reader["is_liked"]),
                            AuthorAccount = reader["author_account"] == DBNull.Value ? string.Empty : Convert.ToString(reader["author_account"]),
                            AuthorUserId = Convert.ToInt32(reader["author_user_id"]),
                            MyCommentContent = reader["my_comment_content"] == DBNull.Value ? string.Empty : Convert.ToString(reader["my_comment_content"]),
                            ActionTime = reader["action_time"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["action_time"])
                        });
                    }
                }
            }

            return items;
        }

        private static int QueryCount(MySqlConnection connection, string sql, int userId)
        {
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
    }
}
