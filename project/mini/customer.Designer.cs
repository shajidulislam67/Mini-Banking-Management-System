namespace mini
{
    partial class customer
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
            panel2 = new Panel();
            MyProfile = new Button();
            transfer_buttom = new Button();
            textBox4 = new TextBox();
            label5 = new Label();
            textBox3 = new TextBox();
            label4 = new Label();
            Transfer_money = new Label();
            withdraw_button = new Button();
            textBox2 = new TextBox();
            label3 = new Label();
            withdraw_fun = new Label();
            add_button = new Button();
            textBox1 = new TextBox();
            label2 = new Label();
            add_money = new Label();
            panel1 = new Panel();
            label6 = new Label();
            dataGridView1 = new DataGridView();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkSalmon;
            panel2.Controls.Add(transfer_buttom);
            panel2.Controls.Add(textBox4);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(textBox3);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(Transfer_money);
            panel2.Controls.Add(withdraw_button);
            panel2.Controls.Add(textBox2);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(withdraw_fun);
            panel2.Controls.Add(add_button);
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(add_money);
            panel2.Location = new Point(-1, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(725, 647);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // MyProfile
            // 
            MyProfile.Location = new Point(27, 548);
            MyProfile.Name = "MyProfile";
            MyProfile.Size = new Size(147, 39);
            MyProfile.TabIndex = 25;
            MyProfile.Text = "profile_button";
            MyProfile.UseVisualStyleBackColor = true;
            MyProfile.Click += MyProfile_Click;
            // 
            // transfer_buttom
            // 
            transfer_buttom.Location = new Point(342, 569);
            transfer_buttom.Name = "transfer_buttom";
            transfer_buttom.Size = new Size(94, 36);
            transfer_buttom.TabIndex = 24;
            transfer_buttom.Text = "Transfer";
            transfer_buttom.UseVisualStyleBackColor = true;
            transfer_buttom.Click += transfer_buttom_Click;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(223, 519);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(361, 27);
            textBox4.TabIndex = 23;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial Rounded MT Bold", 12F);
            label5.Location = new Point(23, 523);
            label5.Name = "label5";
            label5.Size = new Size(150, 23);
            label5.TabIndex = 22;
            label5.Text = "Enter Acc No.:";
            label5.Click += label5_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(223, 432);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(361, 27);
            textBox3.TabIndex = 21;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial Rounded MT Bold", 12F);
            label4.Location = new Point(18, 436);
            label4.Name = "label4";
            label4.Size = new Size(155, 23);
            label4.TabIndex = 20;
            label4.Text = "Enter Ammont:";
            label4.Click += label4_Click;
            // 
            // Transfer_money
            // 
            Transfer_money.AutoSize = true;
            Transfer_money.Font = new Font("Arial Rounded MT Bold", 12F);
            Transfer_money.Location = new Point(332, 392);
            Transfer_money.Name = "Transfer_money";
            Transfer_money.Size = new Size(164, 23);
            Transfer_money.TabIndex = 19;
            Transfer_money.Text = "Transfer Money";
            // 
            // withdraw_button
            // 
            withdraw_button.Location = new Point(342, 326);
            withdraw_button.Name = "withdraw_button";
            withdraw_button.Size = new Size(94, 36);
            withdraw_button.TabIndex = 18;
            withdraw_button.Text = "Withdraw";
            withdraw_button.UseVisualStyleBackColor = true;
            withdraw_button.Click += withdraw_button_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(223, 258);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(361, 27);
            textBox2.TabIndex = 17;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Rounded MT Bold", 12F);
            label3.Location = new Point(18, 262);
            label3.Name = "label3";
            label3.Size = new Size(155, 23);
            label3.TabIndex = 16;
            label3.Text = "Enter Ammont:";
            label3.Click += label3_Click;
            // 
            // withdraw_fun
            // 
            withdraw_fun.AutoSize = true;
            withdraw_fun.Font = new Font("Arial Rounded MT Bold", 12F);
            withdraw_fun.Location = new Point(332, 206);
            withdraw_fun.Name = "withdraw_fun";
            withdraw_fun.Size = new Size(172, 23);
            withdraw_fun.TabIndex = 15;
            withdraw_fun.Text = "Withdraw Money";
            // 
            // add_button
            // 
            add_button.Location = new Point(342, 134);
            add_button.Name = "add_button";
            add_button.Size = new Size(94, 36);
            add_button.TabIndex = 14;
            add_button.Text = "ADD";
            add_button.UseVisualStyleBackColor = true;
            add_button.Click += add_button_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(223, 82);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(361, 27);
            textBox1.TabIndex = 11;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 12F);
            label2.Location = new Point(23, 86);
            label2.Name = "label2";
            label2.Size = new Size(155, 23);
            label2.TabIndex = 10;
            label2.Text = "Enter Ammont:";
            // 
            // add_money
            // 
            add_money.AutoSize = true;
            add_money.Font = new Font("Arial Rounded MT Bold", 12F);
            add_money.Location = new Point(332, 33);
            add_money.Name = "add_money";
            add_money.Size = new Size(133, 23);
            add_money.TabIndex = 9;
            add_money.Text = "ADD MONEY";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Wheat;
            panel1.Controls.Add(MyProfile);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(dataGridView1);
            panel1.Location = new Point(723, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(501, 647);
            panel1.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial Rounded MT Bold", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(27, 33);
            label6.Name = "label6";
            label6.Size = new Size(371, 39);
            label6.TabIndex = 26;
            label6.Text = "CUSTOMER DETAILS";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(27, 152);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(430, 238);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // customer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1224, 647);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "customer";
            Text = "customer";
            Load += customer_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private Label add_money;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label3;
        private Label withdraw_fun;
        private Button add_button;
        private Button withdraw_button;
        private Button transfer_buttom;
        private TextBox textBox4;
        private Label label5;
        private TextBox textBox3;
        private Label label4;
        private Label Transfer_money;
        private Panel panel1;
        private Label label6;
        private DataGridView dataGridView1;
        private Button MyProfile;
    }
}