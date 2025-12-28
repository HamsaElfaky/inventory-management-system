namespace EcommerceInventoryApp
{
    partial class ProductsForm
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
            txtProductName = new TextBox();
            label2 = new Label();
            txtDescription = new TextBox();
            label3 = new Label();
            txtSKU = new TextBox();
            label4 = new Label();
            txtPrice = new TextBox();
            label5 = new Label();
            label6 = new Label();
            cmbSupplier = new ComboBox();
            cmbCategory = new ComboBox();
            chkIsActive = new CheckBox();
            btnAddProduct = new Button();
            btnUpdateProduct = new Button();
            btnDeleteProduct = new Button();
            btnViewProduct = new Button();
            txtSearch = new TextBox();
            label7 = new Label();
            btnClearSearch = new Button();
            dgvProducts = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 9);
            label1.Name = "label1";
            label1.Size = new Size(174, 32);
            label1.TabIndex = 0;
            label1.Text = "Product Name ";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(12, 44);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(200, 39);
            txtProductName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 98);
            label2.Name = "label2";
            label2.Size = new Size(135, 32);
            label2.TabIndex = 2;
            label2.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(12, 133);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(200, 39);
            txtDescription.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(64, 185);
            label3.Name = "label3";
            label3.Size = new Size(57, 32);
            label3.TabIndex = 4;
            label3.Text = "SKU";
            // 
            // txtSKU
            // 
            txtSKU.Location = new Point(12, 220);
            txtSKU.Name = "txtSKU";
            txtSKU.Size = new Size(200, 39);
            txtSKU.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(64, 276);
            label4.Name = "label4";
            label4.Size = new Size(65, 32);
            label4.TabIndex = 6;
            label4.Text = "Price";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(12, 311);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(200, 39);
            txtPrice.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(76, 388);
            label5.Name = "label5";
            label5.Size = new Size(110, 32);
            label5.TabIndex = 8;
            label5.Text = "Category";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(76, 490);
            label6.Name = "label6";
            label6.Size = new Size(102, 32);
            label6.TabIndex = 10;
            label6.Text = "Supplier";
            // 
            // cmbSupplier
            // 
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Location = new Point(12, 525);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(242, 40);
            cmbSupplier.TabIndex = 11;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(12, 423);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(242, 40);
            cmbCategory.TabIndex = 13;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Location = new Point(273, 44);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(111, 36);
            chkIsActive.TabIndex = 14;
            chkIsActive.Text = "Active";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Location = new Point(287, 171);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(190, 46);
            btnAddProduct.TabIndex = 15;
            btnAddProduct.Text = "Add Product";
            btnAddProduct.UseVisualStyleBackColor = true;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // btnUpdateProduct
            // 
            btnUpdateProduct.Location = new Point(287, 223);
            btnUpdateProduct.Name = "btnUpdateProduct";
            btnUpdateProduct.Size = new Size(190, 46);
            btnUpdateProduct.TabIndex = 16;
            btnUpdateProduct.Text = "Update Product";
            btnUpdateProduct.UseVisualStyleBackColor = true;
            btnUpdateProduct.Click += btnUpdateProduct_Click;
            // 
            // btnDeleteProduct
            // 
            btnDeleteProduct.Location = new Point(287, 276);
            btnDeleteProduct.Name = "btnDeleteProduct";
            btnDeleteProduct.Size = new Size(190, 46);
            btnDeleteProduct.TabIndex = 17;
            btnDeleteProduct.Text = "Delete Product";
            btnDeleteProduct.UseVisualStyleBackColor = true;
            btnDeleteProduct.Click += btnDeleteProduct_Click;
            // 
            // btnViewProduct
            // 
            btnViewProduct.Location = new Point(287, 328);
            btnViewProduct.Name = "btnViewProduct";
            btnViewProduct.Size = new Size(190, 46);
            btnViewProduct.TabIndex = 18;
            btnViewProduct.Text = "View Details";
            btnViewProduct.UseVisualStyleBackColor = true;
            btnViewProduct.Click += btnViewProduct_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(603, 98);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 39);
            txtSearch.TabIndex = 19;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(603, 63);
            label7.Name = "label7";
            label7.Size = new Size(85, 32);
            label7.TabIndex = 20;
            label7.Text = "Search";
            label7.Click += label7_Click;
            // 
            // btnClearSearch
            // 
            btnClearSearch.Location = new Point(822, 94);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(106, 46);
            btnClearSearch.TabIndex = 21;
            btnClearSearch.Text = "Clear";
            btnClearSearch.UseVisualStyleBackColor = true;
            btnClearSearch.Click += btnClearSearch_Click;
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(524, 158);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowHeadersWidth = 82;
            dgvProducts.Size = new Size(480, 419);
            dgvProducts.TabIndex = 22;
            dgvProducts.CellContentClick += dgvProducts_CellContentClick;
            // 
            // ProductsForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1025, 604);
            Controls.Add(dgvProducts);
            Controls.Add(btnClearSearch);
            Controls.Add(label7);
            Controls.Add(txtSearch);
            Controls.Add(btnViewProduct);
            Controls.Add(btnDeleteProduct);
            Controls.Add(btnUpdateProduct);
            Controls.Add(btnAddProduct);
            Controls.Add(chkIsActive);
            Controls.Add(cmbCategory);
            Controls.Add(cmbSupplier);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtPrice);
            Controls.Add(label4);
            Controls.Add(txtSKU);
            Controls.Add(label3);
            Controls.Add(txtDescription);
            Controls.Add(label2);
            Controls.Add(txtProductName);
            Controls.Add(label1);
            Name = "ProductsForm";
            Text = "ProductsForm";
            Load += ProductsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtProductName;
        private Label label2;
        private TextBox txtDescription;
        private Label label3;
        private TextBox txtSKU;
        private Label label4;
        private TextBox txtPrice;
        private Label label5;
        private Label label6;
        private ComboBox cmbSupplier;
        private ComboBox cmbCategory;
        private CheckBox chkIsActive;
        private Button btnAddProduct;
        private Button btnUpdateProduct;
        private Button btnDeleteProduct;
        private Button btnViewProduct;
        private TextBox txtSearch;
        private Label label7;
        private Button btnClearSearch;
        private DataGridView dgvProducts;
    }
}