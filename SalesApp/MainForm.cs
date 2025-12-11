using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalesApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
           
         
            frmQLNV frm = new frmQLNV();
            // Ẩn form hiện tại (MainForm)
            this.Hide();

            // Hiển thị frmStaff
            frm.ShowDialog();

            // Khi frmStaff đóng, hiển thị lại MainForm
            this.Show();
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            frmCustomer frm = new frmCustomer();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            FrmProductManagement frm = new FrmProductManagement();
            this.Hide();
            frm.ShowDialog();
            this.Show();

        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            frmProduct frm = new frmProduct();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }

}
