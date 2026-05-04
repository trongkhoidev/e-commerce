using System;
using System.Data;
using System.Web.UI;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections.Generic;

namespace Tiki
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

                if (categoryId.HasValue) lblTitle.InnerText = "Danh Mục Sách Đang Xem";
                else if (!string.IsNullOrEmpty(search)) lblTitle.InnerText = "Kết quả tìm kiếm: " + search;
                else lblTitle.InnerText = "Sách Mới & Bán Chạy (" + totalCount + ")";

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
                    lblMessage.Text = "Không tìm thấy cuốn sách nào.";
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
                
                // One-time check for data quality (real titles)
                int hasRealTitles = 0;
                try { using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Products WHERE ProductName LIKE N'Sách Tham Khảo%'", con)) { hasRealTitles = (int)cmd.ExecuteScalar(); } } catch { }

                if (hasRealTitles > 0 || true) // Always reset this time to fix all titles
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Products; DELETE FROM Categories; DBCC CHECKIDENT ('Categories', RESEED, 0);", con)) { cmd.ExecuteNonQuery(); }
                    
                    string insertCats = "INSERT INTO Categories (CategoryName) VALUES (N'Tiểu thuyết'), (N'Kinh tế'), (N'Khoa học'), (N'Truyện tranh'), (N'Kỹ năng');";
                    using (SqlCommand cmd = new SqlCommand(insertCats, con)) { cmd.ExecuteNonQuery(); }

                    string insertQuery = @"
                        INSERT INTO Products (ProductName, Price, Description, CategoryID, ImageURL) VALUES 
                        (N'Hồ Điệp và Kình Ngư', 165000, N'Tiểu thuyết lãng mạn đầy xúc cảm.', 1, 'tieuthuyet_1.png'),
                        (N'Người Đàn Ông Mang Tên Ove', 125000, N'Câu chuyện cảm động về ông già Ove.', 1, 'tieuthuyet_2.png'),
                        (N'Chúa Tể Những Chiếc Nhẫn', 350000, N'Kiệt tác văn học giả tưởng.', 1, 'chuate_nhan.png'),
                        (N'Nhà Giả Kim', 110000, N'Hành trình tìm kiếm vận mệnh.', 1, 'nhagiakim.png'),
                        (N'Harry Potter', 280000, N'Cậu bé phù thủy huyền thoại.', 1, 'harrypotter.png'),
                        (N'Dầu và Máu', 210000, N'Lịch sử và kinh tế dầu mỏ.', 2, 'kinhte_1.png'),
                        (N'Khoa học lối sống', 195000, N'Hiểu về cơ thể và trí tuệ.', 3, 'khoahoc_1.png'),
                        (N'Tư duy mạch lạc', 145000, N'Nghệ thuật tư duy logic.', 5, 'kynang_1.png'),
                        (N'Hoàng Tử Bé', 95000, N'Câu chuyện ngụ ngôn tuyệt đẹp.', 4, 'hoangtube.png'),
                        (N'Thằng Bờm', 65000, N'Truyện tranh dân gian hài hước.', 4, 'truyentranh_1.png'),
                        (N'Khoa học 5', 45000, N'Sách giáo khoa khoa học lớp 5.', 3, 'book_extra_1.png'),
                        (N'Khoa học làm giàu', 115000, N'Bí mật đạt được sự giàu có bền vững.', 3, 'book_extra_2.png'),
                        (N'Vũ trụ kì diệu', 155000, N'Khám phá bí ẩn không gian cho trẻ em.', 3, 'book_extra_3.png'),
                        (N'Kinh tế học vì lợi ích chung', 220000, N'Tầm nhìn mới về kinh tế hiện đại.', 2, 'book_extra_4.png'),
                        (N'Nguyên lý kế toán', 185000, N'Kiến thức nền tảng về kế toán tài chính.', 2, 'book_extra_5.png'),
                        (N'Tư duy phản biện (Zoe McKey)', 140000, N'Kỹ năng tư duy sắc bén cho cuộc sống.', 5, 'book_extra_6.png'),
                        (N'Đọc vị bất kỳ ai', 135000, N'Cách thấu hiểu tâm lý người đối diện.', 5, 'book_extra_7.png'),
                        (N'Rèn luyện tư duy phản biện', 130000, N'Phương pháp rèn luyện trí tuệ mỗi ngày.', 5, 'book_extra_8.png'),
                        (N'Doraemon Tập 1', 25000, N'Hành trình đầu tiên của mèo máy.', 4, 'book_extra_9.png'),
                        (N'Doraemon Plus', 30000, N'Các tập truyện ngắn đặc sắc khác.', 4, 'book_extra_10.png'),
                        (N'Naruto Quyển 1', 35000, N'Bắt đầu hành trình của ninja Naruto.', 4, 'book_extra_11.png'),
                        (N'Thỏ Bảy Màu', 85000, N'Truyện tranh hài hước cực hot.', 4, 'book_extra_12.png'),
                        (N'Chú Thuật Hồi Chiến 1', 45000, N'Siêu phẩm manga hành động kịch tính.', 4, 'book_extra_13.png'),
                        (N'Cô bé quàng khăn đỏ', 20000, N'Truyện cổ tích kinh điển cho bé.', 4, 'book_extra_14.png'),
                        (N'Không gia đình', 120000, N'Hành trình đầy nghị lực của chú bé Rémi.', 1, 'book_extra_15.png'),
                        (N'Thanh xuân của em', 95000, N'Tản văn nhẹ nhàng về tuổi trẻ.', 1, 'book_extra_16.png'),
                        (N'Cuốn theo chiều gió', 250000, N'Kiệt tác văn học kinh điển thế giới.', 1, 'book_extra_17.png'),
                        (N'Khoa học giấc ngủ', 180000, N'Hiểu về giấc ngủ để sống trọn vẹn hơn.', 3, 'book_extra_18.png');
                    ";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, con)) { cmd.ExecuteNonQuery(); }
                }
            }
        }
    }
}
