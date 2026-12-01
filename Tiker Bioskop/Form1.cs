using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tiket_Bioskop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnHitung_Click(object sender, EventArgs e)
        {
            // 1. VALIDASI INPUT: Memastikan hari sudah dipilih di ComboBox
            if (cmbHari.SelectedIndex == -1)
            {
                MessageBox.Show("Silakan pilih hari terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. VALIDASI INPUT: Memastikan jumlah tiket diisi angka positif
            int jumlahTiket;
            if (!int.TryParse(txtJumlah.Text, out jumlahTiket) || jumlahTiket <= 0)
            {
                MessageBox.Show("Masukkan jumlah tiket yang valid (angka positif)!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtJumlah.Focus();
                return;
            }

            // 3. PERCABANGAN (If / ElseIf / Else): Menentukan harga tiket berdasarkan hari
            string hari = cmbHari.SelectedItem.ToString();
            int hargaPerTiket = 50000;

            if (hari == "Senin - Kamis")
            {
                hargaPerTiket = 35000;
            }
            else if (hari == "Jumat")
            {
                hargaPerTiket = 40000;
            }
            else if (hari == "Sabtu - Minggu")
            {
                hargaPerTiket = 50000;
            }

            // Hitung total bayar awal
            double totalBayar = jumlahTiket * hargaPerTiket;

            // 4. PERCABANGAN TAMBAHAN: Diskon 10% jika beli 5 tiket atau lebih
            if (jumlahTiket >= 5)
            {
                totalBayar = totalBayar * 0.9;
                MessageBox.Show("Selamat! Anda mendapatkan diskon 10% karena membeli 5 tiket atau lebih.", "Diskon Diterapkan", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // 5. OUTPUT: Menampilkan hasil ke Label dan MessageBox
            lblTotal.Text = "Total Bayar : Rp " + totalBayar.ToString("N0");

            MessageBox.Show("Pemesanan Tiket Berhasil!\n\n" +
                            "Hari: " + hari + "\n" +
                            "Jumlah Tiket: " + jumlahTiket + "\n" +
                            "Total Bayar: Rp " + totalBayar.ToString("N0"),
                            "Rincian Pembayaran", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}