using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SalesApp
{
    public partial class FrmProductManagement : Form
    {
        private readonly string connectionString =
            "Data Source=LAPTOP-NH2SO5JQ\\MASTERMOS;Initial Catalog=StationeryManagement;Integrated Security=True;TrustServerCertificate=True;";

        private readonly string photoFolder = Path.Combine(Application.StartupPath, "ProductPhotos");
        private string photoPath = "";

        public FrmProductManagement()
        {
            InitializeComponent();
            if (!Directory.Exists(photoFolder))
                Directory.CreateDirectory(photoFolder);
        }

        private void FrmProductManagement_Load(object sender, EventArgs e)
        {
            LoadDataToGrid();
            dgvProduct.CellClick += dgvProduct_CellClick;
            txtSearch.TextChanged += txtSearch_TextChanged;
        }

        private void LoadDataToGrid(string searchText = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT ProductID, ProductName, MaterialCode, StockQuantity AS Quantity,
                               ImportPrice, UnitPrice AS SellingPrice, Note, PhotoPath
                        FROM dbo.Product";

                    if (!string.IsNullOrWhiteSpace(searchText))
                        query += " WHERE ProductID LIKE @search OR ProductName LIKE @search OR MaterialCode LIKE @search";

                    query += " ORDER BY ProductID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(searchText))
                            cmd.Parameters.AddWithValue("@search", "%" + searchText.Trim() + "%");

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvProduct.DataSource = dt;

                            // Tiêu đề tiếng Việt đẹp
                            dgvProduct.Columns["ProductID"].HeaderText = "Mã SP";
                            dgvProduct.Columns["ProductName"].HeaderText = "Tên sản phẩm";
                            dgvProduct.Columns["MaterialCode"].HeaderText = "Mã chất liệu";
                            dgvProduct.Columns["Quantity"].HeaderText = "Tồn kho";
                            dgvProduct.Columns["ImportPrice"].HeaderText = "Giá nhập";
                            dgvProduct.Columns["SellingPrice"].HeaderText = "Giá bán";
                            dgvProduct.Columns["Note"].HeaderText = "Ghi chú";
                            dgvProduct.Columns["PhotoPath"].Visible = false;

                            // Định dạng đẹp
                            dgvProduct.Columns["ImportPrice"].DefaultCellStyle.Format = "N0";
                            dgvProduct.Columns["SellingPrice"].DefaultCellStyle.Format = "N0";
                            dgvProduct.Columns["Quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu sản phẩm:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvProduct.Rows.Count) return;

            DataGridViewRow row = dgvProduct.Rows[e.RowIndex];

            txtProductCode.Text = row.Cells["ProductID"].Value?.ToString() ?? "";
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString() ?? "";
            txtMaterialCode.Text = row.Cells["MaterialCode"].Value?.ToString() ?? "";
            txtQuantity.Text = row.Cells["Quantity"].Value?.ToString() ?? "0";
            txtImportPrice.Text = row.Cells["ImportPrice"].Value?.ToString() ?? "0";
            txtUnitPrice.Text = row.Cells["SellingPrice"].Value?.ToString() ?? "0";
            txtNote.Text = row.Cells["Note"].Value?.ToString() ?? "";

            photoPath = row.Cells["PhotoPath"].Value?.ToString() ?? "";
            if (!string.IsNullOrEmpty(photoPath) && File.Exists(photoPath))
            {
                try
                {
                    picPhoto.Image = Image.FromFile(photoPath);
                    picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
                }
                catch { picPhoto.Image = null; }
            }
            else picPhoto.Image = null;
        }

        private void btnSelectPhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Hình ảnh|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Title = "Chọn ảnh sản phẩm";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    photoPath = ofd.FileName;
                    picPhoto.Image = Image.FromFile(photoPath);
                    picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private string SavePhotoToProject(string productId)
        {
            if (string.IsNullOrEmpty(photoPath) || !File.Exists(photoPath)) return null;
            string ext = Path.GetExtension(photoPath);
            string newPath = Path.Combine(photoFolder, productId + ext);
            try
            {
                if (File.Exists(newPath)) File.Delete(newPath);
                File.Copy(photoPath, newPath);
                return newPath;
            }
            catch { return null; }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductCode.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã sản phẩm!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductCode.Focus(); return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Kiểm tra trùng mã
                    var checkCmd = new SqlCommand("SELECT COUNT(*) FROM Product WHERE ProductID = @id", conn);
                    checkCmd.Parameters.AddWithValue("@id", txtProductCode.Text.Trim());
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Mã sản phẩm đã tồn tại!", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string savedPhoto = SavePhotoToProject(txtProductCode.Text.Trim());

                    string sql = @"INSERT INTO Product 
                        (ProductID, ProductName, MaterialCode, StockQuantity, ImportPrice, UnitPrice, Note, PhotoPath)
                        VALUES (@id, @name, @mat, @qty, @import, @unit, @note, @photo)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtProductCode.Text.Trim());
                        cmd.Parameters.AddWithValue("@name", txtProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@mat", string.IsNullOrWhiteSpace(txtMaterialCode.Text) ? (object)DBNull.Value : txtMaterialCode.Text.Trim());
                        cmd.Parameters.AddWithValue("@qty", string.IsNullOrWhiteSpace(txtQuantity.Text) ? 0 : int.Parse(txtQuantity.Text));
                        cmd.Parameters.AddWithValue("@import", string.IsNullOrWhiteSpace(txtImportPrice.Text) ? 0m : decimal.Parse(txtImportPrice.Text));
                        cmd.Parameters.AddWithValue("@unit", string.IsNullOrWhiteSpace(txtUnitPrice.Text) ? 0m : decimal.Parse(txtUnitPrice.Text));
                        cmd.Parameters.AddWithValue("@note", string.IsNullOrWhiteSpace(txtNote.Text) ? (object)DBNull.Value : txtNote.Text.Trim());
                        cmd.Parameters.AddWithValue("@photo", string.IsNullOrEmpty(savedPhoto) ? (object)DBNull.Value : savedPhoto);

                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Thêm sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataToGrid();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sản phẩm:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductCode.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!", "Chưa chọn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string savedPhoto = SavePhotoToProject(txtProductCode.Text.Trim());

                    string sql = @"UPDATE Product SET 
                        ProductName=@name, MaterialCode=@mat, StockQuantity=@qty,
                        ImportPrice=@import, UnitPrice=@unit, Note=@note, PhotoPath=@photo
                        WHERE ProductID=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtProductCode.Text.Trim());
                        cmd.Parameters.AddWithValue("@name", txtProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@mat", string.IsNullOrWhiteSpace(txtMaterialCode.Text) ? (object)DBNull.Value : txtMaterialCode.Text.Trim());
                        cmd.Parameters.AddWithValue("@qty", string.IsNullOrWhiteSpace(txtQuantity.Text) ? 0 : int.Parse(txtQuantity.Text));
                        cmd.Parameters.AddWithValue("@import", string.IsNullOrWhiteSpace(txtImportPrice.Text) ? 0m : decimal.Parse(txtImportPrice.Text));
                        cmd.Parameters.AddWithValue("@unit", string.IsNullOrWhiteSpace(txtUnitPrice.Text) ? 0m : decimal.Parse(txtUnitPrice.Text));
                        cmd.Parameters.AddWithValue("@note", string.IsNullOrWhiteSpace(txtNote.Text) ? (object)DBNull.Value : txtNote.Text.Trim());
                        cmd.Parameters.AddWithValue("@photo", string.IsNullOrEmpty(savedPhoto) ? (object)DBNull.Value : savedPhoto);

                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Cập nhật sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataToGrid();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductCode.Text)) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        new SqlCommand("DELETE FROM Product WHERE ProductID = @id", conn)
                        {
                            Parameters = { new SqlParameter("@id", txtProductCode.Text.Trim()) }
                        }.ExecuteNonQuery();

                        // Xóa ảnh
                        string[] files = Directory.GetFiles(photoFolder, txtProductCode.Text.Trim() + ".*");
                        foreach (string f in files) try { File.Delete(f); } catch { }
                    }
                    MessageBox.Show("Xóa thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataToGrid();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa:\n" + ex.Message);
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadDataToGrid(txtSearch.Text.Trim());

        private void btnShowList_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadDataToGrid();
            ClearFields();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearFields()
        {
            txtProductCode.Clear();
            txtProductName.Clear();
            txtMaterialCode.Clear();
            txtQuantity.Clear();
            txtImportPrice.Clear();
            txtUnitPrice.Clear();
            txtNote.Clear();
            picPhoto.Image = null;
            photoPath = "";
            txtProductCode.Focus();
        }
    }
}