namespace EcommerceInventoryApp
{
    partial class UsersForm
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
            dgvUsers = new DataGridView();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnClear = new Button();
            label1 = new Label();
            txtUsername = new TextBox();
            label2 = new Label();
            txtPassword = new TextBox();
            label3 = new Label();
            txtEmail = new TextBox();
            label4 = new Label();
            txtPhoneNum = new TextBox();
            label5 = new Label();
            cmbRole = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            button1 = new Button();
            btnClearFields = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // dgvUsers
            // 
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Location = new Point(12, 150);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.RowHeadersWidth = 82;
            dgvUsers.Size = new Size(480, 300);
            dgvUsers.TabIndex = 0;
            dgvUsers.CellContentClick += dgvUsers_CellContentClick;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(140, 105);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 39);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(12, 98);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(104, 46);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(368, 98);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(107, 46);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(645, 108);
            label1.Name = "label1";
            label1.Size = new Size(126, 32);
            label1.TabIndex = 4;
            label1.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(608, 143);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(200, 39);
            txtUsername.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(645, 208);
            label2.Name = "label2";
            label2.Size = new Size(111, 32);
            label2.TabIndex = 6;
            label2.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(608, 243);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(200, 39);
            txtPassword.TabIndex = 7;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(661, 304);
            label3.Name = "label3";
            label3.Size = new Size(71, 32);
            label3.TabIndex = 8;
            label3.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(608, 339);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 39);
            txtEmail.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(608, 402);
            label4.Name = "label4";
            label4.Size = new Size(198, 32);
            label4.TabIndex = 10;
            label4.Text = "Phone Nummber";
            // 
            // txtPhoneNum
            // 
            txtPhoneNum.Location = new Point(608, 437);
            txtPhoneNum.Name = "txtPhoneNum";
            txtPhoneNum.Size = new Size(200, 39);
            txtPhoneNum.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(671, 501);
            label5.Name = "label5";
            label5.Size = new Size(61, 32);
            label5.TabIndex = 12;
            label5.Text = "Rule";
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(588, 536);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(242, 40);
            cmbRole.TabIndex = 13;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 470);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 46);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "Add User";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(335, 470);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(157, 46);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "Update User";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // button1
            // 
            button1.Location = new Point(168, 470);
            button1.Name = "button1";
            button1.Size = new Size(150, 46);
            button1.TabIndex = 16;
            button1.Text = "Delete User";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnClearFields
            // 
            btnClearFields.Location = new Point(168, 546);
            btnClearFields.Name = "btnClearFields";
            btnClearFields.Size = new Size(157, 46);
            btnClearFields.TabIndex = 17;
            btnClearFields.Text = "Clear Fields";
            btnClearFields.UseVisualStyleBackColor = true;
            btnClearFields.Click += btnClearFields_Click;
            // 
            // UsersForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(890, 604);
            Controls.Add(btnClearFields);
            Controls.Add(button1);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(cmbRole);
            Controls.Add(label5);
            Controls.Add(txtPhoneNum);
            Controls.Add(label4);
            Controls.Add(txtEmail);
            Controls.Add(label3);
            Controls.Add(txtPassword);
            Controls.Add(label2);
            Controls.Add(txtUsername);
            Controls.Add(label1);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvUsers);
            Name = "UsersForm";
            Text = "UsersForm";
            Load += UsersForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvUsers;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnClear;
        private Label label1;
        private TextBox txtUsername;
        private Label label2;
        private TextBox txtPassword;
        private Label label3;
        private TextBox txtEmail;
        private Label label4;
        private TextBox txtPhoneNum;
        private Label label5;
        private ComboBox cmbRole;
        private Button btnAdd;
        private Button btnUpdate;
        private Button button1;
        private Button btnClearFields;
    }
}