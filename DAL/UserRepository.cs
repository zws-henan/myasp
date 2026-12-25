using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using myasp.Models;

namespace myasp.DAL
{
    public class DuplicateAccountException : Exception
    {
        public DuplicateAccountException()
            : base("该账号已被注册。")
        {
        }
    }

    public class UserRepository
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["ArticleSystem"].ConnectionString;

        public bool AccountExists(string account)
        {
            const string sql = "SELECT COUNT(1) FROM users WHERE account = @account";
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.Add("@account", MySqlDbType.VarChar, 255).Value = account;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        public UserInfo GetUserByAccount(string account)
        {
            const string sql = @"SELECT id, account, pwd, img_url, birthday, address, sex, phone, qq, email, validate, login_count, last_login_time, create_time, manager
                                 FROM users WHERE account = @account LIMIT 1";
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.Add("@account", MySqlDbType.VarChar, 255).Value = account;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    return reader.Read() ? ReadUser(reader) : null;
                }
            }
        }

        public UserInfo GetUserById(int id)
        {
            const string sql = @"SELECT id, account, pwd, img_url, birthday, address, sex, phone, qq, email, validate, login_count, last_login_time, create_time, manager
                                 FROM users WHERE id = @id LIMIT 1";
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    return reader.Read() ? ReadUser(reader) : null;
                }
            }
        }

        public int CreateUser(string account, string passwordHash, string imageUrl)
        {
            const string checkSql = "SELECT id FROM users WHERE account = @account FOR UPDATE";
            const string insertSql = @"INSERT INTO users
                (account, pwd, img_url, birthday, address, sex, phone, qq, email, validate, login_count, last_login_time, create_time, manager)
                VALUES (@account, @pwd, @imgUrl, 0, 0, NOW(), 0);
                SELECT LAST_INSERT_ID();";

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    using (var checkCommand = new MySqlCommand(checkSql, connection, transaction))
                    {
                        checkCommand.Parameters.Add("@account", MySqlDbType.VarChar, 255).Value = account;
                        if (checkCommand.ExecuteScalar() != null)
                        {
                            throw new DuplicateAccountException();
                        }
                    }

                    try
                    {
                        using (var insertCommand = new MySqlCommand(insertSql, connection, transaction))
                        {
                            insertCommand.Parameters.Add("@account", MySqlDbType.VarChar, 255).Value = account;
                            insertCommand.Parameters.Add("@pwd", MySqlDbType.VarChar, 255).Value = passwordHash;
                            insertCommand.Parameters.Add("@imgUrl", MySqlDbType.VarChar, 255).Value = imageUrl;
                            int userId = Convert.ToInt32(insertCommand.ExecuteScalar());
                            transaction.Commit();
                            return userId;
                        }
                    }
                    catch (MySqlException ex)
                    {
                        transaction.Rollback();
                        if (ex.Number == 1062)
                        {
                            throw new DuplicateAccountException();
                        }

                        throw;
                    }
                }
            }
        }

        public bool UpdateProfile(int userId, DateTime? birthday, string address, int sex,
            string phone, string qq, string email, string imageUrl)
        {
            const string sql = @"UPDATE users
                                 SET birthday = @birthday, address = @address, sex = @sex,
                                     phone = @phone, qq = @qq, email = @email, img_url = @imgUrl
                                 WHERE id = @id";
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.Add("@birthday", MySqlDbType.Date).Value = birthday.HasValue ? (object)birthday.Value : DBNull.Value;
                command.Parameters.Add("@address", MySqlDbType.VarChar, 255).Value = string.IsNullOrEmpty(address) ? (object)DBNull.Value : address;
                command.Parameters.Add("@sex", MySqlDbType.Int32).Value = sex;
                command.Parameters.Add("@phone", MySqlDbType.VarChar, 255).Value = string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone;
                command.Parameters.Add("@qq", MySqlDbType.VarChar, 255).Value = string.IsNullOrEmpty(qq) ? (object)DBNull.Value : qq;
                command.Parameters.Add("@email", MySqlDbType.VarChar, 255).Value = string.IsNullOrEmpty(email) ? (object)DBNull.Value : email;
                command.Parameters.Add("@imgUrl", MySqlDbType.VarChar, 255).Value = string.IsNullOrEmpty(imageUrl) ? (object)"images/avatar-default.gif" : imageUrl;
                command.Parameters.Add("@id", MySqlDbType.Int32).Value = userId;
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }

        public int RecordLogin(int userId)
        {
            const string updateSql = "UPDATE users SET login_count = IFNULL(login_count, 0) + 1, last_login_time = NOW() WHERE id = @id";
            const string querySql = "SELECT IFNULL(login_count, 0) FROM users WHERE id = @id";

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (var updateCommand = new MySqlCommand(updateSql, connection))
                {
                    updateCommand.Parameters.Add("@id", MySqlDbType.Int32).Value = userId;
                    updateCommand.ExecuteNonQuery();
                }

                using (var queryCommand = new MySqlCommand(querySql, connection))
                {
                    queryCommand.Parameters.Add("@id", MySqlDbType.Int32).Value = userId;
                    return Convert.ToInt32(queryCommand.ExecuteScalar());
                }
            }
        }

        private static UserInfo ReadUser(IDataRecord record)
        {
            return new UserInfo
            {
                Id = Convert.ToInt32(record["id"]),
                Account = Convert.ToString(record["account"]),
                PasswordHash = Convert.ToString(record["pwd"]),
                ImageUrl = record["img_url"] == DBNull.Value ? string.Empty : Convert.ToString(record["img_url"]),
                Birthday = record["birthday"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(record["birthday"]),
                Address = record["address"] == DBNull.Value ? string.Empty : Convert.ToString(record["address"]),
                Sex = record["sex"] == DBNull.Value ? (int?)null : Convert.ToInt32(record["sex"]),
                Phone = record["phone"] == DBNull.Value ? string.Empty : Convert.ToString(record["phone"]),
                Qq = record["qq"] == DBNull.Value ? string.Empty : Convert.ToString(record["qq"]),
                Email = record["email"] == DBNull.Value ? string.Empty : Convert.ToString(record["email"]),
                Validate = record["validate"] == DBNull.Value ? 0 : Convert.ToInt32(record["validate"]),
                LoginCount = record["login_count"] == DBNull.Value ? 0 : Convert.ToInt32(record["login_count"]),
                LastLoginTime = record["last_login_time"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(record["last_login_time"]),
                CreateTime = record["create_time"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(record["create_time"]),
                Manager = record["manager"] == DBNull.Value ? 0 : Convert.ToInt32(record["manager"])
            };
        }
    }
}
