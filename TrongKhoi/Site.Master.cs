using System;
using System.Web.UI;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace TrongKhoi
{
    public partial class Site : MasterPage
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Tải danh sách danh mục lên menu
                try
                {
                    rptCategories.DataSource = GetAllCategories();
                    rptCategories.DataBind();
                }
                catch (Exception ex)
                {
                    // Xử lý lỗi nếu chưa có database hoặc bảng Categories
                    // Console.WriteLine(ex.Message);
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            // Chuyển hướng tới trang Default kèm theo từ khóa tìm kiếm
            string keyword = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(keyword))
            {
                Response.Redirect("Default.aspx?search=" + Server.UrlEncode(keyword));
            }
        }

        private DataTable GetAllCategories()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Categories";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd)) { sda.Fill(dt); }
                }
            }
            return dt;
        }
    }
}
