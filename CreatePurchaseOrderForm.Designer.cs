namespace EcommerceInventoryApp
{
    partial class CreatePurchaseOrderForm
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
            cmbSupplier = new ComboBox();
            label2 = new Label();
            cmbWarehouse = new ComboBox();
            label3 = new Label();
            cmbProduct = new ComboBox();
            label4 = new Label();
            numQuantity = new NumericUpDown();
            label5 = new Label();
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
            label1.Location = new Point(77, 41);
            label1.Name = "label1";
            label1.Size = new Size(102, 32);
            label1.TabIndex = 0;
            label1.Text = "Supplier";
            // 
            // cmbSupplier
            // 
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Location = new Point(26, 76);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(242, 40);
            cmbSupplier.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(66, 179);
            label2.Name = "label2";
            label2.Size = new Size(133, 32);
            label2.TabIndex = 2;
            label2.Text = "Warehouse";
            // 
            // cmbWarehouse
            // 
            cmbWarehouse.FormattingEnabled = true;
            cmbWarehouse.Location = new Point(26, 214);
            cmbWarehouse.Name = "cmbWarehouse";
            cmbWarehouse.Size = new Size(242, 40);
            cmbWarehouse.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(85, 304);
            label3.Name = "label3";
            label3.Size = new Size(96, 32);
            label3.TabIndex = 4;
            label3.Text = "Product";
            // 
            // cmbProduct
            // 
            cmbProduct.FormattingEnabled = true;
            cmbProduct.Location = new Point(26, 339);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(242, 40);
            cmbProduct.TabIndex = 5;
            cmbProduct.SelectedIndexChanged += cmbProduct_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(77, 435);
            label4.Name = "label4";
            label4.Size = new Size(111, 32);
            label4.TabIndex = 6;
            label4.Text = "Quantity:";
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(28, 470);
            numQuantity.MinimumSize = new Size(1, 0);
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(240, 39);
            numQuantity.TabIndex = 7;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(378, 84);
            label5.Name = "label5";
            label5.Size = new Size(65, 32);
            label5.TabIndex = 8;
            label5.Text = "Price";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(341, 136);
            txtPrice.Name = "txtPrice";
            txtPrice.ReadOnly = true;
            txtPrice.Size = new Size(200, 39);
            txtPrice.TabIndex = 9;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Location = new Point(341, 194);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(190, 46);
            btnAddProduct.TabIndex = 10;
            btnAddProduct.Text = "Add To Order";
            btnAddProduct.UseVisualStyleBackColor = true;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // dgvOrderItems
            // 
            dgvOrderItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderItems.Location = new Point(579, 151);
            dgvOrderItems.Name = "dgvOrderItems";
            dgvOrderItems.RowHeadersWidth = 82;
            dgvOrderItems.Size = new Size(480, 358);
            dgvOrderItems.TabIndex = 11;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(583, 84);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(179, 45);
            lblTotal.TabIndex = 12;
            lblTotal.Text = "Total: $0.00";
            // 
            // btnSaveOrder
            // 
            btnSaveOrder.Location = new Point(579, 532);
            btnSaveOrder.Name = "btnSaveOrder";
            btnSaveOrder.Size = new Size(150, 46);
            btnSaveOrder.TabIndex = 13;
            btnSaveOrder.Text = "Save Order";
            btnSaveOrder.UseVisualStyleBackColor = true;
            btnSaveOrder.Click += btnSaveOrder_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(896, 532);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 46);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // CreatePurchaseOrderForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 645);
            Controls.Add(btnCancel);
            Controls.Add(btnSaveOrder);
            Controls.Add(lblTotal);
            Controls.Add(dgvOrderItems);
            Controls.Add(btnAddProduct);
            Controls.Add(txtPrice);
            Controls.Add(label5);
            Controls.Add(numQuantity);
            Controls.Add(label4);
            Controls.Add(cmbProduct);
            Controls.Add(label3);
            Controls.Add(cmbWarehouse);
            Controls.Add(label2);
            Controls.Add(cmbSupplier);
            Controls.Add(label1);
            Name = "CreatePurchaseOrderForm";
            Text = "CreatePurchaseOrderForm";
            Load += CreatePurchaseOrderForm_Load;
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbSupplier;
        private Label label2;
        private ComboBox cmbWarehouse;
        private Label label3;
        private ComboBox cmbProduct;
        private Label label4;
        private NumericUpDown numQuantity;
        private Label label5;
        private TextBox txtPrice;
        private Button btnAddProduct;
        private DataGridView dgvOrderItems;
        private Label lblTotal;
        private Button btnSaveOrder;
        private Button btnCancel;
    }
}