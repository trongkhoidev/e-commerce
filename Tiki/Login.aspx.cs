using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Security;

namespace Tiki
{
    public partial class Login : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (User.Identity.IsAuthenticated)
                {
                    Response.Redirect("Default.aspx");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                lblMessage.Visible = true;
                return;
            }

            if (AuthenticateUser(username, password))
            {
                FormsAuthentication.RedirectFromLoginPage(username, false);
            }
            else
            {
                lblMessage.Text = "Tên đăng nhập hoặc mật khẩu không đúng.";
                lblMessage.Visible = true;
            }
        }

        private bool AuthenticateUser(string username, string password)
        {
            bool isValid = false;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(1) FROM Users WHERE Username = @Username AND Password = @Password";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);
                                        con.Open();
                    // Initialize database
                    string createUsers = @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
                        BEGIN
                            CREATE TABLE Users (
                                UserID INT PRIMARY KEY IDENTITY,
                                Username NVARCHAR(50) UNIQUE NOT NULL,
                                Password NVARCHAR(50) NOT NULL,
                                Role NVARCHAR(20) DEFAULT 'user'
                            );
                            INSERT INTO Users (Username, Password, Role) VALUES ('admin', 'admin123', 'admin'), ('user', 'user123', 'user');
                        END";
                    using (SqlCommand cmdInit = new SqlCommand(createUsers, con)) { cmdInit.ExecuteNonQuery(); }
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    if (count > 0)
                    {
                        isValid = true;
                    }
                }
            }
            return isValid;
        }
    }
}
