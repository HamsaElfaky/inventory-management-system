namespace EcommerceInventoryApp
{
    partial class SuppliersForm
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
            dgvSuppliers = new DataGridView();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnClear = new Button();
            label1 = new Label();
            txtName = new TextBox();
            label2 = new Label();
            txtPhone = new TextBox();
            label3 = new Label();
            txtEmail = new TextBox();
            label4 = new Label();
            txtAddress = new TextBox();
            label5 = new Label();
            txtContactName = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClearFields = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).BeginInit();
            SuspendLayout();
            // 
            // dgvSuppliers
            // 
            dgvSuppliers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSuppliers.Location = new Point(12, 97);
            dgvSuppliers.Name = "dgvSuppliers";
            dgvSuppliers.RowHeadersWidth = 82;
            dgvSuppliers.Size = new Size(606, 209);
            dgvSuppliers.TabIndex = 0;
            dgvSuppliers.CellContentClick += dgvSuppliers_CellContentClick;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(185, 29);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 39);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(12, 22);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(150, 46);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(411, 25);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(106, 46);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(682, 56);
            label1.Name = "label1";
            label1.Size = new Size(173, 32);
            label1.TabIndex = 4;
            label1.Text = "Supplier Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(665, 97);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 39);
            txtName.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(713, 153);
            label2.Name = "label2";
            label2.Size = new Size(82, 32);
            label2.TabIndex = 6;
            label2.Text = "Phone";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(665, 188);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(200, 39);
            txtPhone.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(724, 252);
            label3.Name = "label3";
            label3.Size = new Size(71, 32);
            label3.TabIndex = 8;
            label3.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(665, 287);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 39);
            txtEmail.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(713, 342);
            label4.Name = "label4";
            label4.Size = new Size(98, 32);
            label4.TabIndex = 10;
            label4.Text = "Address";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(665, 377);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(200, 39);
            txtAddress.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(682, 438);
            label5.Name = "label5";
            label5.Size = new Size(167, 32);
            label5.TabIndex = 12;
            label5.Text = "Contact Name";
            // 
            // txtContactName
            // 
            txtContactName.Location = new Point(665, 473);
            txtContactName.Name = "txtContactName";
            txtContactName.Size = new Size(200, 39);
            txtContactName.TabIndex = 13;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(928, 162);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(205, 46);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "Add Supplier";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(928, 229);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(205, 46);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "Update Supplier";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(928, 303);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(205, 46);
            btnDelete.TabIndex = 16;
            btnDelete.Text = "Delete Supplier";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClearFields
            // 
            btnClearFields.Location = new Point(928, 370);
            btnClearFields.Name = "btnClearFields";
            btnClearFields.Size = new Size(205, 46);
            btnClearFields.TabIndex = 17;
            btnClearFields.Text = "Clear Fields";
            btnClearFields.UseVisualStyleBackColor = true;
            btnClearFields.Click += btnClearFields_Click;
            // 
            // SuppliersForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1176, 582);
            Controls.Add(btnClearFields);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtContactName);
            Controls.Add(label5);
            Controls.Add(txtAddress);
            Controls.Add(label4);
            Controls.Add(txtEmail);
            Controls.Add(label3);
            Controls.Add(txtPhone);
            Controls.Add(label2);
            Controls.Add(txtName);
            Controls.Add(label1);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvSuppliers);
            Name = "SuppliersForm";
            Text = "SuppliersForm";
            Load += SuppliersForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvSuppliers;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnClear;
        private Label label1;
        private TextBox txtName;
        private Label label2;
        private TextBox txtPhone;
        private Label label3;
        private TextBox txtEmail;
        private Label label4;
        private TextBox txtAddress;
        private Label label5;
        private TextBox txtContactName;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClearFields;
    }
}