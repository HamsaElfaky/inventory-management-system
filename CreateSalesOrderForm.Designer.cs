namespace EcommerceInventoryApp
{
    partial class CreateSalesOrderForm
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
            label1 = new Label();
            cmbCustomer = new ComboBox();
            label2 = new Label();
            cmbWarehouse = new ComboBox();
            label3 = new Label();
            cmbPaymentMethod = new ComboBox();
            label4 = new Label();
            cmbProduct = new ComboBox();
            label5 = new Label();
            numQuantity = new NumericUpDown();
            label6 = new Label();
            txtPrice = new TextBox();
            btnAddProduct = new Button();
            dgvOrderItems = new DataGridView();
            lblTotal = new Label();
            btnSaveOrder = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(65, 27);
            label1.Name = "label1";
            label1.Size = new Size(122, 32);
            label1.TabIndex = 0;
            label1.Text = "Customer:";
            // 
            // cmbCustomer
            // 
            cmbCustomer.FormattingEnabled = true;
            cmbCustomer.Location = new Point(12, 74);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(242, 40);
            cmbCustomer.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(65, 170);
            label2.Name = "label2";
            label2.Size = new Size(133, 32);
            label2.TabIndex = 2;
            label2.Text = "Warehouse";
            // 
            // cmbWarehouse
            // 
            cmbWarehouse.FormattingEnabled = true;
            cmbWarehouse.Location = new Point(12, 214);
            cmbWarehouse.Name = "cmbWarehouse";
            cmbWarehouse.Size = new Size(242, 40);
            cmbWarehouse.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(42, 313);
            label3.Name = "label3";
            label3.Size = new Size(198, 32);
            label3.TabIndex = 4;
            label3.Text = "Payment Method";
            // 
            // cmbPaymentMethod
            // 
            cmbPaymentMethod.FormattingEnabled = true;
            cmbPaymentMethod.Location = new Point(12, 358);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new Size(242, 40);
            cmbPaymentMethod.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(393, 27);
            label4.Name = "label4";
            label4.Size = new Size(96, 32);
            label4.TabIndex = 6;
            label4.Text = "Product";
            // 
            // cmbProduct
            // 
            cmbProduct.FormattingEnabled = true;
            cmbProduct.Location = new Point(341, 74);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(242, 40);
            cmbProduct.TabIndex = 7;
            cmbProduct.SelectedIndexChanged += cmbProduct_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(378, 185);
            label5.Name = "label5";
            label5.Size = new Size(111, 32);
            label5.TabIndex = 8;
            label5.Text = "Quantity:";
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(341, 234);
            numQuantity.MinimumSize = new Size(1, 0);
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(240, 39);
            numQuantity.TabIndex = 9;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(393, 313);
            label6.Name = "label6";
            label6.Size = new Size(70, 32);
            label6.TabIndex = 10;
            label6.Text = "Price:";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(341, 358);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(200, 39);
            txtPrice.TabIndex = 11;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Location = new Point(341, 403);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(200, 46);
            btnAddProduct.TabIndex = 12;
            btnAddProduct.Text = "Add To Order";
            btnAddProduct.UseVisualStyleBackColor = true;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // dgvOrderItems
            // 
            dgvOrderItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderItems.Location = new Point(640, 234);
            dgvOrderItems.Name = "dgvOrderItems";
            dgvOrderItems.RowHeadersWidth = 82;
            dgvOrderItems.Size = new Size(480, 300);
            dgvOrderItems.TabIndex = 13;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(640, 185);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(179, 45);
            lblTotal.TabIndex = 14;
            lblTotal.Text = "Total: $0.00";
            // 
            // btnSaveOrder
            // 
            btnSaveOrder.Location = new Point(640, 561);
            btnSaveOrder.Name = "btnSaveOrder";
            btnSaveOrder.Size = new Size(150, 46);
            btnSaveOrder.TabIndex = 15;
            btnSaveOrder.Text = "Save Order";
            btnSaveOrder.UseVisualStyleBackColor = true;
            btnSaveOrder.Click += btnSaveOrder_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(890, 561);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 46);
            btnCancel.TabIndex = 16;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // CreateSalesOrderForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1158, 633);
            Controls.Add(btnCancel);
            Controls.Add(btnSaveOrder);
            Controls.Add(lblTotal);
            Controls.Add(dgvOrderItems);
            Controls.Add(btnAddProduct);
            Controls.Add(txtPrice);
            Controls.Add(label6);
            Controls.Add(numQuantity);
            Controls.Add(label5);
            Controls.Add(cmbProduct);
            Controls.Add(label4);
            Controls.Add(cmbPaymentMethod);
            Controls.Add(label3);
            Controls.Add(cmbWarehouse);
            Controls.Add(label2);
            Controls.Add(cmbCustomer);
            Controls.Add(label1);
            Name = "CreateSalesOrderForm";
            Text = "CreateSalesOrderForm";
            Load += CreateSalesOrderForm_Load;
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbCustomer;
        private Label label2;
        private ComboBox cmbWarehouse;
        private Label label3;
        private ComboBox cmbPaymentMethod;
        private Label label4;
        private ComboBox cmbProduct;
        private Label label5;
        private NumericUpDown numQuantity;
        private Label label6;
        private TextBox txtPrice;
        private Button btnAddProduct;
        private DataGridView dgvOrderItems;
        private Label lblTotal;
        private Button btnSaveOrder;
        private Button btnCancel;
    }
}