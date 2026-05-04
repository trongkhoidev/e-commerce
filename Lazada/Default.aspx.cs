using System;
using System.Data;
using System.Web.UI;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;

namespace Lazada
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
                else lblTitle.InnerText = "Gợi ý cho bạn (" + totalCount + ")";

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
                
                // Final reset for ultra-professional names based on image analysis
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Products; DELETE FROM Categories; DBCC CHECKIDENT ('Categories', RESEED, 0);", con)) { cmd.ExecuteNonQuery(); }
                
                string insertCats = "INSERT INTO Categories (CategoryName) VALUES (N'Thời trang'), (N'Mỹ phẩm'), (N'Điện tử'), (N'Thể thao');";
                using (SqlCommand cmd = new SqlCommand(insertCats, con)) { cmd.ExecuteNonQuery(); }

                string imgPath = Server.MapPath("~/img");
                if (Directory.Exists(imgPath))
                {
                    string[] files = Directory.GetFiles(imgPath, "*.*");
                    int i = 1;
                    foreach (string file in files)
                    {
                        string ext = Path.GetExtension(file).ToLower();
                        if (ext != ".png" && ext != ".jpg" && ext != ".jpeg") continue;

                        string fileName = Path.GetFileName(file);
                        int catId = 1;
                        string prodName = "";
                        string desc = "";

                        // Precise mapping based on image analysis
                        if (fileName == "fashion_1.png") { catId = 1; prodName = "Set đồ công sở nữ thanh lịch"; desc = "Thiết kế hiện đại, tôn dáng, phù hợp cho môi trường văn phòng chuyên nghiệp."; }
                        else if (fileName == "fashion_2.png") { catId = 1; prodName = "Váy Peach Dress quyến rũ"; desc = "Chất liệu lụa mềm mại, màu sắc trẻ trung cho những buổi tiệc nhẹ."; }
                        else if (fileName == "fashion_3.png") { catId = 1; prodName = "Đầm hoa nhí Vintage"; desc = "Phong cách nhẹ nhàng, tinh tế cho những ngày hè rực rỡ."; }
                        else if (fileName == "fashion_4.png") { catId = 1; prodName = "Áo khoác Tweed tiểu thư"; desc = "Hàng cao cấp, giữ ấm tốt và mang lại vẻ ngoài sang trọng."; }
                        else if (fileName == "fashion_5.png") { catId = 1; prodName = "Set nỉ nam phong cách Hàn Quốc"; desc = "Năng động, cá tính, phù hợp đi chơi hoặc tập thể thao."; }
                        
                        else if (fileName == "cosmetic_1.png") { catId = 2; prodName = "Combo phục hồi tóc chuyên sâu"; desc = "Dưỡng chất từ thiên nhiên, giúp tóc chắc khỏe từ gốc đến ngọn."; }
                        else if (fileName == "cosmetic_2.png") { catId = 2; prodName = "Set trang điểm chuyên nghiệp 12 mó"; desc = "Đầy đủ các dụng cụ cần thiết cho một diện mạo hoàn hảo."; }
                        else if (fileName == "cosmetic_3.png") { catId = 2; prodName = "Kem dưỡng trắng da ban đêm B12"; desc = "Giúp da trắng sáng mịn màng sau 2 tuần sử dụng."; }
                        
                        else if (fileName == "electronic_1.png") { catId = 3; prodName = "Camera EZVIZ Wifi 360 độ"; desc = "Độ phân giải 4K, quan sát ban đêm rõ nét, cảnh báo chuyển động."; }
                        else if (fileName == "electronic_2.png") { catId = 3; prodName = "Tai nghe chống ồn Bluetooth"; desc = "Âm thanh Hi-Fi sống động, thời lượng pin lên đến 40 giờ."; }
                        else if (fileName == "electronic_3.png") { catId = 3; prodName = "Máy ảnh DSLR chuyên nghiệp"; desc = "Khả năng quay phim 4K, lấy nét cực nhanh, phù hợp cho vlogger."; }
                        
                        else if (fileName == "sport_1.png") { catId = 4; prodName = "Quả bóng đá thi đấu FIFA Quality"; desc = "Bền bỉ, độ nảy tiêu chuẩn cho các trận đấu chuyên nghiệp."; }
                        else if (fileName == "sport_2.png") { catId = 4; prodName = "Giày chạy bộ siêu nhẹ"; desc = "Lót đệm êm ái, hỗ trợ chuyển động tối ưu cho vận động viên."; }
                        
                        else if (fileName.Contains("fashio")) { catId = 1; prodName = "Thời trang Trendy " + i; desc = "Cập nhật xu hướng mới nhất."; }
                        else if (fileName.Contains("cosmetic")) { catId = 2; prodName = "Mỹ phẩm Beauty " + i; desc = "Sản phẩm chăm sóc sắc đẹp cao cấp."; }
                        else if (fileName.Contains("electronic")) { catId = 3; prodName = "Thiết bị số Smart " + i; desc = "Công nghệ thông minh cho cuộc sống."; }
                        else if (fileName.Contains("sport")) { catId = 4; prodName = "Dụng cụ thể thao Sport " + i; desc = "Hỗ trợ rèn luyện sức khỏe mỗi ngày."; }
                        else { catId = (i % 4) + 1; prodName = "Sản phẩm Lazada " + i; desc = "Hàng chính hãng, chất lượng đảm bảo."; }

                        string insertProd = "INSERT INTO Products (ProductName, Price, Description, CategoryID, ImageURL) VALUES (@Name, @Price, @Desc, @CatID, @Img)";
                        using (SqlCommand cmd = new SqlCommand(insertProd, con))
                        {
                            cmd.Parameters.AddWithValue("@Name", prodName);
                            cmd.Parameters.AddWithValue("@Price", 200000 + (i * 35000));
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
