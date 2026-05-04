using System;
using System.Data;
using System.Web.UI;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;

namespace TrongKhoi
{
    public partial class Default : Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        int pageSize = 12;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try { CreateSampleData(); } catch { }
                LoadProducts();
            }
        }

        private void LoadProducts()
        {
            try
            {
                int currentPage = 1;
                if (Request.QueryString["page"] != null) int.TryParse(Request.QueryString["page"], out currentPage);

                int? categoryId = null;
                if (Request.QueryString["cat"] != null)
                {
                    int catId;
                    if (int.TryParse(Request.QueryString["cat"], out catId)) categoryId = catId;
                }

                string search = Request.QueryString["search"];
                int totalCount = 0;

                DataTable dtProducts = GetProductsPaged(currentPage, pageSize, categoryId, search, out totalCount);

                if (categoryId.HasValue) lblTitle.InnerText = "Sản phẩm theo danh mục";
                else if (!string.IsNullOrEmpty(search)) lblTitle.InnerText = "Kết quả tìm kiếm: " + search;
                else lblTitle.InnerText = "Sản phẩm công nghệ mới (" + totalCount + ")";

                if (dtProducts != null && dtProducts.Rows.Count > 0)
                {
                    rptProducts.DataSource = dtProducts;
                    rptProducts.DataBind();
                    lblMessage.Visible = false;
                    GeneratePager(totalCount, pageSize, currentPage, categoryId, search);
                }
                else
                {
                    rptProducts.DataSource = null;
                    rptProducts.DataBind();
                    lblMessage.Text = "Không tìm thấy sản phẩm.";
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
            if (totalPages <= 1) { litPager.Text = ""; return; }

            string urlPattern = "Default.aspx?page={0}";
            if (categoryId.HasValue) urlPattern += "&cat=" + categoryId.Value;
            if (!string.IsNullOrEmpty(search)) urlPattern += "&search=" + Server.UrlEncode(search);

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendFormat("<li class='page-item {0}'><a class='page-link' href='{1}'>Trước</a></li>",
                currentPage <= 1 ? "disabled" : "", string.Format(urlPattern, currentPage - 1));

            for (int i = 1; i <= totalPages; i++)
            {
                sb.AppendFormat("<li class='page-item {0}'><a class='page-link' href='{1}'>{2}</a></li>",
                    i == currentPage ? "active" : "", string.Format(urlPattern, i), i);
            }

            sb.AppendFormat("<li class='page-item {0}'><a class='page-link' href='{1}'>Sau</a></li>",
                currentPage >= totalPages ? "disabled" : "", string.Format(urlPattern, currentPage + 1));

            litPager.Text = sb.ToString();
        }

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
                
                // Force update for professional names
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Products; DELETE FROM Categories; DBCC CHECKIDENT ('Categories', RESEED, 0);", con)) { cmd.ExecuteNonQuery(); }
                
                string insertCats = "INSERT INTO Categories (CategoryName) VALUES (N'Điện thoại'), (N'Máy tính'), (N'Phụ kiện'), (N'Gia dụng');";
                using (SqlCommand cmd = new SqlCommand(insertCats, con)) { cmd.ExecuteNonQuery(); }

                string imgPath = Server.MapPath("~/img");
                if (Directory.Exists(imgPath))
                {
                    string[] files = Directory.GetFiles(imgPath, "*.jpg");
                    int i = 1;
                    foreach (string file in files)
                    {
                        string fileName = Path.GetFileName(file);
                        int catId = 1;
                        string prodName = "";
                        string desc = "Sản phẩm công nghệ chính hãng, bảo hành 12 tháng, giao hàng toàn quốc.";

                        if (fileName == "phone.jpg") { catId = 1; prodName = "iPhone 15 Pro Max 256GB"; }
                        else if (fileName == "phone2.jpg") { catId = 1; prodName = "Samsung Galaxy S24 Ultra"; }
                        else if (fileName == "phone3.jpg") { catId = 1; prodName = "Google Pixel 8 Pro"; }
                        else if (fileName == "laptop.jpg") { catId = 2; prodName = "MacBook Pro M3 Max"; }
                        else if (fileName == "laptop2.jpg") { catId = 2; prodName = "Dell XPS 15 9530"; }
                        else if (fileName == "laptop3.jpg") { catId = 2; prodName = "ASUS ROG Zephyrus G14"; }
                        else if (fileName == "accessory.jpg") { catId = 3; prodName = "Tai nghe Sony WH-1000XM5"; }
                        else if (fileName == "accessory2.jpg") { catId = 3; prodName = "Chuột Logitech MX Master 3S"; }
                        else if (fileName == "accessory3.jpg") { catId = 3; prodName = "Bàn phím cơ Keychron Q1 Pro"; }
                        else if (fileName == "home.jpg") { catId = 4; prodName = "Robot hút bụi Roborock S8"; }
                        else if (fileName == "home2.jpg") { catId = 4; prodName = "Nồi chiên không dầu Philips"; }
                        else if (fileName == "home3.jpg") { catId = 4; prodName = "Máy lọc không khí Xiaomi Pro"; }
                        else { catId = (i % 4) + 1; prodName = "Sản phẩm công nghệ " + i; }

                        string insertProd = "INSERT INTO Products (ProductName, Price, Description, CategoryID, ImageURL) VALUES (@Name, @Price, @Desc, @CatID, @Img)";
                        using (SqlCommand cmd = new SqlCommand(insertProd, con))
                        {
                            cmd.Parameters.AddWithValue("@Name", prodName);
                            cmd.Parameters.AddWithValue("@Price", 5000000 + (i * 1500000));
                            cmd.Parameters.AddWithValue("@Desc", desc);
                            cmd.Parameters.AddWithValue("@CatID", catId);
                            cmd.Parameters.AddWithValue("@Img", fileName);
                            cmd.ExecuteNonQuery();
                        }
                        i++;
                    }
                }
            }
        }
    }
}
