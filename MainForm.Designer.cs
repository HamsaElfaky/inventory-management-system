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
            btnCustomers = new Button();
            btnProducts = new Button();
            btnOrders = new Button();
            btnSuppliers = new Button();
            btnWarehouses = new Button();
            btnUsers = new Button();
            lblTitle = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            button1 = new Button();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnCustomers
            // 
            btnCustomers.BackColor = Color.SkyBlue;
            btnCustomers.FlatAppearance.BorderSize = 0;
            btnCustomers.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 60);
            btnCustomers.FlatStyle = FlatStyle.Flat;
            btnCustomers.Font = new Font("Segoe UI", 10F);
            btnCustomers.ForeColor = Color.White;
            btnCustomers.Location = new Point(383, 172);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(301, 57);
            btnCustomers.TabIndex = 1;
            btnCustomers.Text = "Customers";
            btnCustomers.UseVisualStyleBackColor = false;
            btnCustomers.Click += btnCustomers_Click_1;
            // 
            // btnProducts
            // 
            btnProducts.BackColor = Color.SkyBlue;
            btnProducts.FlatAppearance.BorderSize = 0;
            btnProducts.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 60);
            btnProducts.FlatStyle = FlatStyle.Flat;
            btnProducts.Font = new Font("Segoe UI", 10F);
            btnProducts.ForeColor = Color.White;
            btnProducts.Location = new Point(383, 256);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(301, 55);
            btnProducts.TabIndex = 2;
            btnProducts.Text = "Products";
            btnProducts.UseVisualStyleBackColor = false;
            btnProducts.Click += btnProducts_Click;
            // 
            // btnOrders
            // 
            btnOrders.BackColor = Color.SkyBlue;
            btnOrders.FlatAppearance.BorderSize = 0;
            btnOrders.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 60);
            btnOrders.FlatStyle = FlatStyle.Flat;
            btnOrders.Font = new Font("Segoe UI", 10F);
            btnOrders.ForeColor = Color.White;
            btnOrders.Location = new Point(383, 335);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(301, 58);
            btnOrders.TabIndex = 3;
            btnOrders.Text = "Orders";
            btnOrders.UseVisualStyleBackColor = false;
            btnOrders.Click += btnOrders_Click_1;
            // 
            // btnSuppliers
            // 
            btnSuppliers.BackColor = Color.SkyBlue;
            btnSuppliers.FlatAppearance.BorderSize = 0;
            btnSuppliers.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 60);
            btnSuppliers.FlatStyle = FlatStyle.Flat;
            btnSuppliers.Font = new Font("Segoe UI", 10F);
            btnSuppliers.ForeColor = Color.White;
            btnSuppliers.Location = new Point(383, 419);
            btnSuppliers.Name = "btnSuppliers";
            btnSuppliers.Size = new Size(301, 60);
            btnSuppliers.TabIndex = 4;
            btnSuppliers.Text = "Suppliers";
            btnSuppliers.UseVisualStyleBackColor = false;
            btnSuppliers.Click += btnSuppliers_Click_1;
            // 
            // btnWarehouses
            // 
            btnWarehouses.BackColor = Color.SkyBlue;
            btnWarehouses.FlatAppearance.BorderSize = 0;
            btnWarehouses.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 60);
            btnWarehouses.FlatStyle = FlatStyle.Flat;
            btnWarehouses.Font = new Font("Segoe UI", 10F);
            btnWarehouses.ForeColor = Color.White;
            btnWarehouses.Location = new Point(383, 501);
            btnWarehouses.Name = "btnWarehouses";
            btnWarehouses.Size = new Size(301, 59);
            btnWarehouses.TabIndex = 5;
            btnWarehouses.Text = "Warehouses";
            btnWarehouses.UseVisualStyleBackColor = false;
            btnWarehouses.Click += btnWarehouses_Click_1;
            // 
            // btnUsers
            // 
            btnUsers.BackColor = Color.SkyBlue;
            btnUsers.FlatAppearance.BorderSize = 0;
            btnUsers.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 60);
            btnUsers.FlatStyle = FlatStyle.Flat;
            btnUsers.Font = new Font("Segoe UI", 10F);
            btnUsers.ForeColor = Color.White;
            btnUsers.Location = new Point(383, 579);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(301, 62);
            btnUsers.TabIndex = 6;
            btnUsers.Text = "Users";
            btnUsers.UseVisualStyleBackColor = false;
            btnUsers.Click += btnUsers_Click_1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.SkyBlue;
            lblTitle.BorderStyle = BorderStyle.FixedSingle;
            lblTitle.FlatStyle = FlatStyle.Flat;
            lblTitle.Font = new Font("Segoe UI", 19.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(154, 67);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(761, 73);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Inventory Management System";
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(10, 665);
            panel1.TabIndex = 7;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.Controls.Add(button1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(10, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1094, 37);
            panel2.TabIndex = 8;
            panel2.MouseDown += TopPanel_MouseDown;
            // 
            // button1
            // 
            button1.BackColor = Color.Firebrick;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(1015, -4);
            button1.Name = "button1";
            button1.Size = new Size(79, 41);
            button1.TabIndex = 0;
            button1.Text = "X";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(1104, 665);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnUsers);
            Controls.Add(btnWarehouses);
            Controls.Add(btnSuppliers);
            Controls.Add(btnOrders);
            Controls.Add(btnProducts);
            Controls.Add(btnCustomers);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnCustomers;
        private Button btnProducts;
        private Button btnOrders;
        private Button btnSuppliers;
        private Button btnWarehouses;
        private Button btnUsers;
        private Label lblTitle;
        private Panel panel1;
        private Panel panel2;
        private Button button1;
    }
}