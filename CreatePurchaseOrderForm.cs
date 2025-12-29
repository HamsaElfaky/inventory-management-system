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
    public partial class CreatePurchaseOrderForm : Form
    {
        // ❌ DELETED connectionString
        private DataTable orderItemsTable;
        private decimal totalAmount = 0;

        public CreatePurchaseOrderForm()
        {
            InitializeComponent();
            InitializeOrderItemsTable();
        }

        private void InitializeOrderItemsTable()
        {
            // Create DataTable for order items
            orderItemsTable = new DataTable();
            orderItemsTable.Columns.Add("ProductID", typeof(int));
            orderItemsTable.Columns.Add("ProductName", typeof(string));
            orderItemsTable.Columns.Add("Quantity", typeof(int));
            orderItemsTable.Columns.Add("UnitPrice", typeof(decimal));
            orderItemsTable.Columns.Add("Subtotal", typeof(decimal));

            dgvOrderItems.DataSource = orderItemsTable;
            dgvOrderItems.Columns["ProductID"].Visible = false; // Hide ProductID column
        }

        private void CreatePurchaseOrderForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
            LoadWarehouses();
            LoadProducts();
            ConfigureDataGridView();
        }

        private void ConfigureDataGridView()
        {
            dgvOrderItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderItems.ReadOnly = true;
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
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbSupplier.DataSource = dt;
                    cmbSupplier.DisplayMember = "Name";
                    cmbSupplier.ValueMember = "SupplierID";
                    cmbSupplier.SelectedIndex = -1; // No selection by default
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading suppliers: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadWarehouses()
        {
            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    string query = "SELECT WarehouseID, Name FROM Warehouse ORDER BY Name";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbWarehouse.DataSource = dt;
                    cmbWarehouse.DisplayMember = "Name";
                    cmbWarehouse.ValueMember = "WarehouseID";
                    cmbWarehouse.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading warehouses: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                    string query = "SELECT ProductID, Name, Price FROM Product ORDER BY Name";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cmbProduct.DataSource = dt;
                    cmbProduct.DisplayMember = "Name";
                    cmbProduct.ValueMember = "ProductID";
                    cmbProduct.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex != -1)
            {
                DataRowView row = (DataRowView)cmbProduct.SelectedItem;
                txtPrice.Text = row["Price"].ToString();
            }
            else
            {
                txtPrice.Clear();
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a product.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView productRow = (DataRowView)cmbProduct.SelectedItem;
            int productId = Convert.ToInt32(productRow["ProductID"]);
            string productName = productRow["Name"].ToString();
            int quantity = Convert.ToInt32(numQuantity.Value);
            decimal unitPrice = Convert.ToDecimal(productRow["Price"]);
            decimal subtotal = quantity * unitPrice;

            // Check if product already exists in the order
            bool productExists = false;
            foreach (DataRow row in orderItemsTable.Rows)
            {
                if (Convert.ToInt32(row["ProductID"]) == productId)
                {
                    // Update quantity
                    row["Quantity"] = Convert.ToInt32(row["Quantity"]) + quantity;
                    row["Subtotal"] = Convert.ToInt32(row["Quantity"]) * Convert.ToDecimal(row["UnitPrice"]);
                    productExists = true;
                    break;
                }
            }

            if (!productExists)
            {
                // Add new row
                orderItemsTable.Rows.Add(productId, productName, quantity, unitPrice, subtotal);
            }

            UpdateTotal();
            cmbProduct.SelectedIndex = -1;
            numQuantity.Value = 1;
        }

        private void UpdateTotal()
        {
            totalAmount = 0;
            foreach (DataRow row in orderItemsTable.Rows)
            {
                totalAmount += Convert.ToDecimal(row["Subtotal"]);
            }
            lblTotal.Text = "Total: $" + totalAmount.ToString("N2");
        }

        private void btnSaveOrder_Click(object sender, EventArgs e)
        {
            // Validation
            if (cmbSupplier.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a supplier.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbWarehouse.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a warehouse.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (orderItemsTable.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one product to the order.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // ✅ CHANGED
                using (MySqlConnection conn = DbHelper.GetConnection())
                {
                    // conn.Open(); <-- REMOVED

                    MySqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // Insert into Orderrr table
                        string orderQuery = @"INSERT INTO Orderrr 
                            (OrderType, SupplierID, WarehouseID, Status, TotalAmount, OrderDate, UserID) 
                            VALUES 
                            ('Purchase', @supplierId, @warehouseId, 'Pending', @totalAmount, @orderDate, 1)";

                        MySqlCommand orderCmd = new MySqlCommand(orderQuery, conn, transaction);
                        orderCmd.Parameters.AddWithValue("@supplierId", cmbSupplier.SelectedValue);
                        orderCmd.Parameters.AddWithValue("@warehouseId", cmbWarehouse.SelectedValue);
                        orderCmd.Parameters.AddWithValue("@totalAmount", totalAmount);
                        orderCmd.Parameters.AddWithValue("@orderDate", DateTime.Now);
                        orderCmd.ExecuteNonQuery();

                        // Get the last inserted OrderID
                        long orderId = orderCmd.LastInsertedId;

                        // Insert order items
                        foreach (DataRow row in orderItemsTable.Rows)
                        {
                            decimal lineTotal = Convert.ToDecimal(row["Subtotal"]);

                            string itemQuery = @"INSERT INTO OrderItem 
                                (OrderID, ProductID, Quantity, LineTotal) 
                                VALUES 
                                (@orderId, @productId, @quantity, @lineTotal)";

                            MySqlCommand itemCmd = new MySqlCommand(itemQuery, conn, transaction);
                            itemCmd.Parameters.AddWithValue("@orderId", orderId);
                            itemCmd.Parameters.AddWithValue("@productId", row["ProductID"]);
                            itemCmd.Parameters.AddWithValue("@quantity", row["Quantity"]);
                            itemCmd.Parameters.AddWithValue("@lineTotal", lineTotal);
                            itemCmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving order: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
