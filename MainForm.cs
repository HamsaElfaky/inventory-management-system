using System;
using System.Windows.Forms;

namespace EcommerceInventoryApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Empty - we don't need this anymore
        }

        private void btnCustomers_Click_1(object sender, EventArgs e)
        {
            Form1 customersForm = new Form1();
            customersForm.ShowDialog();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Products form - Coming soon!", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Orders form - Coming soon!", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Suppliers form - Coming soon!", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnWarehouses_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Warehouses form - Coming soon!", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Users form - Coming soon!", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    
    }
}
