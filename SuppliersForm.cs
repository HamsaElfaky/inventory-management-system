using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace EcommerceInventoryApp
{
    public partial class SuppliersForm : Form
    {
        // ❌ DELETED connectionString

        public SuppliersForm()
        {
            InitializeComponent();
        }

        private void SuppliersForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
            ConfigureDataGridView();
        }

        private void ConfigureDataGridView()
        {
            dgvSuppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSuppliers.MultiSelect = false;
            dgvSuppliers.ReadOnly = true;
            dgvSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadSuppliers(string searchTerm = "")
        {
            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = @"SELECT SupplierID, Name, Phone, Email, Address, ContactName 
                                    FROM Supplier 
                                    WHERE Name LIKE @search OR Phone LIKE @search OR Email LIKE @search
                                    ORDER BY Name";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + searchTerm + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvSuppliers.DataSource = dt;

                    // Rename column headers
                    if (dgvSuppliers.Columns["SupplierID"] != null)
                        dgvSuppliers.Columns["SupplierID"].HeaderText = "ID";
                    if (dgvSuppliers.Columns["Name"] != null)
                        dgvSuppliers.Columns["Name"].HeaderText = "Supplier Name";
                    if (dgvSuppliers.Columns["ContactName"] != null)
                        dgvSuppliers.Columns["ContactName"].HeaderText = "Contact Person";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading suppliers: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSuppliers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSuppliers.Rows[e.RowIndex];
                txtName.Text = row.Cells["Name"].Value?.ToString();
                txtPhone.Text = row.Cells["Phone"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                txtAddress.Text = row.Cells["Address"].Value?.ToString();
                txtContactName.Text = row.Cells["ContactName"].Value?.ToString();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadSuppliers(txtSearch.Text);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadSuppliers();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter supplier name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = @"INSERT INTO Supplier (Name, Phone, Email, Address, ContactName) 
                                    VALUES (@name, @phone, @email, @address, @contactName)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@contactName", txtContactName.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Supplier added successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSuppliers();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding supplier: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a supplier to update.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter supplier name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int supplierId = Convert.ToInt32(dgvSuppliers.SelectedRows[0].Cells["SupplierID"].Value);

                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = @"UPDATE Supplier 
                                    SET Name = @name, Phone = @phone, Email = @email, 
                                        Address = @address, ContactName = @contactName 
                                    WHERE SupplierID = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@contactName", txtContactName.Text);
                    cmd.Parameters.AddWithValue("@id", supplierId);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Supplier updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSuppliers();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating supplier: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a supplier to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this supplier? This may affect related products and orders.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int supplierId = Convert.ToInt32(dgvSuppliers.SelectedRows[0].Cells["SupplierID"].Value);

                    // ✅ CHANGED
                    using (MySqlConnection conn = DbHelper.GetConnection())
                    {
                        // conn.Open(); <-- REMOVED

                        string query = "DELETE FROM Supplier WHERE SupplierID = @id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", supplierId);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Supplier deleted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSuppliers();
                        ClearFields();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting supplier: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClearFields_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            txtContactName.Clear();
            dgvSuppliers.ClearSelection();
        }
    }
}
