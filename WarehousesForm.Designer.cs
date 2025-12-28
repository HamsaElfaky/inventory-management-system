namespace EcommerceInventoryApp
{
    partial class WarehousesForm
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
            dgvWarehouses = new DataGridView();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnClear = new Button();
            label1 = new Label();
            txtName = new TextBox();
            label2 = new Label();
            txtLocation = new TextBox();
            label3 = new Label();
            numCapacity = new NumericUpDown();
            label4 = new Label();
            txtContactNum = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClearFields = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvWarehouses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCapacity).BeginInit();
            SuspendLayout();
            // 
            // dgvWarehouses
            // 
            dgvWarehouses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWarehouses.Location = new Point(12, 112);
            dgvWarehouses.Name = "dgvWarehouses";
            dgvWarehouses.RowHeadersWidth = 82;
            dgvWarehouses.Size = new Size(561, 199);
            dgvWarehouses.TabIndex = 0;
            dgvWarehouses.CellContentClick += dgvWarehouses_CellContentClick;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(194, 67);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 39);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(12, 60);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(150, 46);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(462, 63);
            btnClear.Name = "btnClear";
            btnClear.RightToLeft = RightToLeft.Yes;
            btnClear.Size = new Size(95, 46);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(685, 112);
            label1.Name = "label1";
            label1.Size = new Size(209, 32);
            label1.TabIndex = 4;
            label1.Text = "Warehouse Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(674, 147);
            txtName.Name = "txtName";
            txtName.Size = new Size(232, 39);
            txtName.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(736, 203);
            label2.Name = "label2";
            label2.Size = new Size(109, 32);
            label2.TabIndex = 6;
            label2.Text = "Location:";
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(674, 238);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(232, 39);
            txtLocation.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(736, 434);
            label3.Name = "label3";
            label3.Size = new Size(109, 32);
            label3.TabIndex = 8;
            label3.Text = "Capacity:";
            // 
            // numCapacity
            // 
            numCapacity.Location = new Point(674, 468);
            numCapacity.MaximumSize = new Size(999999, 0);
            numCapacity.Name = "numCapacity";
            numCapacity.Size = new Size(240, 39);
            numCapacity.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(698, 314);
            label4.Name = "label4";
            label4.Size = new Size(196, 32);
            label4.TabIndex = 10;
            label4.Text = "Contact Number:";
            // 
            // txtContactNum
            // 
            txtContactNum.Location = new Point(674, 349);
            txtContactNum.Name = "txtContactNum";
            txtContactNum.Size = new Size(232, 39);
            txtContactNum.TabIndex = 11;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(985, 203);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(227, 46);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add Warehouse";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(985, 265);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(227, 46);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Update Warehouse";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(985, 326);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(227, 46);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Delete Warehouse";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClearFields
            // 
            btnClearFields.Location = new Point(985, 390);
            btnClearFields.Name = "btnClearFields";
            btnClearFields.Size = new Size(227, 46);
            btnClearFields.TabIndex = 15;
            btnClearFields.Text = "Clear Fields";
            btnClearFields.UseVisualStyleBackColor = true;
            btnClearFields.Click += btnClearFields_Click;
            // 
            // WarehousesForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1256, 561);
            Controls.Add(btnClearFields);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtContactNum);
            Controls.Add(label4);
            Controls.Add(numCapacity);
            Controls.Add(label3);
            Controls.Add(txtLocation);
            Controls.Add(label2);
            Controls.Add(txtName);
            Controls.Add(label1);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvWarehouses);
            Name = "WarehousesForm";
            Text = "WarehousesForm";
            Load += WarehousesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvWarehouses).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCapacity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvWarehouses;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnClear;
        private Label label1;
        private TextBox txtName;
        private Label label2;
        private TextBox txtLocation;
        private Label label3;
        private NumericUpDown numCapacity;
        private Label label4;
        private TextBox txtContactNum;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClearFields;
    }
}