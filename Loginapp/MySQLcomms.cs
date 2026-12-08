using MySql.Data.MySqlClient;
using System;

namespace Loginapp
{
    public class MySQLcomms
    {
        private readonly string connectionString =
            "Server=localhost;" +
            "Database=Userbase;" +
            "Uid=root;" +
            "Pwd=;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public vecUserbase GetUser(string user_name)
        {
            if (string.IsNullOrWhiteSpace(user_name))
                return null;

// Using ist hier elegant, weil es die Verbindung automatisch schließt, auch wenn eine Exception auftritt.
            using (MySqlConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT username, hashedpassword, salt
                    FROM users
                    WHERE username = @username
                    LIMIT 1;";

                using (MySqlCommand command =
                       new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@username", user_name);

                    using (MySqlDataReader reader =
                           command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            vecUserbase user = new vecUserbase();

                            user.user_name =
                                reader.GetString(
                                    reader.GetOrdinal("username"));

                            user.user_password_hash =
                                Convert.ToBase64String(
                                    (byte[])reader["hashedpassword"]);

                            user.user_salt =
                                Convert.ToBase64String(
                                    (byte[])reader["salt"]);

                            return user;
                        }
                    }
                }
            }

            return null;
        }
    }
}

