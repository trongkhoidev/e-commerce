using System;
using System.Data;
using System.Web.UI;
using System.Data.SqlClient;
using System.Configuration;

namespace TrongKhoi
{
    public partial class Default : Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        int pageSize = 20;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Tự động tạo dữ liệu mẫu nếu chưa có
                try { CreateSampleData(); } catch { }
                
                LoadProducts();
            }
        }

        private void LoadProducts()
        {
            try
            {
                int currentPage = 1;
                if (Request.QueryString["page"] != null)
                {
                    int.TryParse(Request.QueryString["page"], out currentPage);
                }

                int? categoryId = null;
                if (Request.QueryString["cat"] != null)
                {
                    int catId;
                    if (int.TryParse(Request.QueryString["cat"], out catId)) categoryId = catId;
                }

                string search = Request.QueryString["search"];
                int totalCount = 0;

                // Lấy dữ liệu phân trang
                DataTable dtProducts = GetProductsPaged(currentPage, pageSize, categoryId, search, out totalCount);

                // Cập nhật tiêu đề
                if (categoryId.HasValue) lblTitle.InnerText = "Sản phẩm theo danh mục";
                else if (!string.IsNullOrEmpty(search)) lblTitle.InnerText = "Kết quả tìm kiếm cho: " + search;
                else lblTitle.InnerText = "Tất cả sản phẩm";

                // Gán dữ liệu lên Repeater
                if (dtProducts != null && dtProducts.Rows.Count > 0)
                {
                    rptProducts.DataSource = dtProducts;
                    rptProducts.DataBind();
                    lblMessage.Visible = false;
                    
                    // Hiển thị bộ phân trang
                    GeneratePager(totalCount, pageSize, currentPage, categoryId, search);
                }
                else
                {
                    rptProducts.DataSource = null;
                    rptProducts.DataBind();
                    lblMessage.Text = "Không tìm thấy sản phẩm nào.";
                    lblMessage.Visible = true;
                    litPager.Text = "";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Lỗi tải dữ liệu: " + ex.Message;
                lblMessage.Visible = true;
            }
        }

        private void GeneratePager(int totalCount, int pageSize, int currentPage, int? categoryId, string search)
        {
            int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            if (totalPages <= 1)
            {
                litPager.Text = "";
                return;
            }

            string urlPattern = "Default.aspx?page={0}";
            if (categoryId.HasValue) urlPattern += "&cat=" + categoryId.Value;
            if (!string.IsNullOrEmpty(search)) urlPattern += "&search=" + Server.UrlEncode(search);

            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            // Nút Previous
            sb.AppendFormat("<li class='page-item {0}'><a class='page-link' href='{1}'>Trước</a></li>",
                currentPage <= 1 ? "disabled" : "", string.Format(urlPattern, currentPage - 1));

            // Các số trang
            for (int i = 1; i <= totalPages; i++)
            {
                sb.AppendFormat("<li class='page-item {0}'><a class='page-link' href='{1}'>{2}</a></li>",
                    i == currentPage ? "active" : "", string.Format(urlPattern, i), i);
            }

            // Nút Next
            sb.AppendFormat("<li class='page-item {0}'><a class='page-link' href='{1}'>Sau</a></li>",
                currentPage >= totalPages ? "disabled" : "", string.Format(urlPattern, currentPage + 1));

            litPager.Text = sb.ToString();
        }

        // --- DAL Methods moved here to bypass pre-compiled DLL issues ---

        private DataTable GetProductsPaged(int pageIndex, int pageSize, int? categoryId, string searchKeyword, out int totalCount)
        {
            DataTable dt = new DataTable();
            totalCount = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string whereClause = " WHERE 1=1 ";
                if (categoryId.HasValue) whereClause += " AND CategoryID = @CategoryID ";
                if (!string.IsNullOrEmpty(searchKeyword)) whereClause += " AND ProductName LIKE @Search ";

                string countQuery = "SELECT COUNT(*) FROM Products " + whereClause;
                string dataQuery = "SELECT * FROM Products " + whereClause + 
                                  " ORDER BY ProductID DESC " + 
                                  " OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
                con.Open();
                using (SqlCommand cmdCount = new SqlCommand(countQuery, con))
                {
                    if (categoryId.HasValue) cmdCount.Parameters.AddWithValue("@CategoryID", categoryId.Value);
                    if (!string.IsNullOrEmpty(searchKeyword)) cmdCount.Parameters.AddWithValue("@Search", "%" + searchKeyword + "%");
                    totalCount = (int)cmdCount.ExecuteScalar();
                }
                using (SqlCommand cmdData = new SqlCommand(dataQuery, con))
                {
                    if (categoryId.HasValue) cmdData.Parameters.AddWithValue("@CategoryID", categoryId.Value);
                    if (!string.IsNullOrEmpty(searchKeyword)) cmdData.Parameters.AddWithValue("@Search", "%" + searchKeyword + "%");
                    cmdData.Parameters.AddWithValue("@Offset", (pageIndex - 1) * pageSize);
                    cmdData.Parameters.AddWithValue("@PageSize", pageSize);
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmdData)) { sda.Fill(dt); }
                }
            }
            return dt;
        }

        private void CreateSampleData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string checkQuery = "SELECT COUNT(*) FROM Products";
                int count = 0;
                using (SqlCommand cmd = new SqlCommand(checkQuery, con)) { count = (int)cmd.ExecuteScalar(); }

                if (count < 20)
                {
                    string insertQuery = @"
                        INSERT INTO Products (ProductName, Price, Description, CategoryID, ImageURL)
                        SELECT TOP 50 
                            'Sản phẩm mẫu ' + CAST(n AS VARCHAR(10)), 
                            100000 + (n * 5000), 
                            'Mô tả cho sản phẩm mẫu số ' + CAST(n AS VARCHAR(10)), 
                            (SELECT TOP 1 CategoryID FROM Categories), 
                            'phone.jpg'
                        FROM (SELECT ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n FROM sys.objects a, sys.objects b) t
                        WHERE n <= 50";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, con)) { cmd.ExecuteNonQuery(); }
                }
            }
        }
    }
}
