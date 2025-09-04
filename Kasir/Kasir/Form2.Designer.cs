namespace Kasir
{
    partial class Form2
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
            btnlanjut = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            Password = new Label();
            Username = new Label();
            SuspendLayout();
            // 
            // btnlanjut
            // 
            btnlanjut.Location = new Point(335, 369);
            btnlanjut.Name = "btnlanjut";
            btnlanjut.Size = new Size(94, 29);
            btnlanjut.TabIndex = 0;
            btnlanjut.Text = "Selanjutnya";
            btnlanjut.UseVisualStyleBackColor = true;
            btnlanjut.Click += btnlanjut_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(323, 75);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(323, 124);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 2;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // Password
            // 
            Password.AutoSize = true;
            Password.ForeColor = SystemColors.ButtonHighlight;
            Password.Location = new Point(232, 131);
            Password.Name = "Password";
            Password.Size = new Size(70, 20);
            Password.TabIndex = 3;
            Password.Text = "Password";
            Password.Click += label1_Click;
            // 
            // Username
            // 
            Username.AutoSize = true;
            Username.ForeColor = SystemColors.ButtonHighlight;
            Username.Location = new Point(232, 78);
            Username.Name = "Username";
            Username.Size = new Size(75, 20);
            Username.TabIndex = 4;
            Username.Text = "Username";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(Username);
            Controls.Add(Password);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(btnlanjut);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnlanjut;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label Password;
        private Label Username;
    }
}