using System;
using System.Data;
using System.Data.SqlClient;
using FAMS.DL;
using FAMS.Helpers;
using FAMS.Models;

namespace FAMS.BL
{
    public class AuthManager
    {
        private static AuthManager _instance;
        private static readonly object _lock = new object();
        public static AuthManager Instance
        {
            get { if (_instance == null) lock (_lock) if (_instance == null) _instance = new AuthManager(); return _instance; }
        }

        public User CurrentUser { get; private set; }
        public bool IsLoggedIn { get { return CurrentUser != null; } }

        private AuthManager() { }

        public void CreateDefaultAdmin()
        {
            try
            {
                object count = DatabaseManager.Instance.ExecuteScalar("SELECT COUNT(*) FROM users WHERE role='Admin'");
                if (count != null && Convert.ToInt32(count) > 0)
                {
                    // Always reset lock and update password on startup so admin is never locked out
                    string newHash = PasswordHelper.Hash("12345678");
                    DatabaseManager.Instance.ExecuteNonQuery(
                        "UPDATE users SET failed_login_attempts=0, is_active=1, password_hash=@p WHERE email='admin@fams.com'",
                        new SqlParameter("@p", newHash));
                    return;
                }

                string hash = PasswordHelper.Hash("12345678");
                DatabaseManager.Instance.ExecuteNonQuery(
                    "INSERT INTO users (name,email,password_hash,role,is_active,failed_login_attempts,created_date) VALUES (@n,@e,@p,'Admin',1,0,@d)",
                    new SqlParameter("@n", "Administrator"),
                    new SqlParameter("@e", "admin@fams.com"),
                    new SqlParameter("@p", hash),
                    new SqlParameter("@d", DateTime.Now));
            }
            catch { }
        }

        public User Login(string email, string password, out string errorMessage)
        {
            errorMessage = "";
            try
            {
                DataTable dt = DatabaseManager.Instance.ExecuteQuery(
                    "SELECT * FROM users WHERE email=@e",
                    new SqlParameter("@e", email));

                if (dt.Rows.Count == 0) { errorMessage = "Invalid email or password."; return null; }
                DataRow row = dt.Rows[0];
                if (!Convert.ToBoolean(row["is_active"])) { errorMessage = "Account is deactivated. Contact admin."; return null; }

                int fails = Convert.ToInt32(row["failed_login_attempts"]);
                if (fails >= 5) { errorMessage = "Account locked after 5 failed attempts. Contact admin."; return null; }

                if (!PasswordHelper.Verify(password, row["password_hash"].ToString()))
                {
                    DatabaseManager.Instance.ExecuteNonQuery(
                        "UPDATE users SET failed_login_attempts = failed_login_attempts + 1 WHERE email=@e",
                        new SqlParameter("@e", email));
                    int remaining = 4 - fails;
                    errorMessage = remaining > 0
                        ? string.Format("Incorrect password. {0} attempt(s) remaining.", remaining)
                        : "Account locked. Contact admin.";
                    return null;
                }

                DatabaseManager.Instance.ExecuteNonQuery(
                    "UPDATE users SET failed_login_attempts=0, last_login_date=@d WHERE email=@e",
                    new SqlParameter("@d", DateTime.Now),
                    new SqlParameter("@e", email));

                CurrentUser = new User
                {
                    UserId = Convert.ToInt32(row["user_id"]),
                    Name = row["name"].ToString(),
                    Email = row["email"].ToString(),
                    Role = row["role"].ToString(),
                    IsActive = true
                };
                return CurrentUser;
            }
            catch (Exception ex) { errorMessage = "Login error: " + ex.Message; return null; }
        }

        public void Logout() { CurrentUser = null; }
    }
}
