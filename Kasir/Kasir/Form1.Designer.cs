namespace Kasir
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
            lblview1 = new GroupBox();
            label3 = new Label();
            label2 = new Label();
            cmbminuman = new ComboBox();
            cmbmakanan = new ComboBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            txtminuman = new TextBox();
            txtmakanan = new TextBox();
            label4 = new Label();
            label5 = new Label();
            btnoke = new Button();
            txttotal = new TextBox();
            txtbayar = new TextBox();
            txtkembali = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            btnkembali = new Button();
            button1 = new Button();
            lblview1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblview1
            // 
            lblview1.BackColor = SystemColors.ActiveCaptionText;
            lblview1.Controls.Add(label3);
            lblview1.Controls.Add(label2);
            lblview1.Controls.Add(cmbminuman);
            lblview1.Controls.Add(cmbmakanan);
            lblview1.ForeColor = SystemColors.ButtonHighlight;
            lblview1.Location = new Point(51, 44);
            lblview1.Name = "lblview1";
            lblview1.Size = new Size(299, 163);
            lblview1.TabIndex = 0;
            lblview1.TabStop = false;
            lblview1.Text = "Daftar Makanan Minuman";
            lblview1.Enter += lblview1_Enter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 104);
            label3.Name = "label3";
            label3.Size = new Size(74, 20);
            label3.TabIndex = 5;
            label3.Text = "Minuman:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 41);
            label2.Name = "label2";
            label2.Size = new Size(72, 20);
            label2.TabIndex = 4;
            label2.Text = "Makanan:";
            // 
            // cmbminuman
            // 
            cmbminuman.FormattingEnabled = true;
            cmbminuman.Items.AddRange(new object[] { "Air Putih", "Teh", "Cola", "Fanta" });
            cmbminuman.Location = new Point(126, 101);
            cmbminuman.Name = "cmbminuman";
            cmbminuman.Size = new Size(151, 28);
            cmbminuman.TabIndex = 3;
            cmbminuman.SelectedIndexChanged += cmbminuman_SelectedIndexChanged;
            // 
            // cmbmakanan
            // 
            cmbmakanan.FormattingEnabled = true;
            cmbmakanan.Items.AddRange(new object[] { "Nasi", "Nasi Goreng", "Mie Goreng", "Mie Rebus" });
            cmbmakanan.Location = new Point(126, 38);
            cmbmakanan.Name = "cmbmakanan";
            cmbmakanan.Size = new Size(151, 28);
            cmbmakanan.TabIndex = 2;
            cmbmakanan.SelectedIndexChanged += cmbmakanan_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(376, 58);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ActiveCaptionText;
            groupBox1.Controls.Add(txtminuman);
            groupBox1.Controls.Add(txtmakanan);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label5);
            groupBox1.ForeColor = SystemColors.ButtonHighlight;
            groupBox1.Location = new Point(444, 44);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(299, 163);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Total Harga";
            // 
            // txtminuman
            // 
            txtminuman.Location = new Point(126, 104);
            txtminuman.Name = "txtminuman";
            txtminuman.Size = new Size(151, 27);
            txtminuman.TabIndex = 11;
            // 
            // txtmakanan
            // 
            txtmakanan.Location = new Point(126, 39);
            txtmakanan.Name = "txtmakanan";
            txtmakanan.Size = new Size(151, 27);
            txtmakanan.TabIndex = 10;
            txtmakanan.TextChanged += txtmakanan_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 104);
            label4.Name = "label4";
            label4.Size = new Size(74, 20);
            label4.TabIndex = 5;
            label4.Text = "Minuman:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(19, 41);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 4;
            label5.Text = "Makanan:";
            // 
            // btnoke
            // 
            btnoke.Location = new Point(649, 384);
            btnoke.Name = "btnoke";
            btnoke.Size = new Size(94, 29);
            btnoke.TabIndex = 7;
            btnoke.Text = "Oke";
            btnoke.UseVisualStyleBackColor = true;
            btnoke.Click += Button1_Click;
            // 
            // txttotal
            // 
            txttotal.Location = new Point(570, 236);
            txttotal.Name = "txttotal";
            txttotal.Size = new Size(151, 27);
            txttotal.TabIndex = 8;
            txttotal.TextChanged += txttotal_TextChanged;
            // 
            // txtbayar
            // 
            txtbayar.Location = new Point(570, 286);
            txtbayar.Name = "txtbayar";
            txtbayar.Size = new Size(151, 27);
            txtbayar.TabIndex = 9;
            txtbayar.TextChanged += txtbayar_TextChanged;
            // 
            // txtkembali
            // 
            txtkembali.Location = new Point(570, 333);
            txtkembali.Name = "txtkembali";
            txtkembali.Size = new Size(151, 27);
            txtkembali.TabIndex = 11;
            txtkembali.TextChanged += txtkembali_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(490, 236);
            label6.Name = "label6";
            label6.Size = new Size(45, 20);
            label6.TabIndex = 12;
            label6.Text = "Total:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = SystemColors.ButtonHighlight;
            label7.Location = new Point(486, 286);
            label7.Name = "label7";
            label7.Size = new Size(49, 20);
            label7.TabIndex = 13;
            label7.Text = "Bayar:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = SystemColors.ButtonHighlight;
            label8.Location = new Point(470, 333);
            label8.Name = "label8";
            label8.Size = new Size(67, 20);
            label8.TabIndex = 14;
            label8.Text = "Kembali:";
            // 
            // btnkembali
            // 
            btnkembali.Location = new Point(48, 384);
            btnkembali.Name = "btnkembali";
            btnkembali.Size = new Size(94, 29);
            btnkembali.TabIndex = 15;
            btnkembali.Text = "kembali";
            btnkembali.UseVisualStyleBackColor = true;
            btnkembali.Click += btnkembali_Click;
            // 
            // button1
            // 
            button1.Location = new Point(341, 384);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 16;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(btnkembali);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtkembali);
            Controls.Add(txtbayar);
            Controls.Add(txttotal);
            Controls.Add(btnoke);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(lblview1);
            Name = "Form1";
            Text = "Kasir";
            Load += Form1_Load;
            lblview1.ResumeLayout(false);
            lblview1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox lblview1;
        private Label label1;
        private Label label2;
        private ComboBox cmbminuman;
        private ComboBox cmbmakanan;
        private Label label3;
        private GroupBox groupBox1;
        private Label label4;
        private Label label5;
        private Button btnoke;
        private TextBox txttotal;
        private TextBox txtbayar;
        private TextBox txtminuman;
        private TextBox txtmakanan;
        private TextBox txtkembali;
        private Label label6;
        private Label label7;
        private Label label8;
        private Button btnkembali;
        private Button button1;
    }
}
