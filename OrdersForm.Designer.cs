namespace EcommerceInventoryApp
{
    partial class OrdersForm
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
            dgvOrders = new DataGridView();
            txtSearchOrder = new TextBox();
            label1 = new Label();
            btnClearOrderSearch = new Button();
            label2 = new Label();
            label3 = new Label();
            dgvOrderItems = new DataGridView();
            btnCreateSalesOrder = new Button();
            btnCreatePurchaseOrder = new Button();
            btnViewOrderDetails = new Button();
            btnChangeStatus = new Button();
            btnDeleteOrder = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).BeginInit();
            SuspendLayout();
            // 
            // dgvOrders
            // 
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Location = new Point(12, 132);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.RowHeadersWidth = 82;
            dgvOrders.Size = new Size(627, 165);
            dgvOrders.TabIndex = 0;
            dgvOrders.CellClick += dgvOrders_CellClick;
            // 
            // txtSearchOrder
            // 
            txtSearchOrder.Location = new Point(103, 75);
            txtSearchOrder.Name = "txtSearchOrder";
            txtSearchOrder.Size = new Size(200, 39);
            txtSearchOrder.TabIndex = 1;
            txtSearchOrder.TextChanged += txtSearchOrder_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 78);
            label1.Name = "label1";
            label1.Size = new Size(85, 32);
            label1.TabIndex = 2;
            label1.Text = "Search";
            // 
            // btnClearOrderSearch
            // 
            btnClearOrderSearch.Location = new Point(322, 71);
            btnClearOrderSearch.Name = "btnClearOrderSearch";
            btnClearOrderSearch.Size = new Size(104, 46);
            btnClearOrderSearch.TabIndex = 3;
            btnClearOrderSearch.Text = "Clear";
            btnClearOrderSearch.UseVisualStyleBackColor = true;
            btnClearOrderSearch.Click += btnClearOrderSearch_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(78, 32);
            label2.TabIndex = 4;
            label2.Text = "label2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 384);
            label3.Name = "label3";
            label3.Size = new Size(154, 32);
            label3.TabIndex = 5;
            label3.Text = "Order Details";
            label3.Click += label3_Click;
            // 
            // dgvOrderItems
            // 
            dgvOrderItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderItems.Location = new Point(12, 442);
            dgvOrderItems.Name = "dgvOrderItems";
            dgvOrderItems.RowHeadersWidth = 82;
            dgvOrderItems.Size = new Size(627, 152);
            dgvOrderItems.TabIndex = 6;
            dgvOrderItems.CellContentClick += dgvOrderItems_CellContentClick;
            // 
            // btnCreateSalesOrder
            // 
            btnCreateSalesOrder.Location = new Point(743, 147);
            btnCreateSalesOrder.Name = "btnCreateSalesOrder";
            btnCreateSalesOrder.Size = new Size(225, 46);
            btnCreateSalesOrder.TabIndex = 7;
            btnCreateSalesOrder.Text = "Creat Sales Order";
            btnCreateSalesOrder.UseVisualStyleBackColor = true;
            btnCreateSalesOrder.Click += btnCreateSalesOrder_Click;
            // 
            // btnCreatePurchaseOrder
            // 
            btnCreatePurchaseOrder.Location = new Point(743, 231);
            btnCreatePurchaseOrder.Name = "btnCreatePurchaseOrder";
            btnCreatePurchaseOrder.Size = new Size(225, 46);
            btnCreatePurchaseOrder.TabIndex = 8;
            btnCreatePurchaseOrder.Text = "Create Purchase order";
            btnCreatePurchaseOrder.UseVisualStyleBackColor = true;
            btnCreatePurchaseOrder.Click += btnCreatePurchaseOrder_Click;
            // 
            // btnViewOrderDetails
            // 
            btnViewOrderDetails.Location = new Point(743, 319);
            btnViewOrderDetails.Name = "btnViewOrderDetails";
            btnViewOrderDetails.Size = new Size(225, 46);
            btnViewOrderDetails.TabIndex = 9;
            btnViewOrderDetails.Text = "View Details";
            btnViewOrderDetails.UseVisualStyleBackColor = true;
            btnViewOrderDetails.Click += btnViewOrderDetails_Click;
            // 
            // btnChangeStatus
            // 
            btnChangeStatus.Location = new Point(743, 406);
            btnChangeStatus.Name = "btnChangeStatus";
            btnChangeStatus.RightToLeft = RightToLeft.Yes;
            btnChangeStatus.Size = new Size(225, 46);
            btnChangeStatus.TabIndex = 10;
            btnChangeStatus.Text = "Change Status";
            btnChangeStatus.UseVisualStyleBackColor = true;
            btnChangeStatus.Click += btnChangeStatus_Click;
            // 
            // btnDeleteOrder
            // 
            btnDeleteOrder.Location = new Point(743, 485);
            btnDeleteOrder.Name = "btnDeleteOrder";
            btnDeleteOrder.Size = new Size(225, 46);
            btnDeleteOrder.TabIndex = 11;
            btnDeleteOrder.Text = "Delete Order";
            btnDeleteOrder.UseVisualStyleBackColor = true;
            btnDeleteOrder.Click += btnDeleteOrder_Click;
            // 
            // OrdersForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1106, 636);
            Controls.Add(btnDeleteOrder);
            Controls.Add(btnChangeStatus);
            Controls.Add(btnViewOrderDetails);
            Controls.Add(btnCreatePurchaseOrder);
            Controls.Add(btnCreateSalesOrder);
            Controls.Add(dgvOrderItems);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnClearOrderSearch);
            Controls.Add(label1);
            Controls.Add(txtSearchOrder);
            Controls.Add(dgvOrders);
            Name = "OrdersForm";
            Text = "OrdersForm";
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvOrders;
        private TextBox txtSearchOrder;
        private Label label1;
        private Button btnClearOrderSearch;
        private Label label2;
        private Label label3;
        private DataGridView dgvOrderItems;
        private Button btnCreateSalesOrder;
        private Button btnCreatePurchaseOrder;
        private Button btnViewOrderDetails;
        private Button btnChangeStatus;
        private Button btnDeleteOrder;
    }
}