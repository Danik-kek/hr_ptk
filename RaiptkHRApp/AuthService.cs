using Microsoft.Data.SqlClient;

namespace RaiptkHRApp
{
    public static class AuthService
    {
        public static UserSession? Login(string login, string password)
        {
            using var conn = new SqlConnection(DbConfig.ConnectionString);
            var cmd = new SqlCommand(@"
                SELECT u.UserID, u.EmployeeID, 
                       TRIM(e.Surname + ' ' + e.Name + ' ' + ISNULL(e.Patronymic, '')) as FullName, 
                       u.Role
                FROM Users u
                JOIN Employees e ON u.EmployeeID = e.EmployeeID
                WHERE u.Login = @login AND u.Password = @password AND u.IsActive = 1", conn);

            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@password", password);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new UserSession
                {
                    UserId = reader.GetInt32(0),
                    EmployeeId = reader.GetInt32(1),
                    FullName = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                    Role = reader.GetString(3)
                };
            }
            return null;
        }
    }
}