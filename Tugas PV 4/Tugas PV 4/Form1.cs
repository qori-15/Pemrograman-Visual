namespace Tugas_PV_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbLayanan.Items.Add("Reguler");
            cmbLayanan.Items.Add("Express");
            cmbLayanan.Items.Add("Same Day");

            cmbLayanan.SelectedIndex = -1;
        }

        private void lbHasil_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnHitung_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtBerat.Text, out decimal berat))
            {
                MessageBox.Show(
                    "Berat cucian harus berupa angka!",
                    "Input Tidak Valid"
                );
                return;
            }
            if (berat <= 0 || berat > 100)
            {
                MessageBox.Show(
                    "Berat harus lebih dari 0 kg dan maksimal 100 kg!",
                    "Input Tidak Valid"
                );
                return;
            }
            if (cmbLayanan.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Silakan pilih jenis layanan!",
                    "Input Tidak Valid"
                );
                return;
            }
            decimal hargaPerKg;

            if (cmbLayanan.Text == "Reguler")
            {
                hargaPerKg = 7000;
            }
            else if (cmbLayanan.Text == "Express")
            {
                hargaPerKg = 12000;
            }
            else if (cmbLayanan.Text == "Same Day")
            {
                hargaPerKg = 18000;
            }
            else
            {
                MessageBox.Show("Jenis layanan tidak valid!");
                return;
            }
            decimal totalAwal = berat * hargaPerKg;
            decimal diskon;

            if (berat >= 5)
            {
                diskon = totalAwal * 0.10m;
            }
            else
            {
                diskon = 0;
            }

            decimal totalBayar = totalAwal - diskon;
        }
    }
}
