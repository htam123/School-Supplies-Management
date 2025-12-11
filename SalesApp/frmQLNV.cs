using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SalesApp
{
    public partial class frmQLNV : Form
    {
        private readonly string connectionString =
            "Data Source=LAPTOP-NH2SO5JQ\\MASTERMOS;Initial Catalog=StationeryManagement;Integrated Security=True;TrustServerCertificate=True;Connection Timeout=30;";
        private readonly string photoFolder = Path.Combine(Application.StartupPath, "StaffPhotos");

        public frmQLNV()
        {
            InitializeComponent();
            if (!Directory.Exists(photoFolder)) Directory.CreateDirectory(photoFolder);
        }

        private void frmQLNV_Load(object sender, EventArgs e)
        {
            LoadData();
            dgvView.CellClick += dgvView_CellClick;
            dgvView.DataBindingComplete += dgvView_DataBindingComplete;
            btnChooseImage.Click += btnChooseImage_Click;
            txtSearch.TextChanged += txtSearch_TextChanged;
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT EmployeeID, FirstName, LastName, Gender,
                                    BirthDate, Address, Phone FROM Employee";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Thêm cột ảo để hiển thị ảnh
                    dt.Columns.Add("PhotoPath", typeof(string));
                    dt.Columns.Add("GenderText", typeof(string)); // Cột hiển thị giới tính

                    foreach (DataRow row in dt.Rows)
                    {
                        string id = row["EmployeeID"]?.ToString() ?? "";
                        string[] files = Directory.GetFiles(photoFolder, id + ".*");
                        row["PhotoPath"] = files.Length > 0 ? files[0] : null;

                        // Chuyển Gender (bit) → Text
                        if (row["Gender"] == DBNull.Value || !(row["Gender"] is bool genderBool))
                            row["GenderText"] = "Unknown";
                        else
                            row["GenderText"] = genderBool ? "Male" : "Female";
                    }

                    dgvView.DataSource = dt;

                    // Header + Format
                    dgvView.Columns["EmployeeID"].HeaderText = "ID";
                    dgvView.Columns["FirstName"].HeaderText = "First Name";
                    dgvView.Columns["LastName"].HeaderText = "Last Name";
                    dgvView.Columns["GenderText"].HeaderText = "Gender";
                    dgvView.Columns["BirthDate"].HeaderText = "Birth Date";
                    dgvView.Columns["Address"].HeaderText = "Address";
                    dgvView.Columns["Phone"].HeaderText = "Phone";
                    dgvView.Columns["BirthDate"].DefaultCellStyle.Format = "dd/MM/yyyy";

                    // Ẩn cột gốc
                    dgvView.Columns["Gender"].Visible = false;
                    dgvView.Columns["PhotoPath"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Title = "Select Employee Photo";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picEmployee.Image = Image.FromFile(ofd.FileName);
                    picEmployee.Tag = ofd.FileName;
                }
            }
        }

        private void SavePhoto(string employeeId)
        {
            if (picEmployee.Image == null || picEmployee.Tag == null) return;
            string source = picEmployee.Tag.ToString();
            if (!File.Exists(source)) return;
            string ext = Path.GetExtension(source);
            string target = Path.Combine(photoFolder, employeeId + ext);
            try
            {
                if (File.Exists(target)) File.Delete(target);
                File.Copy(source, target);
            }
            catch { }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please fill in ID, First Name and Last Name!", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!rbMale.Checked && !rbFemale.Checked)
            {
                MessageBox.Show("Please select gender!", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!string.IsNullOrWhiteSpace(txtPhone.Text) &&
                !Regex.IsMatch(txtPhone.Text.Trim(), @"^\d{9,11}$"))
            {
                MessageBox.Show("Phone number must be 9-11 digits!", "Invalid Format",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand check = new SqlCommand("SELECT COUNT(*) FROM Employee WHERE EmployeeID = @id", conn))
                    {
                        check.Parameters.AddWithValue("@id", txtID.Text.Trim());
                        if ((int)check.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Employee ID already exists!", "Duplicate ID",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string sql = @"INSERT INTO Employee (EmployeeID, FirstName, LastName, Gender, BirthDate, Address, Phone)
                                   VALUES (@id, @fn, @ln, @gender, @birth, @addr, @phone)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtID.Text.Trim());
                        cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@gender", rbMale.Checked);
                        cmd.Parameters.AddWithValue("@birth", dtpNgaySinh.Value.Date);
                        cmd.Parameters.AddWithValue("@addr", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                    SavePhoto(txtID.Text.Trim());
                }
                MessageBox.Show("Employee added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Please select an employee to edit!", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"UPDATE Employee SET FirstName=@fn, LastName=@ln, Gender=@gender,
                                  BirthDate=@birth, Address=@addr, Phone=@phone
                                  WHERE EmployeeID=@id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtID.Text.Trim());
                        cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@gender", rbMale.Checked);
                        cmd.Parameters.AddWithValue("@birth", dtpNgaySinh.Value.Date);
                        cmd.Parameters.AddWithValue("@addr", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                    SavePhoto(txtID.Text.Trim());
                }
                MessageBox.Show("Employee updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Edit error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text)) return;
            if (MessageBox.Show("Delete this employee?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection c = new SqlConnection(connectionString))
                    {
                        c.Open();
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Employee WHERE EmployeeID=@id", c))
                        {
                            cmd.Parameters.AddWithValue("@id", txtID.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                    }
                    string[] files = Directory.GetFiles(photoFolder, txtID.Text.Trim() + ".*");
                    foreach (string f in files) try { File.Delete(f); } catch { }
                    MessageBox.Show("Employee deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Delete error: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvView.Rows.Count - 1) return;

            var row = dgvView.Rows[e.RowIndex];
            txtID.Text = row.Cells["EmployeeID"].Value?.ToString() ?? "";
            txtFirstName.Text = row.Cells["FirstName"].Value?.ToString() ?? "";
            txtLastName.Text = row.Cells["LastName"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
            txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";

            // Gender
            string genderText = row.Cells["GenderText"].Value?.ToString() ?? "Female";
            rbMale.Checked = genderText == "Male";
            rbFemale.Checked = genderText == "Female";

            // BirthDate
            if (row.Cells["BirthDate"].Value != DBNull.Value && DateTime.TryParse(row.Cells["BirthDate"].Value.ToString(), out DateTime birth))
                dtpNgaySinh.Value = birth;

            // Photo
            string id = txtID.Text.Trim();
            string[] files = Directory.GetFiles(photoFolder, id + ".*");
            if (files.Length > 0)
            {
                picEmployee.Image = Image.FromFile(files[0]);
                picEmployee.Tag = files[0];
            }
            else
            {
                picEmployee.Image = null;
                picEmployee.Tag = null;
            }
        }

        private void dgvView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // Tạo cột ảnh nếu chưa có
            if (dgvView.Columns["PhotoCol"] == null)
            {
                var col = new DataGridViewImageColumn
                {
                    Name = "PhotoCol",
                    HeaderText = "Photo",
                    ImageLayout = DataGridViewImageCellLayout.Zoom,
                    Width = 70
                };
                dgvView.Columns.Insert(0, col);
            }

            foreach (DataGridViewRow r in dgvView.Rows)
            {
                if (r.IsNewRow) continue;
                string id = r.Cells["EmployeeID"].Value?.ToString() ?? "";
                string[] files = Directory.GetFiles(photoFolder, id + ".*");
                try
                {
                    r.Cells["PhotoCol"].Value = files.Length > 0
                        ? Image.FromFile(files[0])
                        : SystemIcons.Shield.ToBitmap();
                }
                catch
                {
                    r.Cells["PhotoCol"].Value = SystemIcons.Shield.ToBitmap();
                }
                r.Height = 75;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgvView.DataSource is DataTable dt)
            {
                string kw = txtSearch.Text.Trim();
                dt.DefaultView.RowFilter = string.IsNullOrEmpty(kw)
                    ? ""
                    : $"EmployeeID LIKE '%{kw}%' OR FirstName LIKE '%{kw}%' OR LastName LIKE '%{kw}%'";
            }
        }

        private void ClearInputs()
        {
            txtID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            rbMale.Checked = true;
            dtpNgaySinh.Value = DateTime.Today;
            picEmployee.Image = null;
            picEmployee.Tag = null;
            txtID.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e) => this.Close();
    }
}