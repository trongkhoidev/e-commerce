using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace TrongKhoi.DAL
{
    public class ProductDAL
    {
        // Lấy chuỗi kết nối từ Web.config
        private string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        // Hàm lấy tất cả sản phẩm
        public DataTable GetAllProducts()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // Hàm lấy sản phẩm theo danh mục (Category)
        public DataTable GetProductsByCategory(int categoryId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products WHERE CategoryID = @CategoryID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                    con.Open();
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // Hàm lấy chi tiết một sản phẩm dựa vào ID
        public DataTable GetProductByID(int productId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products WHERE ProductID = @ProductID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productId);
                    con.Open();
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }
            }
            return dt;
        }
        
        // Hàm lấy tất cả danh mục để hiển thị lên Menu
        public DataTable GetAllCategories()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Categories";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }
            }
            return dt;
        }
        // Hàm lấy sản phẩm phân trang
        public DataTable GetProductsPaged(int pageIndex, int pageSize, int? categoryId, string searchKeyword, out int totalCount)
        {
            DataTable dt = new DataTable();
            totalCount = 0;
            
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // Xây dựng điều kiện lọc
                string whereClause = " WHERE 1=1 ";
                if (categoryId.HasValue) whereClause += " AND CategoryID = @CategoryID ";
                if (!string.IsNullOrEmpty(searchKeyword)) whereClause += " AND ProductName LIKE @Search ";

                // Câu lệnh đếm tổng số bản ghi
                string countQuery = "SELECT COUNT(*) FROM Products " + whereClause;
                
                // Câu lệnh lấy dữ liệu phân trang (SQL Server 2012+)
                string dataQuery = "SELECT * FROM Products " + whereClause + 
                                  " ORDER BY ProductID DESC " + 
                                  " OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

                con.Open();

                // 1. Lấy tổng số lượng
                using (SqlCommand cmdCount = new SqlCommand(countQuery, con))
                {
                    if (categoryId.HasValue) cmdCount.Parameters.AddWithValue("@CategoryID", categoryId.Value);
                    if (!string.IsNullOrEmpty(searchKeyword)) cmdCount.Parameters.AddWithValue("@Search", "%" + searchKeyword + "%");
                    totalCount = (int)cmdCount.ExecuteScalar();
                }

                // 2. Lấy dữ liệu trang hiện tại
                using (SqlCommand cmdData = new SqlCommand(dataQuery, con))
                {
                    if (categoryId.HasValue) cmdData.Parameters.AddWithValue("@CategoryID", categoryId.Value);
                    if (!string.IsNullOrEmpty(searchKeyword)) cmdData.Parameters.AddWithValue("@Search", "%" + searchKeyword + "%");
                    cmdData.Parameters.AddWithValue("@Offset", (pageIndex - 1) * pageSize);
                    cmdData.Parameters.AddWithValue("@PageSize", pageSize);
                    
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmdData))
                    {
                        sda.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // Hàm hỗ trợ thêm dữ liệu mẫu (Sử dụng một lần để test phân trang)
        public void CreateSampleData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                // Kiểm tra xem đã có dữ liệu chưa, nếu ít quá thì thêm
                string checkQuery = "SELECT COUNT(*) FROM Products";
                int count = 0;
                using (SqlCommand cmd = new SqlCommand(checkQuery, con))
                {
                    count = (int)cmd.ExecuteScalar();
                }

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
                    
                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
