namespace EcommerceInventoryApp
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnCustomers = new Button();
            btnProducts = new Button();
            btnOrders = new Button();
            btnSuppliers = new Button();
            btnWarehouses = new Button();
            btnUsers = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = SystemColors.ButtonFace;
            lblTitle.BorderStyle = BorderStyle.FixedSingle;
            lblTitle.Font = new Font("Segoe UI", 19.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(229, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(761, 73);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Inventory Management System";
            // 
            // btnCustomers
            // 
            btnCustomers.BackColor = SystemColors.AppWorkspace;
            btnCustomers.Location = new Point(421, 149);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(301, 57);
            btnCustomers.TabIndex = 1;
            btnCustomers.Text = "Customers";
            btnCustomers.UseVisualStyleBackColor = false;
            btnCustomers.Click += btnCustomers_Click_1;
            // 
            // btnProducts
            // 
            btnProducts.BackColor = SystemColors.ControlDark;
            btnProducts.Location = new Point(421, 233);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(301, 55);
            btnProducts.TabIndex = 2;
            btnProducts.Text = "Products";
            btnProducts.UseVisualStyleBackColor = false;
            btnProducts.Click += btnProducts_Click;
            // 
            // btnOrders
            // 
            btnOrders.BackColor = SystemColors.ControlDark;
            btnOrders.Location = new Point(421, 312);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(301, 58);
            btnOrders.TabIndex = 3;
            btnOrders.Text = "Orders";
            btnOrders.UseVisualStyleBackColor = false;
            btnOrders.Click += btnOrders_Click_1;
            // 
            // btnSuppliers
            // 
            btnSuppliers.BackColor = SystemColors.ControlDark;
            btnSuppliers.Location = new Point(421, 396);
            btnSuppliers.Name = "btnSuppliers";
            btnSuppliers.Size = new Size(301, 60);
            btnSuppliers.TabIndex = 4;
            btnSuppliers.Text = "Suppliers";
            btnSuppliers.UseVisualStyleBackColor = false;
            btnSuppliers.Click += btnSuppliers_Click_1;
            // 
            // btnWarehouses
            // 
            btnWarehouses.BackColor = SystemColors.ControlDark;
            btnWarehouses.Location = new Point(421, 478);
            btnWarehouses.Name = "btnWarehouses";
            btnWarehouses.Size = new Size(301, 59);
            btnWarehouses.TabIndex = 5;
            btnWarehouses.Text = "Warehouses";
            btnWarehouses.UseVisualStyleBackColor = false;
            btnWarehouses.Click += btnWarehouses_Click_1;
            // 
            // btnUsers
            // 
            btnUsers.BackColor = SystemColors.ControlDark;
            btnUsers.Location = new Point(421, 556);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(301, 62);
            btnUsers.TabIndex = 6;
            btnUsers.Text = "Users";
            btnUsers.UseVisualStyleBackColor = false;
            btnUsers.Click += btnUsers_Click_1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1221, 665);
            Controls.Add(btnUsers);
            Controls.Add(btnWarehouses);
            Controls.Add(btnSuppliers);
            Controls.Add(btnOrders);
            Controls.Add(btnProducts);
            Controls.Add(btnCustomers);
            Controls.Add(lblTitle);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnCustomers;
        private Button btnProducts;
        private Button btnOrders;
        private Button btnSuppliers;
        private Button btnWarehouses;
        private Button btnUsers;
    }
}