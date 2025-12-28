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
    public partial class OrdersForm : Form
    {
        private string connectionString = "server=127.0.0.1;port=3306;uid=root;pwd=1234;database=ecommerce_inventory;";


        public OrdersForm()
        {
            InitializeComponent();
            LoadOrders();
            ConfigureDataGridViews();
        }

        private void ConfigureDataGridViews()
        {
            // Configure dgvOrders
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.MultiSelect = false;
            dgvOrders.ReadOnly = true;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Configure dgvOrderItems
            dgvOrderItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderItems.MultiSelect = false;
            dgvOrderItems.ReadOnly = true;
            dgvOrderItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadOrders(string searchTerm = "")
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    o.OrderID,
                    o.OrderType,
                    CASE 
                        WHEN o.OrderType = 'Sales' THEN c.CustomerName
                        WHEN o.OrderType = 'Purchase' THEN s.Name
                    END AS CustomerOrSupplier,
                    w.Name AS WarehouseName,
                    o.Status,
                    o.TotalAmount,
                    o.OrderDate,
                    o.PaymentMethod
                FROM Orderrr o
                LEFT JOIN Customer c ON o.CustomerID = c.CustomerID
                LEFT JOIN Supplier s ON o.SupplierID = s.SupplierID
                LEFT JOIN Warehouse w ON o.WarehouseID = w.WarehouseID
                WHERE 
                    o.OrderType LIKE @search OR
                    o.Status LIKE @search OR
                    c.CustomerName LIKE @search OR
                    s.Name LIKE @search
                ORDER BY o.OrderDate DESC";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + searchTerm + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvOrders.DataSource = dt;

                    if (dgvOrders.Columns["OrderID"] != null)
                        dgvOrders.Columns["OrderID"].HeaderText = "Order ID";
                    if (dgvOrders.Columns["OrderType"] != null)
                        dgvOrders.Columns["OrderType"].HeaderText = "Type";
                    if (dgvOrders.Columns["CustomerOrSupplier"] != null)
                        dgvOrders.Columns["CustomerOrSupplier"].HeaderText = "Customer/Supplier";
                    if (dgvOrders.Columns["WarehouseName"] != null)
                        dgvOrders.Columns["WarehouseName"].HeaderText = "Warehouse";
                    if (dgvOrders.Columns["Status"] != null)
                        dgvOrders.Columns["Status"].HeaderText = "Status";
                    if (dgvOrders.Columns["TotalAmount"] != null)
                        dgvOrders.Columns["TotalAmount"].HeaderText = "Total Amount";
                    if (dgvOrders.Columns["OrderDate"] != null)
                        dgvOrders.Columns["OrderDate"].HeaderText = "Date";
                    if (dgvOrders.Columns["PaymentMethod"] != null)
                        dgvOrders.Columns["PaymentMethod"].HeaderText = "Payment Method";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LoadOrderItems(int orderId)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    oi.OrderItemID,
                    p.Name AS ProductName,
                    oi.Quantity,
                    (oi.LineTotal / oi.Quantity) AS UnitPrice,
                    oi.LineTotal AS Subtotal
                FROM OrderItem oi
                INNER JOIN Product p ON oi.ProductID = p.ProductID
                WHERE oi.OrderID = @orderId";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@orderId", orderId);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvOrderItems.DataSource = dt;

                    if (dgvOrderItems.Columns["OrderItemID"] != null)
                        dgvOrderItems.Columns["OrderItemID"].HeaderText = "Item ID";
                    if (dgvOrderItems.Columns["ProductName"] != null)
                        dgvOrderItems.Columns["ProductName"].HeaderText = "Product";
                    if (dgvOrderItems.Columns["Quantity"] != null)
                        dgvOrderItems.Columns["Quantity"].HeaderText = "Qty";
                    if (dgvOrderItems.Columns["UnitPrice"] != null)
                        dgvOrderItems.Columns["UnitPrice"].HeaderText = "Price";
                    if (dgvOrderItems.Columns["Subtotal"] != null)
                        dgvOrderItems.Columns["Subtotal"].HeaderText = "Subtotal";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading order items: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int orderId = Convert.ToInt32(dgvOrders.Rows[e.RowIndex].Cells["OrderID"].Value);
                LoadOrderItems(orderId);
            }
        }

        private void txtSearchOrder_TextChanged(object sender, EventArgs e)
        {
            LoadOrders(txtSearchOrder.Text);
        }

        private void btnClearOrderSearch_Click(object sender, EventArgs e)
        {
            txtSearchOrder.Clear();
            LoadOrders();
        }

        private void btnCreateSalesOrder_Click(object sender, EventArgs e)
        {
            CreateSalesOrderForm createForm = new CreateSalesOrderForm();
            if (createForm.ShowDialog() == DialogResult.OK)
            {
                LoadOrders();
                MessageBox.Show("Sales Order created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCreatePurchaseOrder_Click(object sender, EventArgs e)
        {
            CreatePurchaseOrderForm createForm = new CreatePurchaseOrderForm();
            if (createForm.ShowDialog() == DialogResult.OK)
            {
                LoadOrders();
                MessageBox.Show("Purchase Order created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnViewOrderDetails_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count > 0)
            {
                int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderID"].Value);
                LoadOrderItems(orderId);
            }
            else
            {
                MessageBox.Show("Please select an order first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnChangeStatus_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderID"].Value);
            string currentStatus = dgvOrders.SelectedRows[0].Cells["Status"].Value.ToString();

            // Show status change dialog
            string[] statuses = { "Pending", "Paid", "Shipped", "Received", "Cancelled" };
            string newStatus = (string)Microsoft.VisualBasic.Interaction.InputBox(
                "Select new status:\n1 = Pending\n2 = Paid\n3 = Shipped\n4 = Received\n5 = Cancelled\n\nCurrent: " + currentStatus,
                "Change Order Status",
                "1",
                -1, -1);

            if (string.IsNullOrEmpty(newStatus))
                return;

            int statusChoice;
            if (!int.TryParse(newStatus, out statusChoice) || statusChoice < 1 || statusChoice > 5)
            {
                MessageBox.Show("Invalid choice. Please enter 1-5.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedStatus = statuses[statusChoice - 1];

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Orderrr SET Status = @status WHERE OrderID = @orderId";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@status", selectedStatus);
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Order status updated to: " + selectedStatus, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this order? This will also delete all order items.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();

                        // Delete order items first (foreign key constraint)
                        string deleteItemsQuery = "DELETE FROM OrderItem WHERE OrderID = @orderId";
                        MySqlCommand cmdItems = new MySqlCommand(deleteItemsQuery, conn);
                        cmdItems.Parameters.AddWithValue("@orderId", orderId);
                        cmdItems.ExecuteNonQuery();

                        // Delete order
                        string deleteOrderQuery = "DELETE FROM Orderrr WHERE OrderID = @orderId";
                        MySqlCommand cmdOrder = new MySqlCommand(deleteOrderQuery, conn);
                        cmdOrder.Parameters.AddWithValue("@orderId", orderId);
                        cmdOrder.ExecuteNonQuery();

                        MessageBox.Show("Order deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadOrders();
                        dgvOrderItems.DataSource = null; // Clear items view
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting order: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            // Not used
        }

        private void dgvOrderItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
