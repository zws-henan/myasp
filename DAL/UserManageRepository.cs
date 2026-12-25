using System;
using System.Collections.Generic;
using System.Configuration;
using MySql.Data.MySqlClient;
using myasp.Models;

namespace myasp.DAL
{
    public class UserManageSummary
    {
        public int TotalCount { get; set; }

        public int PendingCount { get; set; }

        public int NormalCount { get; set; }

        public int AdminCount { get; set; }
    }

    public class UserDeleteSummary
    {
        public int DeletedCount { get; set; }

        public int SkippedAdminCount { get; set; }
    }

    public class UserManageRepository
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["ArticleSystem"].ConnectionString;

        private const string SelectColumns = @"SELECT id, account, img_url, birthday, address, sex, phone, qq, email,
                    validate, login_count, last_login_time, create_time, manager
                    FROM users";

        public UserManageSummary GetSummary()
        {
            const string sql = @"SELECT
                COUNT(1) AS total_count,
                SUM(CASE WHEN IFNULL(validate, 0) <> 1 THEN 1 ELSE 0 END) AS pending_count,
                SUM(CASE WHEN IFNULL(manager, 0) = 0 THEN 1 ELSE 0 END) AS normal_count,
                SUM(CASE WHEN IFNULL(manager, 0) = 1 THEN 1 ELSE 0 END) AS admin_count
                FROM users";
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    reader.Read();
                    return new UserManageSummary
                    {
                        TotalCount = Convert.ToInt32(reader["total_count"]),
                        PendingCount = reader["pending_count"] == DBNull.Value ? 0 : Convert.ToInt32(reader["pending_count"]),
                        NormalCount = reader["normal_count"] == DBNull.Value ? 0 : Convert.ToInt32(reader["normal_count"]),
                        AdminCount = reader["admin_count"] == DBNull.Value ? 0 : Convert.ToInt32(reader["admin_count"])
                    };
                }
            }
        }

        public int GetCount(string status, string keyword)
        {
            string whereSql = BuildWhere(status, keyword);
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand("SELECT COUNT(1) FROM users" + whereSql, connection))
            {
                AddFilterParameters(command, status, keyword);
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public List<UserInfo> GetUsers(string status, string keyword, int offset, int pageSize)
        {
            string sql = SelectColumns + BuildWhere(status, keyword) +
                         " ORDER BY IFNULL(manager,0) ASC, create_time DESC, id DESC LIMIT @offset, @pageSize";
            var list = new List<UserInfo>();
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                AddFilterParameters(command, status, keyword);
                command.Parameters.Add("@offset", MySqlDbType.Int32).Value = Math.Max(0, offset);
                command.Parameters.Add("@pageSize", MySqlDbType.Int32).Value = pageSize;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(ReadUser(reader));
                    }
                }
            }
            return list;
        }

        public bool SetOrdinaryUserValidate(int targetUserId, bool approved)
        {
            const string sql = "UPDATE users SET validate = @validate WHERE id = @id AND IFNULL(manager, 0) = 0";
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.Add("@validate", MySqlDbType.Int32).Value = approved ? 1 : 0;
                command.Parameters.Add("@id", MySqlDbType.Int32).Value = targetUserId;
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }

        public UserDeleteSummary DeleteOrdinaryUsers(IList<int> requestedIds, int currentAdminId)
        {
            var requested = new List<int>();
            if (requestedIds != null)
            {
                foreach (int id in requestedIds)
                {
                    if (id > 0 && !requested.Contains(id))
                    {
                        requested.Add(id);
                    }
                }
            }

            var result = new UserDeleteSummary();
            if (requested.Count == 0)
            {
                result.SkippedAdminCount = requestedIds == null ? 0 : requestedIds.Count;
                return result;
            }

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    var deletableIds = new List<int>();
                    using (var selectCommand = new MySqlCommand())
                    {
                        selectCommand.Connection = connection;
                        selectCommand.Transaction = transaction;
                        string inSql = BuildInClause("id", requested, selectCommand);
                        selectCommand.CommandText = "SELECT id FROM users WHERE " + inSql + " AND IFNULL(manager, 0) = 0 AND id <> @currentAdminId FOR UPDATE";
                        selectCommand.Parameters.Add("@currentAdminId", MySqlDbType.Int32).Value = currentAdminId;
                        using (var reader = selectCommand.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                deletableIds.Add(Convert.ToInt32(reader["id"]));
                            }
                        }
                    }

                    result.DeletedCount = deletableIds.Count;
                    result.SkippedAdminCount = Math.Max(0, requested.Count - deletableIds.Count);

                    if (deletableIds.Count > 0)
                    {
                        using (var likeUpdateCommand = new MySqlCommand())
                        {
                            likeUpdateCommand.Connection = connection;
                            likeUpdateCommand.Transaction = transaction;
                            string inSql = BuildInClause("l.user_id", deletableIds, likeUpdateCommand);
                            likeUpdateCommand.CommandText = @"UPDATE article a
                                INNER JOIN `likes` l ON l.article_id = a.id
                                SET a.likes = GREATEST(0, IFNULL(a.likes, 0) - 1)
                                WHERE " + inSql;
                            likeUpdateCommand.ExecuteNonQuery();
                        }

                        using (var deleteLikesCommand = new MySqlCommand())
                        {
                            deleteLikesCommand.Connection = connection;
                            deleteLikesCommand.Transaction = transaction;
                            string inSql = BuildInClause("user_id", deletableIds, deleteLikesCommand);
                            deleteLikesCommand.CommandText = "DELETE FROM `likes` WHERE " + inSql;
                            deleteLikesCommand.ExecuteNonQuery();
                        }

                        using (var deleteUsersCommand = new MySqlCommand())
                        {
                            deleteUsersCommand.Connection = connection;
                            deleteUsersCommand.Transaction = transaction;
                            string inSql = BuildInClause("id", deletableIds, deleteUsersCommand);
                            deleteUsersCommand.CommandText = "DELETE FROM users WHERE " + inSql + " AND IFNULL(manager, 0) = 0 AND id <> @currentAdminId";
                            deleteUsersCommand.Parameters.Add("@currentAdminId", MySqlDbType.Int32).Value = currentAdminId;
                            deleteUsersCommand.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            }

            return result;
        }

        private static string BuildWhere(string status, string keyword)
        {
            var parts = new List<string>();
            if (status == "pending")
            {
                parts.Add("IFNULL(validate, 0) <> 1");
            }
            else if (status == "approved")
            {
                parts.Add("IFNULL(validate, 0) = 1");
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                parts.Add("(account LIKE @kw OR phone LIKE @kw)");
            }

            return parts.Count == 0 ? string.Empty : " WHERE " + string.Join(" AND ", parts);
        }

        private static void AddFilterParameters(MySqlCommand command, string status, string keyword)
        {
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                command.Parameters.Add("@kw", MySqlDbType.VarChar, 255).Value = "%" + keyword.Trim() + "%";
            }
        }

        private static string BuildInClause(string columnName, List<int> ids, MySqlCommand command)
        {
            var names = new List<string>();
            for (int i = 0; i < ids.Count; i++)
            {
                string name = "@p" + i;
                names.Add(name);
                command.Parameters.Add(name, MySqlDbType.Int32).Value = ids[i];
            }
            return columnName + " IN (" + string.Join(",", names) + ")";
        }

        private static UserInfo ReadUser(MySqlDataReader reader)
        {
            return new UserInfo
            {
                Id = Convert.ToInt32(reader["id"]),
                Account = reader["account"] == DBNull.Value ? string.Empty : Convert.ToString(reader["account"]),
                ImageUrl = reader["img_url"] == DBNull.Value ? string.Empty : Convert.ToString(reader["img_url"]),
                Birthday = reader["birthday"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["birthday"]),
                Address = reader["address"] == DBNull.Value ? string.Empty : Convert.ToString(reader["address"]),
                Sex = reader["sex"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["sex"]),
                Phone = reader["phone"] == DBNull.Value ? string.Empty : Convert.ToString(reader["phone"]),
                Qq = reader["qq"] == DBNull.Value ? string.Empty : Convert.ToString(reader["qq"]),
                Email = reader["email"] == DBNull.Value ? string.Empty : Convert.ToString(reader["email"]),
                Validate = reader["validate"] == DBNull.Value ? 0 : Convert.ToInt32(reader["validate"]),
                LoginCount = reader["login_count"] == DBNull.Value ? 0 : Convert.ToInt32(reader["login_count"]),
                LastLoginTime = reader["last_login_time"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["last_login_time"]),
                CreateTime = reader["create_time"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["create_time"]),
                Manager = reader["manager"] == DBNull.Value ? 0 : Convert.ToInt32(reader["manager"])
            };
        }
    }
}
