namespace mini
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
            i = new Button();
            button2 = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // i
            // 
            i.Location = new Point(359, 137);
            i.Name = "i";
            i.Size = new Size(486, 80);
            i.TabIndex = 0;
            i.Text = "I AM ADMIN";
            i.UseVisualStyleBackColor = true;
            i.Click += i_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.GhostWhite;
            button2.Location = new Point(359, 272);
            button2.Name = "button2";
            button2.Size = new Size(486, 80);
            button2.TabIndex = 1;
            button2.Text = "I AM CUSTOMER";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 28.2F);
            label1.Location = new Point(507, 38);
            label1.Name = "label1";
            label1.Size = new Size(193, 54);
            label1.TabIndex = 2;
            label1.Text = "BKASH";
            // 
           
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Violet;
            ClientSize = new Size(1182, 453);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(i);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button i;
        private Button button2;
        private Label label1;
    }
}
