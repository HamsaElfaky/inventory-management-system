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
    public partial class ProductsForm : Form
    {
        // ❌ DELETED connectionString

        public ProductsForm()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            // Empty - not needed
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadSuppliers();
            LoadProducts();
            chkIsActive.Checked = true;
        }

        private void LoadCategories()
        {
            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = "SELECT CategoryID, Name FROM Category ORDER BY Name";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        cmbCategory.DataSource = table;
                        cmbCategory.DisplayMember = "Name";
                        cmbCategory.ValueMember = "CategoryID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load categories:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = "SELECT SupplierID, Name FROM Supplier ORDER BY Name";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        cmbSupplier.DataSource = table;
                        cmbSupplier.DisplayMember = "Name";
                        cmbSupplier.ValueMember = "SupplierID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load suppliers:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = @"SELECT P.ProductID, P.Name AS ProductName, P.Description, 
                                    P.SKU, P.Price, P.IsActive,
                                    C.Name AS CategoryName, S.Name AS SupplierName
                                    FROM Product AS P
                                    INNER JOIN Category AS C ON P.CategoryID = C.CategoryID
                                    INNER JOIN Supplier AS S ON P.SupplierID = S.SupplierID
                                    ORDER BY P.Name";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dgvProducts.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load products:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Product name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSKU.Text))
            {
                MessageBox.Show("SKU is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = @"INSERT INTO Product
                                    (Name, Description, SKU, Price, IsActive, CategoryID, SupplierID)
                                    VALUES (@Name, @Description, @SKU, @Price, @IsActive, @CategoryID, @SupplierID)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@SKU", txtSKU.Text.Trim());
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@CategoryID", cmbCategory.SelectedValue);
                        cmd.Parameters.AddWithValue("@SupplierID", cmbSupplier.SelectedValue);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product added successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputs();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add product:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Select a product to update.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int productId = Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductID"].Value);

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Product name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = @"UPDATE Product
                                    SET Name = @Name,
                                        Description = @Description,
                                        SKU = @SKU,
                                        Price = @Price,
                                        IsActive = @IsActive,
                                        CategoryID = @CategoryID,
                                        SupplierID = @SupplierID
                                    WHERE ProductID = @ProductID";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@SKU", txtSKU.Text.Trim());
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@CategoryID", cmbCategory.SelectedValue);
                        cmd.Parameters.AddWithValue("@SupplierID", cmbSupplier.SelectedValue);
                        cmd.Parameters.AddWithValue("@ProductID", productId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update product:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Select a product to delete.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int productId = Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductID"].Value);

            DialogResult dr = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (dr != DialogResult.Yes) return;

            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = "DELETE FROM Product WHERE ProductID = @ProductID";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete product:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Please select a product to view.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvProducts.CurrentRow;

            string details = $@"Product Details
====================

ID: {row.Cells["ProductID"].Value}
Name: {row.Cells["ProductName"].Value}
SKU: {row.Cells["SKU"].Value}
Price: ${row.Cells["Price"].Value}
Category: {row.Cells["CategoryName"].Value}
Supplier: {row.Cells["SupplierName"].Value}
Active: {(Convert.ToBoolean(row.Cells["IsActive"].Value) ? "Yes" : "No")}

Description:
{row.Cells["Description"].Value}";

            MessageBox.Show(details, "Product Details",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadProducts();
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

            txtProductName.Text = row.Cells["ProductName"].Value?.ToString();
            txtDescription.Text = row.Cells["Description"].Value?.ToString();
            txtSKU.Text = row.Cells["SKU"].Value?.ToString();
            txtPrice.Text = row.Cells["Price"].Value?.ToString();
            chkIsActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);

            string categoryName = row.Cells["CategoryName"].Value?.ToString();
            cmbCategory.Text = categoryName;

            string supplierName = row.Cells["SupplierName"].Value?.ToString();
            cmbSupplier.Text = supplierName;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadProducts();
            }
            else
            {
                SearchProducts(searchText);
            }
        }

        private void SearchProducts(string searchText)
        {
            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = @"SELECT P.ProductID, P.Name AS ProductName, P.Description, 
                                    P.SKU, P.Price, P.IsActive,
                                    C.Name AS CategoryName, S.Name AS SupplierName
                                    FROM Product AS P
                                    INNER JOIN Category AS C ON P.CategoryID = C.CategoryID
                                    INNER JOIN Supplier AS S ON P.SupplierID = S.SupplierID
                                    WHERE P.Name LIKE @Search
                                       OR P.SKU LIKE @Search
                                       OR C.Name LIKE @Search
                                       OR S.Name LIKE @Search";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Search", "%" + searchText + "%");

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            dgvProducts.DataSource = table;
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

        private void ClearInputs()
        {
            txtProductName.Clear();
            txtDescription.Clear();
            txtSKU.Clear();
            txtPrice.Clear();
            chkIsActive.Checked = true;
            cmbCategory.SelectedIndex = -1;
            cmbSupplier.SelectedIndex = -1;
        }
    }
}
