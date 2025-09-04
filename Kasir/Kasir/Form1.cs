namespace Kasir
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Button1_Click(object sender, EventArgs e)
        {

        }

        private void HitungTotal()
        {
            int hargaMakanan = 0;
            int hargaMinuman = 0;

            // cek kalau textbox tidak kosong
            if (!string.IsNullOrEmpty(txtmakanan.Text))
                hargaMakanan = int.Parse(txtmakanan.Text.Replace(".", ""));

            if (!string.IsNullOrEmpty(txtminuman.Text))
                hargaMinuman = int.Parse(txtminuman.Text.Replace(".", ""));

            int total = hargaMakanan + hargaMinuman;
            txttotal.Text = total.ToString("N0"); // format ribuan pakai titik
        }


        private void btnkembali_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(); //  Memanggil form
            form2.Show(); // Menampilkan form yang di tuju
            this.Hide(); // Menyembunyikan form yang sebelumnya
        }

        private void txttotal_TextChanged(object sender, EventArgs e)
        {
            // Tidak perlu apa-apa di sini
        }

        private void cmbmakanan_SelectedIndexChanged(object sender, EventArgs e)
        {
            int pilih = cmbmakanan.SelectedIndex;

            switch (pilih)
            {
                case 0:
                    txtmakanan.Text = "10.000";
                    break;
                case 1:
                    txtmakanan.Text = "11.000";
                    break;
                case 2:
                    txtmakanan.Text = "12.000";
                    break;
                case 3:
                    txtmakanan.Text = "13.000";
                    break;
            }
            HitungTotal(); // Panggil fungsi untuk menghitung total
        }

        private void cmbminuman_SelectedIndexChanged(object sender, EventArgs e)
        {
            int pilih = cmbminuman.SelectedIndex;

            switch (pilih)
            {
                case 0:
                    txtminuman.Text = "10.000";
                    break;
                case 1:
                    txtminuman.Text = "11.000";
                    break;
                case 2:
                    txtminuman.Text = "12.000";
                    break;
                case 3:
                    txtminuman.Text = "13.000";
                    break;
            }
            HitungTotal(); // Panggil fungsi untuk menghitung total
        }

        private void txtmakanan_TextChanged(object sender, EventArgs e)
        {
            // Tidak perlu apa-apa di sini
        }

        private void txtbayar_TextChanged(object sender, EventArgs e)
        {
            int total = 0;
            int bayar = 0;

            // cek dulu biar tidak error kalau kosong
            if (!string.IsNullOrEmpty(txttotal.Text))
                total = int.Parse(txttotal.Text.Replace(".", ""));

            if (!string.IsNullOrEmpty(txtbayar.Text))
            {
                // coba parse input bayar
                bool sukses = int.TryParse(txtbayar.Text.Replace(".", ""), out bayar);
                if (sukses)
                {
                    int kembali = bayar - total;

                    // kalau bayar kurang dari total, kembalian jadi negatif
                    if (kembali < 0)
                        txtkembali.Text = "Uang kurang!";
                    else
                        txtkembali.Text = kembali.ToString("N0"); // format ribuan
                }
                else
                {
                    txtkembali.Text = "Input tidak valid!";
                }
            }
            else
            {
                txtkembali.Text = "";
            }
        }

        private void txtkembali_TextChanged(object sender, EventArgs e)
        {
            // Tidak perlu apa-apa di sini
        }

        private void lblview1_Enter(object sender, EventArgs e)
        {
            // Tidak perlu apa-apa di sini
        }
    }
}

