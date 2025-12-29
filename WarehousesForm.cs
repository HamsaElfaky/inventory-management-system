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
    public partial class WarehousesForm : Form
    {
        // ❌ DELETED connectionString

        public WarehousesForm()
        {
            InitializeComponent();
        }

        private void WarehousesForm_Load(object sender, EventArgs e)
        {
            LoadWarehouses();
            ConfigureDataGridView();
        }

        private void ConfigureDataGridView()
        {
            dgvWarehouses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWarehouses.MultiSelect = false;
            dgvWarehouses.ReadOnly = true;
            dgvWarehouses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadWarehouses(string searchTerm = "")
        {
            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = @"SELECT WarehouseID, Name, Location, Capacity, ContactNum 
                                    FROM Warehouse 
                                    WHERE Name LIKE @search OR Location LIKE @search
                                    ORDER BY Name";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + searchTerm + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvWarehouses.DataSource = dt;

                    // Rename column headers
                    if (dgvWarehouses.Columns["WarehouseID"] != null)
                        dgvWarehouses.Columns["WarehouseID"].HeaderText = "ID";
                    if (dgvWarehouses.Columns["Name"] != null)
                        dgvWarehouses.Columns["Name"].HeaderText = "Warehouse Name";
                    if (dgvWarehouses.Columns["ContactNum"] != null)
                        dgvWarehouses.Columns["ContactNum"].HeaderText = "Contact Number";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading warehouses: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvWarehouses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvWarehouses.Rows[e.RowIndex];
                txtName.Text = row.Cells["Name"].Value?.ToString();
                txtLocation.Text = row.Cells["Location"].Value?.ToString();

                if (row.Cells["Capacity"].Value != null && row.Cells["Capacity"].Value != DBNull.Value)
                    numCapacity.Value = Convert.ToDecimal(row.Cells["Capacity"].Value);
                else
                    numCapacity.Value = 0;

                txtContactNum.Text = row.Cells["ContactNum"].Value?.ToString();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadWarehouses(txtSearch.Text);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadWarehouses();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter warehouse name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Please enter warehouse location.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = @"INSERT INTO Warehouse (Name, Location, Capacity, ContactNum) 
                                    VALUES (@name, @location, @capacity, @contactNum)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@location", txtLocation.Text);
                    cmd.Parameters.AddWithValue("@capacity", numCapacity.Value > 0 ? (object)numCapacity.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@contactNum", txtContactNum.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Warehouse added successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadWarehouses();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding warehouse: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvWarehouses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a warehouse to update.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter warehouse name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Please enter warehouse location.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int warehouseId = Convert.ToInt32(dgvWarehouses.SelectedRows[0].Cells["WarehouseID"].Value);

                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = @"UPDATE Warehouse 
                                    SET Name = @name, Location = @location, 
                                        Capacity = @capacity, ContactNum = @contactNum 
                                    WHERE WarehouseID = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@location", txtLocation.Text);
                    cmd.Parameters.AddWithValue("@capacity", numCapacity.Value > 0 ? (object)numCapacity.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@contactNum", txtContactNum.Text);
                    cmd.Parameters.AddWithValue("@id", warehouseId);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Warehouse updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadWarehouses();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating warehouse: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvWarehouses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a warehouse to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this warehouse? This may affect related inventory and orders.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int warehouseId = Convert.ToInt32(dgvWarehouses.SelectedRows[0].Cells["WarehouseID"].Value);

                    // ✅ CHANGED
                    using (MySqlConnection conn = DbHelper.GetConnection())
                    {
                        // conn.Open(); <-- REMOVED

                        string query = "DELETE FROM Warehouse WHERE WarehouseID = @id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", warehouseId);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Warehouse deleted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadWarehouses();
                        ClearFields();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting warehouse: " + ex.Message, "Error",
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
            txtLocation.Clear();
            numCapacity.Value = 0;
            txtContactNum.Clear();
            dgvWarehouses.ClearSelection();
        }
    }
}
