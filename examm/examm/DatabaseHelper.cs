using System.Data.SqlClient;
using System.Configuration;
using System;

namespace examm
{
    public class DatabaseHelper
    {
        private string connectionString;

        public DatabaseHelper()
        {
            connectionString = ConfigurationManager.ConnectionStrings["ExammConnection"].ConnectionString;
        }

        public User GetUserByLogin(string login, string password)
        {
            User user = null;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT id, login, password, name FROM users WHERE login = @login AND password = @password";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@login", login);
                command.Parameters.AddWithValue("@password", password);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    user = new User();

                    // Чтение с помощью индекса и приведения типов
                    object idValue = reader[0];
                    object loginValue = reader[1];
                    object passwordValue = reader[2];
                    object nameValue = reader[3];

                    user.id = idValue != DBNull.Value ? Convert.ToInt32(idValue) : 0;
                    user.login = loginValue != DBNull.Value ? Convert.ToString(loginValue) : string.Empty;
                    user.password = passwordValue != DBNull.Value ? Convert.ToString(passwordValue) : string.Empty;
                    user.name = nameValue != DBNull.Value ? Convert.ToString(nameValue) : string.Empty;
                }

                reader.Close();
            }

            return user;
        }
    }
}