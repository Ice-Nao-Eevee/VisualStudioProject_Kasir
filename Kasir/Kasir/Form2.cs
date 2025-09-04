using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kasir
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void btnlanjut_Click(object sender, EventArgs e)
        {
            // username dan password yang benar (bisa diatur sesukamu)
            string username = "naovee";
            string password = "12345";

            // cek apakah input sesuai
            if (textBox1.Text == username && textBox2.Text == password)
            {
                // jika benar, buka Form1
                Form1 form1 = new Form1();
                form1.Show();
                this.Hide();
            }
            else
            {
                // jika salah, tampilkan pesan
                MessageBox.Show("Username atau Password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
