using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SalesApp
{
    public partial class frmLogin : Form
    {
        // ⚙️ Connection string — lưu ý dấu "\\" và tên database
        private readonly string connectionString =
       "Data Source=LAPTOP-NH2SO5JQ\\MASTERMOS;Initial Catalog=StationeryManagement;Integrated Security=True;TrustServerCertificate=True;";
        public frmLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            // 🧩 Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both Username and Password.",
                                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 🧭 Kiểm tra username có tồn tại không
                    string checkUserQuery = "SELECT COUNT(*) FROM Account WHERE Username = @user";
                    using (SqlCommand checkUserCmd = new SqlCommand(checkUserQuery, conn))
                    {
                        checkUserCmd.Parameters.AddWithValue("@user", username);
                        int userExists = (int)checkUserCmd.ExecuteScalar();

                        if (userExists == 0)
                        {
                            MessageBox.Show("Username not found!",
                                            "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // ✅ Kiểm tra username + password hợp lệ
                    string loginQuery = @"
                        SELECT a.Username, e.FirstName, e.LastName, a.RoleName
                        FROM Account a
                        JOIN Employee e ON a.EmployeeID = e.EmployeeID
                        WHERE a.Username = @user AND a.PasswordHash = @pass AND a.IsActive = 1";

                    using (SqlCommand cmd = new SqlCommand(loginQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string fullName = reader["FirstName"].ToString() + " " + reader["LastName"].ToString();
                                string role = reader["RoleName"].ToString();

                                MessageBox.Show($"Welcome {fullName} ({role})!",
                                                "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // 👉 Mở giao diện chính
                                MainForm main = new MainForm();
                                main.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Incorrect password!",
                                                "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}",
                                "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
         
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close(); // Đóng form login
        }
    }
}
