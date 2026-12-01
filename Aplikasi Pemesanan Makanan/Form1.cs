using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace Aplikasi_Pemesanan_Makanan
{
    public partial class Form1 : Form
    {
        private const decimal HARGA_MAKANAN = 35000m;
        private const decimal DISKON_PORSI = 0.10m;
        private const decimal DISKON_MEMBER = 0.05m;
        private const decimal MAKS_DISKON = 0.15m;
        private const decimal BIAYA_LAYANAN = 0.05m;
        private const decimal ONGKIR = 10000m;

        private CultureInfo rupiah = new CultureInfo("id-ID");

        public Form1()
        {
            InitializeComponent();
        }

        private void lblHarga_Click(object sender, EventArgs e)
        {
        }

        private void btnHitung_Click(object sender, EventArgs e)
        {
            int jumlahPorsi;
            decimal subtotal;
            decimal diskonPersen = 0m;
            decimal diskon;
            decimal totalSetelahDiskon;
            decimal biayaLayanan;
            decimal ongkir;
            decimal totalBayar;
            bool isMember;

            if (!int.TryParse(txtJumlah.Text, out jumlahPorsi) || jumlahPorsi <= 0)
            {
                MessageBox.Show(
                    "Masukkan jumlah porsi berupa angka lebih dari 0!",
                    "Input Tidak Valid",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtJumlah.Focus();
                txtJumlah.SelectAll();
                return;
            }

            isMember = rbMember.Checked;

            subtotal = jumlahPorsi * HARGA_MAKANAN;

            if (jumlahPorsi >= 5)
            {
                diskonPersen += DISKON_PORSI;
            }

            if (isMember && subtotal >= 150000m)
            {
                diskonPersen += DISKON_MEMBER;
            }

            if (diskonPersen > MAKS_DISKON)
            {
                diskonPersen = MAKS_DISKON;
            }

            diskon = subtotal * diskonPersen;
            totalSetelahDiskon = subtotal - diskon;
            biayaLayanan = totalSetelahDiskon * BIAYA_LAYANAN;

            if (totalSetelahDiskon < 200000m)
            {
                ongkir = ONGKIR;
            }
            else
            {
                ongkir = 0m;
            }

            totalBayar = totalSetelahDiskon + biayaLayanan + ongkir;

            txtHasil.Text =
                "========== RINCIAN PEMBAYARAN ==========" +
                Environment.NewLine +
                Environment.NewLine +
                "Jumlah Porsi          : " + jumlahPorsi + " porsi" +
                Environment.NewLine +
                "Status Member         : " + (isMember ? "Member" : "Non-Member") +
                Environment.NewLine +
                "Harga per Porsi       : " + HARGA_MAKANAN.ToString("C0", rupiah) +
                Environment.NewLine +
                "Subtotal              : " + subtotal.ToString("C0", rupiah) +
                Environment.NewLine +
                "Diskon                : " + diskon.ToString("C0", rupiah) +
                Environment.NewLine +
                "Persentase Diskon     : " + (diskonPersen * 100).ToString("0") + "%" +
                Environment.NewLine +
                "Total Setelah Diskon : " + totalSetelahDiskon.ToString("C0", rupiah) +
                Environment.NewLine +
                "Biaya Layanan 5%      : " + biayaLayanan.ToString("C0", rupiah) +
                Environment.NewLine +
                "Ongkir                : " + ongkir.ToString("C0", rupiah) +
                Environment.NewLine +
                "------------------------------------------" +
                Environment.NewLine +
                "TOTAL BAYAR           : " + totalBayar.ToString("C0", rupiah);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtJumlah.Clear();
            txtHasil.Clear();
            rbNonMember.Checked = true;
            txtJumlah.Focus();
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            DialogResult jawaban = MessageBox.Show(
                "Apakah Anda yakin ingin keluar?",
                "Konfirmasi Keluar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (jawaban == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void txtJumlah_TextChanged(object sender, EventArgs e)
        {

        }
    }
}