using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

namespace TrongKhoi
{
    public partial class Admin : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated || User.Identity.Name.ToLower() != "admin")
            {
                Response.Redirect("Default.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadStats();
                LoadProducts();
            }
        }

        private void LoadStats()
        {
            lblVisitorCount.Text = Application["VisitorCount"]?.ToString() ?? "0";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Products", con))
                {
                    con.Open();
                    int productCount = Convert.ToInt32(cmd.ExecuteScalar());
                    lblProductCount.Text = productCount.ToString();
                }
            }
        }

        private void LoadProducts()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Products ORDER BY ProductID DESC", con))
                {
                    con.Open();
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd)) { sda.Fill(dt); }
                }
            }
            gvProducts.DataSource = dt;
            gvProducts.DataBind();
        }

        protected void btnAddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtProductName.Text.Trim();
                decimal price = Convert.ToDecimal(txtPrice.Text.Trim());
                int categoryId = Convert.ToInt32(ddlCategory.SelectedValue);
                string imageUrl = txtImageURL.Text.Trim();
                string description = txtDescription.Text.Trim();

                if (string.IsNullOrEmpty(name)) { ShowMessage("Tên sản phẩm không được trống.", false); return; }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Products (ProductName, Price, Description, CategoryID, ImageURL) VALUES (@Name, @Price, @Desc, @CatID, @Img)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@Desc", description);
                        cmd.Parameters.AddWithValue("@CatID", categoryId);
                        cmd.Parameters.AddWithValue("@Img", string.IsNullOrEmpty(imageUrl) ? "phone.jpg" : imageUrl);
                        
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                
                // Clear form
                txtProductName.Text = "";
                txtPrice.Text = "";
                txtDescription.Text = "";
                txtImageURL.Text = "";
                
                ShowMessage("Thêm sản phẩm thành công!", true);
                LoadProducts();
                LoadStats();
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi thêm sản phẩm: " + ex.Message, false);
            }
        }

        protected void gvProducts_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvProducts.EditIndex = e.NewEditIndex;
            LoadProducts();
        }

        protected void gvProducts_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvProducts.EditIndex = -1;
            LoadProducts();
        }

        protected void gvProducts_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int productId = Convert.ToInt32(gvProducts.DataKeys[e.RowIndex].Value);
                GridViewRow row = gvProducts.Rows[e.RowIndex];
                
                string name = (row.FindControl("txtEditName") as TextBox).Text;
                decimal price = Convert.ToDecimal((row.FindControl("txtEditPrice") as TextBox).Text);
                int catId = Convert.ToInt32((row.FindControl("txtEditCategory") as TextBox).Text);
                string img = (row.FindControl("txtEditImage") as TextBox).Text;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Products SET ProductName=@Name, Price=@Price, CategoryID=@CatID, ImageURL=@Img WHERE ProductID=@ID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@CatID", catId);
                        cmd.Parameters.AddWithValue("@Img", img);
                        cmd.Parameters.AddWithValue("@ID", productId);
                        
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                gvProducts.EditIndex = -1;
                LoadProducts();
                ShowMessage("Cập nhật thành công!", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi cập nhật: " + ex.Message, false);
            }
        }

        protected void gvProducts_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int productId = Convert.ToInt32(gvProducts.DataKeys[e.RowIndex].Value);
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Products WHERE ProductID=@ID", con))
                    {
                        cmd.Parameters.AddWithValue("@ID", productId);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadProducts();
                LoadStats();
                ShowMessage("Đã xóa sản phẩm!", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi xóa sản phẩm: " + ex.Message, false);
            }
        }

        private void ShowMessage(string msg, bool isSuccess)
        {
            lblMessage.Text = msg;
            lblMessage.CssClass = isSuccess ? "d-block mb-3 fw-bold text-success" : "d-block mb-3 fw-bold text-danger";
            lblMessage.Visible = true;
        }
    }
}
