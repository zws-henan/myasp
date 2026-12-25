using System;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace myasp.DAL
{
    public class LikeToggleResult
    {
        public bool Success { get; set; }

        public bool IsLiked { get; set; }

        public int LikesCount { get; set; }

        public string Message { get; set; }
    }

    public class LikeRepository
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["ArticleSystem"].ConnectionString;

        public LikeToggleResult Toggle(int articleId, int userId)
        {
            if (articleId <= 0 || userId <= 0)
            {
                return Fail("参数无效，无法点赞。");
            }

            const string lockArticleSql = "SELECT IFNULL(likes, 0) FROM article WHERE id = @articleId FOR UPDATE";
            const string findLikeSql = @"SELECT id FROM `likes`
                                         WHERE user_id = @userId AND article_id = @articleId LIMIT 1 FOR UPDATE";
            const string insertLikeSql = @"INSERT INTO `likes` (user_id, article_id, create_time)
                                           VALUES (@userId, @articleId, NOW())";
            const string deleteLikeSql = "DELETE FROM `likes` WHERE id = @likeId";
            const string addCountSql = "UPDATE article SET likes = IFNULL(likes, 0) + 1 WHERE id = @articleId";
            const string reduceCountSql = "UPDATE article SET likes = IF(IFNULL(likes, 0) > 0, likes - 1, 0) WHERE id = @articleId";
            const string readCountSql = "SELECT IFNULL(likes, 0) FROM article WHERE id = @articleId";

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (var lockCommand = new MySqlCommand(lockArticleSql, connection, transaction))
                        {
                            lockCommand.Parameters.Add("@articleId", MySqlDbType.Int32).Value = articleId;
                            if (lockCommand.ExecuteScalar() == null)
                            {
                                transaction.Rollback();
                                return Fail("该日志不存在或已被删除。");
                            }
                        }

                        object existingLikeId = null;
                        using (var findCommand = new MySqlCommand(findLikeSql, connection, transaction))
                        {
                            findCommand.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;
                            findCommand.Parameters.Add("@articleId", MySqlDbType.Int32).Value = articleId;
                            existingLikeId = findCommand.ExecuteScalar();
                        }

                        bool isLiked;
                        if (existingLikeId != null)
                        {
                            using (var deleteCommand = new MySqlCommand(deleteLikeSql, connection, transaction))
                            {
                                deleteCommand.Parameters.Add("@likeId", MySqlDbType.Int32).Value = Convert.ToInt32(existingLikeId);
                                deleteCommand.ExecuteNonQuery();
                            }

                            using (var reduceCommand = new MySqlCommand(reduceCountSql, connection, transaction))
                            {
                                reduceCommand.Parameters.Add("@articleId", MySqlDbType.Int32).Value = articleId;
                                reduceCommand.ExecuteNonQuery();
                            }

                            isLiked = false;
                        }
                        else
                        {
                            using (var insertCommand = new MySqlCommand(insertLikeSql, connection, transaction))
                            {
                                insertCommand.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;
                                insertCommand.Parameters.Add("@articleId", MySqlDbType.Int32).Value = articleId;
                                insertCommand.ExecuteNonQuery();
                            }

                            using (var addCommand = new MySqlCommand(addCountSql, connection, transaction))
                            {
                                addCommand.Parameters.Add("@articleId", MySqlDbType.Int32).Value = articleId;
                                addCommand.ExecuteNonQuery();
                            }

                            isLiked = true;
                        }

                        int likesCount;
                        using (var countCommand = new MySqlCommand(readCountSql, connection, transaction))
                        {
                            countCommand.Parameters.Add("@articleId", MySqlDbType.Int32).Value = articleId;
                            likesCount = Convert.ToInt32(countCommand.ExecuteScalar());
                        }

                        transaction.Commit();
                        return new LikeToggleResult
                        {
                            Success = true,
                            IsLiked = isLiked,
                            LikesCount = likesCount
                        };
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private static LikeToggleResult Fail(string message)
        {
            return new LikeToggleResult
            {
                Success = false,
                Message = message
            };
        }
    }
}
