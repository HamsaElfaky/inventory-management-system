using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace EcommerceInventoryApp
{
    public partial class Form1 : Form
    {
        // ❌ DELETED connectionString

        public Form1()
        {
            InitializeComponent();
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED
                    MessageBox.Show("Connection successful!", "MySQL Test",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection failed:\n" + ex.Message, "MySQL Test",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCustomers()
        {
            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = @"SELECT CustomerID, CustomerName, Emai, Address, Phone, Text
                                     FROM Customer";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        System.Data.DataTable table = new System.Data.DataTable();
                        adapter.Fill(table);
                        dgvCustomers.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load customers:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Customer name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = @"INSERT INTO Customer
                             (CustomerName, Emai, Address, Phone, Text)
                             VALUES (@Name, @Email, @Address, @Phone, @Notes);";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtCustomerName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtCustomerEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@Address", txtCustomerAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@Phone", txtCustomerPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@Notes", txtCustomerNotes.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Customer added successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear inputs
                txtCustomerName.Clear();
                txtCustomerEmail.Clear();
                txtCustomerPhone.Clear();
                txtCustomerAddress.Clear();
                txtCustomerNotes.Clear();

                // Refresh grid
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add customer:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchCustomers(string searchText)
        {
            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = @"SELECT CustomerID, CustomerName, Emai, Address, Phone, Text
                            FROM Customer
                            WHERE CustomerName LIKE @Search
                               OR Phone LIKE @Search";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Search", "%" + searchText + "%");

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            System.Data.DataTable table = new System.Data.DataTable();
                            adapter.Fill(table);
                            dgvCustomers.DataSource = table;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void txtCustomerName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDeleteCustomer_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null)
            {
                MessageBox.Show("Select a customer to delete.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int customerId = Convert.ToInt32(
                dgvCustomers.CurrentRow.Cells["CustomerID"].Value);

            DialogResult dr = MessageBox.Show(
                "Are you sure you want to delete this customer?",
                "Confirm delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (dr != DialogResult.Yes) return;

            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = @"DELETE FROM Customer
                             WHERE CustomerID = @Id;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", customerId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Customer deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadCustomers();   // reload grid
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // ignore header row

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];

            txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString();
            txtCustomerEmail.Text = row.Cells["Emai"].Value?.ToString();
            txtCustomerAddress.Text = row.Cells["Address"].Value?.ToString();
            txtCustomerPhone.Text = row.Cells["Phone"].Value?.ToString();
            txtCustomerNotes.Text = row.Cells["Text"].Value?.ToString();
        }

        private void btnUpdateCustomer_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null)
            {
                MessageBox.Show("Select a customer to update.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int customerId = Convert.ToInt32(
                dgvCustomers.CurrentRow.Cells["CustomerID"].Value);

            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Customer name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = @"UPDATE Customer
                             SET CustomerName = @Name,
                                 Emai          = @Email,
                                 Address       = @Address,
                                 Phone         = @Phone,
                                 Text          = @Notes
                             WHERE CustomerID = @Id;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtCustomerName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtCustomerEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@Address", txtCustomerAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@Phone", txtCustomerPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@Notes", txtCustomerNotes.Text.Trim());
                        cmd.Parameters.AddWithValue("@Id", customerId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Customer updated.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadCustomers();   // reload grid
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null)
            {
                MessageBox.Show("Please select a customer to view.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvCustomers.CurrentRow;

            string details = $@"Customer Details
====================

ID: {row.Cells["CustomerID"].Value}
Name: {row.Cells["CustomerName"].Value}
Email: {row.Cells["Emai"].Value}
Phone: {row.Cells["Phone"].Value}
Address: {row.Cells["Address"].Value}

Notes:
{row.Cells["Text"].Value}";

            MessageBox.Show(details, "Customer Details",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                // If search box is empty, show all customers
                LoadCustomers();
            }
            else
            {
                // Filter customers as user types
                SearchCustomers(searchText);
            }
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadCustomers();
        }

    }
}
