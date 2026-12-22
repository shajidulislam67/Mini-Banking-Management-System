namespace mini
{
    partial class profile
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblAccount = new Label();
            lblUsername = new Label();
            lblPhone = new Label();
            lblEmail = new Label();
            lblStatus = new Label();
            lblBalance = new Label();
            txtAccount = new TextBox();
            txtUsername = new TextBox();
            txtPhone = new TextBox();
            txtEmail = new TextBox();
            txtStatus = new TextBox();
            txtBalance = new TextBox();
            save_button = new Button();
            close_button = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(30, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(133, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "My Profile";
            // 
            // lblAccount
            // 
            lblAccount.AutoSize = true;
            lblAccount.Location = new Point(30, 75);
            lblAccount.Name = "lblAccount";
            lblAccount.Size = new Size(90, 20);
            lblAccount.TabIndex = 1;
            lblAccount.Text = "Account No:";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(30, 115);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(78, 20);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username:";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(30, 155);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(53, 20);
            lblPhone.TabIndex = 3;
            lblPhone.Text = "Phone:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(30, 195);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(30, 235);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(52, 20);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Status:";
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.Location = new Point(30, 275);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(64, 20);
            lblBalance.TabIndex = 6;
            lblBalance.Text = "Balance:";
            // 
            // txtAccount
            // 
            txtAccount.Location = new Point(140, 72);
            txtAccount.Name = "txtAccount";
            txtAccount.ReadOnly = true;
            txtAccount.Size = new Size(220, 27);
            txtAccount.TabIndex = 7;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(140, 112);
            txtUsername.Name = "txtUsername";
            txtUsername.ReadOnly = true;
            txtUsername.Size = new Size(220, 27);
            txtUsername.TabIndex = 8;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(140, 152);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(220, 27);
            txtPhone.TabIndex = 9;
            txtPhone.TextChanged += txtPhone_TextChanged;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(140, 192);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(220, 27);
            txtEmail.TabIndex = 10;
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(140, 232);
            txtStatus.Name = "txtStatus";
            txtStatus.ReadOnly = true;
            txtStatus.Size = new Size(220, 27);
            txtStatus.TabIndex = 11;
            // 
            // txtBalance
            // 
            txtBalance.Location = new Point(140, 272);
            txtBalance.Name = "txtBalance";
            txtBalance.ReadOnly = true;
            txtBalance.Size = new Size(220, 27);
            txtBalance.TabIndex = 12;
            // 
            // save_button
            // 
            save_button.Location = new Point(140, 320);
            save_button.Name = "save_button";
            save_button.Size = new Size(105, 34);
            save_button.TabIndex = 13;
            save_button.Text = "Save";
            save_button.UseVisualStyleBackColor = true;
            save_button.Click += save_button_Click;
            // 
            // close_button
            // 
            close_button.Location = new Point(255, 320);
            close_button.Name = "close_button";
            close_button.Size = new Size(105, 34);
            close_button.TabIndex = 14;
            close_button.Text = "Close";
            close_button.UseVisualStyleBackColor = true;
            close_button.Click += close_button_Click;
            // 
            // profile
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(413, 380);
            Controls.Add(lblTitle);
            Controls.Add(lblAccount);
            Controls.Add(lblUsername);
            Controls.Add(lblPhone);
            Controls.Add(lblEmail);
            Controls.Add(lblStatus);
            Controls.Add(lblBalance);
            Controls.Add(txtAccount);
            Controls.Add(txtUsername);
            Controls.Add(txtPhone);
            Controls.Add(txtEmail);
            Controls.Add(txtStatus);
            Controls.Add(txtBalance);
            Controls.Add(save_button);
            Controls.Add(close_button);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "profile";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "profile";
            Load += profile_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblAccount;
        private Label lblUsername;
        private Label lblPhone;
        private Label lblEmail;
        private Label lblStatus;
        private Label lblBalance;
        private TextBox txtAccount;
        private TextBox txtUsername;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtStatus;
        private TextBox txtBalance;
        private Button save_button;
        private Button close_button;
    }
}