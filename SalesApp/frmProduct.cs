using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalesApp
{
    public partial class frmProduct : Form
    {
        private readonly string connectionString =
    "Data Source=LAPTOP-NH2SO5JQ\\MASTERMOS;Initial Catalog=StationeryManagement;Integrated Security=True;TrustServerCertificate=True;";
        private DataTable cart;
        private bool isLoading = false;
        private bool isUpdating = false;
        private bool isAdding = false;

        public frmProduct()
        {
            InitializeComponent();
        }

        //=========================================================
        // FORM LOAD
        //=========================================================
        private async void frmProduct_Load(object sender, EventArgs e)
        {
            isLoading = true;

            cart = new DataTable();
            cart.Columns.Add("ProductID", typeof(string));
            cart.Columns.Add("ProductName", typeof(string));
            cart.Columns.Add("UnitPrice", typeof(decimal));    // UnitPrice in cart
            cart.Columns.Add("Quantity", typeof(int));
            cart.Columns.Add("IntoMoney", typeof(decimal));

            dgvCart.DataSource = cart;
            dgvCart.AutoGenerateColumns = true;
            FormatGrid();

            dtpSaleDate.Value = DateTime.Today;

            cboSearchInvoice.SelectedIndexChanged += cboSearchInvoice_SelectedIndexChanged;
            cboCustomerID.SelectedIndexChanged += cboCustomerID_SelectedIndexChanged;
            cboEmployeeID.SelectedIndexChanged += cboEmployeeID_SelectedIndexChanged;
            cboProductID.SelectedIndexChanged += cboProductID_SelectedIndexChanged;
            txtQuantity.TextChanged += txtQuantity_TextChanged;

            await LoadAllDataAsync();

            AutoSelectDefault();
            AutoCallHandlers();
            isLoading = false;
        }

        private void AutoSelectDefault()
        {
            if (cboCustomerID.Items.Count > 0) cboCustomerID.SelectedIndex = 0;
            if (cboEmployeeID.Items.Count > 0) cboEmployeeID.SelectedIndex = 0;
            if (cboProductID.Items.Count > 0) cboProductID.SelectedIndex = 0;
        }

        private void AutoCallHandlers()
        {
            cboCustomerID_SelectedIndexChanged(null, null);
            cboEmployeeID_SelectedIndexChanged(null, null);
            cboProductID_SelectedIndexChanged(null, null);
        }

        //=========================================================
        // GRID FORMAT
        //=========================================================
        private void FormatGrid()
        {
            if (dgvCart.Columns["ProductID"] != null) dgvCart.Columns["ProductID"].HeaderText = "Product ID";
            if (dgvCart.Columns["ProductName"] != null) dgvCart.Columns["ProductName"].HeaderText = "Product Name";
            if (dgvCart.Columns["UnitPrice"] != null)
            {
                dgvCart.Columns["UnitPrice"].HeaderText = "Unit Price";
                dgvCart.Columns["UnitPrice"].DefaultCellStyle.Format = "N0";
            }
            if (dgvCart.Columns["Quantity"] != null) dgvCart.Columns["Quantity"].HeaderText = "Qty";
            if (dgvCart.Columns["IntoMoney"] != null)
            {
                dgvCart.Columns["IntoMoney"].HeaderText = "Amount";
                dgvCart.Columns["IntoMoney"].DefaultCellStyle.Format = "N0";
            }
        }

        //=========================================================
        // LOAD DATA
        //=========================================================
        private async Task LoadAllDataAsync()
        {
            await LoadComboBox(cboCustomerID, "SELECT CustomerID FROM Customer");
            await LoadComboBox(cboEmployeeID, "SELECT EmployeeID FROM Employee");
            await LoadComboBox(cboProductID, "SELECT ProductID FROM Product");
            await LoadInvoiceListAsync();
        }

        private async Task LoadComboBox(ComboBox cbo, string sql)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                await Task.Run(() => da.Fill(dt));

                cbo.DataSource = dt;
                cbo.DisplayMember = dt.Columns[0].ColumnName;
                cbo.ValueMember = dt.Columns[0].ColumnName;
            }
        }

        private async Task LoadInvoiceListAsync()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT InvoiceID FROM Invoice ORDER BY InvoiceID DESC", conn);

                await Task.Run(() => da.Fill(dt));

                cboSearchInvoice.DataSource = dt;
                cboSearchInvoice.DisplayMember = "InvoiceID";
                cboSearchInvoice.ValueMember = "InvoiceID";
            }
        }

        //=========================================================
        // COMBOBOX Customer
        //=========================================================
        private void cboCustomerID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading || cboCustomerID.SelectedIndex < 0) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT FullName, Address, Phone FROM Customer WHERE CustomerID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", cboCustomerID.SelectedValue);
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                txtCustomerName.Text = rd["FullName"]?.ToString() ?? "";
                                txtAddress.Text = rd["Address"]?.ToString() ?? "";
                                txtPhone.Text = rd["Phone"]?.ToString() ?? "";
                            }
                            else
                            {
                                txtCustomerName.Text = "";
                                txtAddress.Text = "";
                                txtPhone.Text = "";
                            }
                        }
                    }
                }
            }
            catch { }
        }

        //=========================================================
        // COMBOBOX Employee
        //=========================================================
        private void cboEmployeeID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading || cboEmployeeID.SelectedIndex < 0) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT FullName FROM Employee WHERE EmployeeID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", cboEmployeeID.SelectedValue);
                        var val = cmd.ExecuteScalar();
                        txtEmployeeName.Text = val?.ToString() ?? "";
                    }
                }
            }
            catch { }
        }

        //=========================================================
        // COMBOBOX Product
        //=========================================================
        private void cboProductID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading || cboProductID.SelectedIndex < 0) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT ProductName, UnitPrice FROM Product WHERE ProductID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", cboProductID.SelectedValue);
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                txtProductName.Text = rd["ProductName"]?.ToString() ?? "";

                                if (decimal.TryParse(rd["UnitPrice"]?.ToString(), out decimal u))
                                    txtUnitPrice.Text = u.ToString("N0");
                                else
                                    txtUnitPrice.Text = "0";

                                isUpdating = true;
                                txtQuantity.Text = "";
                                txtIntoMoney.Text = "0";
                                isUpdating = false;
                            }
                            else
                            {
                                txtProductName.Text = "";
                                txtUnitPrice.Text = "0";
                            }
                        }
                    }
                }
            }
            catch { }
        }

        //=========================================================
        // CALC MONEY
        //=========================================================
        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            if (isUpdating || isLoading) return;

            if (string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                txtIntoMoney.Text = "0";
                return;
            }

            if (!decimal.TryParse(txtUnitPrice.Text.Replace(",", ""), out decimal price))
            {
                txtIntoMoney.Text = "0";
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                txtIntoMoney.Text = "0";
                return;
            }

            txtIntoMoney.Text = (price * qty).ToString("N0");
        }

        //=========================================================
        // ADD PRODUCT
        //=========================================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (isAdding) return;
            isAdding = true;

            try
            {
                if (cboProductID.SelectedIndex < 0)
                {
                    MessageBox.Show("Please select a product!", "Missing data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
                {
                    MessageBox.Show("Quantity must be greater than 0!", "Invalid quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantity.Focus();
                    return;
                }

                if (!decimal.TryParse(txtUnitPrice.Text.Replace(",", ""), out decimal price))
                {
                    MessageBox.Show("Invalid unit price!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string id = cboProductID.SelectedValue.ToString();
                string name = txtProductName.Text;
                decimal amount = price * qty;

                var exist = cart.Select($"ProductID = '{id.Replace("'", "''")}'");
                if (exist.Length > 0)
                {
                    exist[0]["Quantity"] = (int)exist[0]["Quantity"] + qty;
                    exist[0]["IntoMoney"] = (decimal)exist[0]["IntoMoney"] + amount;
                }
                else
                {
                    cart.Rows.Add(id, name, price, qty, amount);
                }

                isUpdating = true;
                txtQuantity.Text = "";
                txtIntoMoney.Text = "0";
                isUpdating = false;

                dgvCart.Refresh();
            }
            finally
            {
                isAdding = false;
            }
        }

        //=========================================================
        // EDIT PRODUCT
        //=========================================================
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null)
            {
                MessageBox.Show("Please select a row!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Invalid quantity!", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return;
            }

            int i = dgvCart.CurrentRow.Index;
            decimal price = (decimal)cart.Rows[i]["UnitPrice"];

            cart.Rows[i]["Quantity"] = qty;
            cart.Rows[i]["IntoMoney"] = price * qty;

            isUpdating = true;
            txtQuantity.Text = "";
            txtIntoMoney.Text = "0";
            isUpdating = false;

            MessageBox.Show("Quantity updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //=========================================================
        // DELETE PRODUCT
        //=========================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null)
            {
                MessageBox.Show("Please select a row!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            cart.Rows.RemoveAt(dgvCart.CurrentRow.Index);

            isUpdating = true;
            txtQuantity.Text = "";
            txtIntoMoney.Text = "0";
            isUpdating = false;
        }

        //=========================================================
        // PRINT / SAVE INVOICE
        //=========================================================
        private async void btnPrint_Click(object sender, EventArgs e)
        {
            if (cart.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (cboCustomerID.SelectedIndex < 0 || cboEmployeeID.SelectedIndex < 0)
            {
                MessageBox.Show("Please select customer and employee!", "Missing data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int insertedId = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand cmd = new SqlCommand(
                                "INSERT INTO Invoice (CustomerID, EmployeeID, CreatedDate) VALUES (@c,@e,@d); SELECT CAST(SCOPE_IDENTITY() AS int);",
                                conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@c", cboCustomerID.SelectedValue);
                                cmd.Parameters.AddWithValue("@e", cboEmployeeID.SelectedValue);
                                cmd.Parameters.AddWithValue("@d", dtpSaleDate.Value);

                                insertedId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            foreach (DataRow r in cart.Rows)
                            {
                                // Insert includes UnitPriceAtSale (take from cart UnitPrice)
                                using (SqlCommand cmd2 = new SqlCommand(
                                    "INSERT INTO InvoiceDetail (InvoiceID, ProductID, Quantity, UnitPriceAtSale) " +
                                    "VALUES (@id, @p, @q, @u)", conn, tran))
                                {
                                    cmd2.Parameters.AddWithValue("@id", insertedId);
                                    cmd2.Parameters.AddWithValue("@p", r["ProductID"]);
                                    cmd2.Parameters.AddWithValue("@q", r["Quantity"]);
                                    cmd2.Parameters.AddWithValue("@u", r["UnitPrice"]);

                                    cmd2.ExecuteNonQuery();
                                }
                            }

                            tran.Commit();
                            MessageBox.Show($"Invoice saved successfully! Invoice ID: {insertedId}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            await LoadInvoiceListAsync();
                            PrintBill(insertedId);
                            ResetForm();
                        }
                        catch (Exception ex)
                        {
                            try { tran.Rollback(); } catch { }
                            MessageBox.Show("Error saving invoice: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //=========================================================
        // PRINT BILL (DISPLAY)
        //=========================================================
        private void PrintBill(int id)
        {
            decimal total = 0;
            foreach (DataRow r in cart.Rows)
                total += (decimal)r["IntoMoney"];

            string bill = "════════════════════════════════\n";
            bill += "           SALES INVOICE\n";
            bill += "════════════════════════════════\n";
            bill += $"Invoice ID: {id}\n";
            bill += $"Date: {dtpSaleDate.Value:dd/MM/yyyy}\n";
            bill += $"Employee: {txtEmployeeName.Text}\n";
            bill += $"Customer: {txtCustomerName.Text} - {txtPhone.Text}\n";
            bill += $"Address: {txtAddress.Text}\n\n";

            foreach (DataRow r in cart.Rows)
            {
                bill += $"{r["ProductName"],-30} {r["Quantity"],3} x {((decimal)r["UnitPrice"]):N0} = {((decimal)r["IntoMoney"]):N0}\n";
            }

            bill += "────────────────────────────────\n";
            bill += $"Total: {total:N0} VND\n";
            bill += "THANK YOU FOR YOUR PURCHASE!\n";

            MessageBox.Show(bill, "INVOICE", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //=========================================================
        // RESET FORM
        //=========================================================
        private void ResetForm()
        {
            cart.Clear();

            txtInvoiceID.Text = "";
            txtCustomerName.Text = "";
            txtEmployeeName.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
            txtProductName.Text = "";
            txtUnitPrice.Text = "";
            txtQuantity.Text = "";
            txtIntoMoney.Text = "0";

            cboCustomerID.SelectedIndex = (cboCustomerID.Items.Count > 0) ? 0 : -1;
            cboEmployeeID.SelectedIndex = (cboEmployeeID.Items.Count > 0) ? 0 : -1;
            cboProductID.SelectedIndex = (cboProductID.Items.Count > 0) ? 0 : -1;

            dgvCart.DataSource = cart;
            FormatGrid();
        }

        //=========================================================
        // LOAD INVOICE
        //=========================================================
        private void cboSearchInvoice_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading || cboSearchInvoice.SelectedIndex < 0) return;

            if (int.TryParse(cboSearchInvoice.SelectedValue?.ToString(), out int id))
            {
                LoadInvoice(id);
            }
        }

        private void LoadInvoice(int id)
        {
            isLoading = true;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT i.InvoiceID, i.CreatedDate,
                               c.CustomerID, c.FullName AS CusName, c.Address, c.Phone,
                               e.EmployeeID, e.FullName AS EmpName
                        FROM Invoice i
                        JOIN Customer c ON c.CustomerID = i.CustomerID
                        JOIN Employee e ON e.EmployeeID = i.EmployeeID
                        WHERE i.InvoiceID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                txtInvoiceID.Text = rd["InvoiceID"]?.ToString() ?? "";
                                dtpSaleDate.Value = Convert.ToDateTime(rd["CreatedDate"]);

                                cboCustomerID.SelectedValue = rd["CustomerID"];
                                cboEmployeeID.SelectedValue = rd["EmployeeID"];

                                txtCustomerName.Text = rd["CusName"]?.ToString() ?? "";
                                txtAddress.Text = rd["Address"]?.ToString() ?? "";
                                txtPhone.Text = rd["Phone"]?.ToString() ?? "";
                                txtEmployeeName.Text = rd["EmpName"]?.ToString() ?? "";
                            }
                        }
                    }

                    // Read the saved UnitPriceAtSale from InvoiceDetail (use it as UnitPrice in cart)
                    using (SqlDataAdapter da = new SqlDataAdapter(@"
                        SELECT d.ProductID, p.ProductName, 
                               d.UnitPriceAtSale AS UnitPrice, 
                               d.Quantity,
                               (d.UnitPriceAtSale * d.Quantity) AS IntoMoney
                        FROM InvoiceDetail d
                        JOIN Product p ON p.ProductID = d.ProductID
                        WHERE d.InvoiceID = @id", conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@id", id);
                        cart.Clear();
                        da.Fill(cart);
                        dgvCart.DataSource = cart;
                        FormatGrid();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading invoice: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            isLoading = false;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
