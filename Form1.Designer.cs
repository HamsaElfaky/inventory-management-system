namespace EcommerceInventoryApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnTestConnection = new Button();
            dgvCustomers = new DataGridView();
            txtCustomerName = new TextBox();
            txtCustomerEmail = new TextBox();
            txtCustomerPhone = new TextBox();
            txtCustomerAddress = new TextBox();
            txtCustomerNotes = new TextBox();
            btnAddCustomer = new Button();
            btnUpdateCustomer = new Button();
            btnDeleteCustomer = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btnView = new Button();
            label7 = new Label();
            txtSearch = new TextBox();
            btnClearSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // btnTestConnection
            // 
            btnTestConnection.Location = new Point(2, 1);
            btnTestConnection.Name = "btnTestConnection";
            btnTestConnection.Size = new Size(287, 91);
            btnTestConnection.TabIndex = 0;
            btnTestConnection.Text = "Connect To DB";
            btnTestConnection.UseVisualStyleBackColor = true;
            btnTestConnection.Click += btnTestConnection_Click;
            // 
            // dgvCustomers
            // 
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(896, 197);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.RowHeadersWidth = 82;
            dgvCustomers.Size = new Size(480, 300);
            dgvCustomers.TabIndex = 1;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            dgvCustomers.CellContentClick += dgvCustomers_CellContentClick;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(12, 145);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(227, 39);
            txtCustomerName.TabIndex = 4;
            txtCustomerName.TextChanged += txtCustomerName_TextChanged;
            // 
            // txtCustomerEmail
            // 
            txtCustomerEmail.Location = new Point(12, 232);
            txtCustomerEmail.Name = "txtCustomerEmail";
            txtCustomerEmail.Size = new Size(227, 39);
            txtCustomerEmail.TabIndex = 5;
            // 
            // txtCustomerPhone
            // 
            txtCustomerPhone.Location = new Point(12, 326);
            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.Size = new Size(227, 39);
            txtCustomerPhone.TabIndex = 6;
            // 
            // txtCustomerAddress
            // 
            txtCustomerAddress.Location = new Point(12, 417);
            txtCustomerAddress.Name = "txtCustomerAddress";
            txtCustomerAddress.Size = new Size(227, 39);
            txtCustomerAddress.TabIndex = 7;
            // 
            // txtCustomerNotes
            // 
            txtCustomerNotes.Location = new Point(12, 514);
            txtCustomerNotes.Name = "txtCustomerNotes";
            txtCustomerNotes.Size = new Size(227, 39);
            txtCustomerNotes.TabIndex = 8;
            // 
            // btnAddCustomer
            // 
            btnAddCustomer.Location = new Point(246, 138);
            btnAddCustomer.Name = "btnAddCustomer";
            btnAddCustomer.Size = new Size(200, 46);
            btnAddCustomer.TabIndex = 9;
            btnAddCustomer.Text = "Add Customer";
            btnAddCustomer.UseVisualStyleBackColor = true;
            btnAddCustomer.Click += btnAddCustomer_Click;
            // 
            // btnUpdateCustomer
            // 
            btnUpdateCustomer.Location = new Point(246, 190);
            btnUpdateCustomer.Name = "btnUpdateCustomer";
            btnUpdateCustomer.Size = new Size(200, 46);
            btnUpdateCustomer.TabIndex = 10;
            btnUpdateCustomer.Text = "UpdateCustomer";
            btnUpdateCustomer.UseVisualStyleBackColor = true;
            btnUpdateCustomer.Click += btnUpdateCustomer_Click;
            // 
            // btnDeleteCustomer
            // 
            btnDeleteCustomer.Location = new Point(246, 242);
            btnDeleteCustomer.Name = "btnDeleteCustomer";
            btnDeleteCustomer.Size = new Size(200, 46);
            btnDeleteCustomer.TabIndex = 11;
            btnDeleteCustomer.Text = "DeleteCustomer";
            btnDeleteCustomer.UseVisualStyleBackColor = true;
            btnDeleteCustomer.Click += btnDeleteCustomer_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 110);
            label2.Name = "label2";
            label2.Size = new Size(78, 32);
            label2.TabIndex = 12;
            label2.Text = "Name";
            label2.Click += label2_Click_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 197);
            label3.Name = "label3";
            label3.Size = new Size(71, 32);
            label3.TabIndex = 13;
            label3.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 291);
            label4.Name = "label4";
            label4.Size = new Size(82, 32);
            label4.TabIndex = 14;
            label4.Text = "Phone";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 382);
            label5.Name = "label5";
            label5.Size = new Size(98, 32);
            label5.TabIndex = 15;
            label5.Text = "Address";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 479);
            label6.Name = "label6";
            label6.Size = new Size(77, 32);
            label6.TabIndex = 16;
            label6.Text = "Notes";
            label6.Click += label6_Click;
            // 
            // btnView
            // 
            btnView.Location = new Point(246, 294);
            btnView.Name = "btnView";
            btnView.Size = new Size(200, 46);
            btnView.TabIndex = 17;
            btnView.Text = "View Details";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(896, 148);
            label7.Name = "label7";
            label7.Size = new Size(85, 32);
            label7.TabIndex = 18;
            label7.Text = "Search";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(1013, 145);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 39);
            txtSearch.TabIndex = 19;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnClearSearch
            // 
            btnClearSearch.Location = new Point(1240, 141);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(150, 46);
            btnClearSearch.TabIndex = 20;
            btnClearSearch.Text = "Clear";
            btnClearSearch.UseVisualStyleBackColor = true;
            btnClearSearch.Click += btnClearSearch_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1437, 678);
            Controls.Add(btnClearSearch);
            Controls.Add(txtSearch);
            Controls.Add(label7);
            Controls.Add(btnView);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnDeleteCustomer);
            Controls.Add(btnUpdateCustomer);
            Controls.Add(btnAddCustomer);
            Controls.Add(txtCustomerNotes);
            Controls.Add(txtCustomerAddress);
            Controls.Add(txtCustomerPhone);
            Controls.Add(txtCustomerEmail);
            Controls.Add(txtCustomerName);
            Controls.Add(dgvCustomers);
            Controls.Add(btnTestConnection);
            Name = "Form1";
            Text = "Notes";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnTestConnection;
        private DataGridView dgvCustomers;
        private TextBox txtCustomerName;
        private TextBox txtCustomerEmail;
        private TextBox txtCustomerPhone;
        private TextBox txtCustomerAddress;
        private TextBox txtCustomerNotes;
        private Button btnAddCustomer;
        private Button btnUpdateCustomer;
        private Button btnDeleteCustomer;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnView;
        private Label label7;
        private TextBox txtSearch;
        private Button btnClearSearch;
    }
}
