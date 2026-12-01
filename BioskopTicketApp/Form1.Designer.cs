namespace BioskopTicketApp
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
            lblJudul = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtNama = new TextBox();
            txtJumlah = new TextBox();
            txtUsia = new TextBox();
            cmbJenisTiket = new ComboBox();
            btnHitung = new Button();
            btnReset = new Button();
            btnKeluar = new Button();
            lblSubtotal = new Label();
            label6 = new Label();
            lblBayar = new Label();
            lblDiskon = new Label();
            lblKategori = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            SuspendLayout();
            // 
            // lblJudul
            // 
            lblJudul.BackColor = SystemColors.Highlight;
            lblJudul.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJudul.ForeColor = SystemColors.ControlText;
            lblJudul.Location = new Point(25, 20);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(780, 50);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "PEMESANAN TIKET BIOSKOP";
            lblJudul.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(25, 100);
            label1.Name = "label1";
            label1.Size = new Size(135, 20);
            label1.TabIndex = 1;
            label1.Text = "Nama Pemesanan";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(25, 157);
            label2.Name = "label2";
            label2.Size = new Size(111, 20);
            label2.TabIndex = 2;
            label2.Text = "Usia Penonton";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(25, 209);
            label3.Name = "label3";
            label3.Size = new Size(99, 20);
            label3.TabIndex = 3;
            label3.Text = "Jumlah Tiket";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(25, 258);
            label4.Name = "label4";
            label4.Size = new Size(83, 20);
            label4.TabIndex = 4;
            label4.Text = "Jenis Tiket";
            label4.Click += label4_Click;
            // 
            // txtNama
            // 
            txtNama.Location = new Point(166, 100);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(125, 27);
            txtNama.TabIndex = 5;
            // 
            // txtJumlah
            // 
            txtJumlah.Location = new Point(166, 206);
            txtJumlah.Name = "txtJumlah";
            txtJumlah.Size = new Size(125, 27);
            txtJumlah.TabIndex = 6;
            // 
            // txtUsia
            // 
            txtUsia.Location = new Point(166, 157);
            txtUsia.Name = "txtUsia";
            txtUsia.Size = new Size(125, 27);
            txtUsia.TabIndex = 7;
            // 
            // cmbJenisTiket
            // 
            cmbJenisTiket.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbJenisTiket.FormattingEnabled = true;
            cmbJenisTiket.Location = new Point(163, 255);
            cmbJenisTiket.Name = "cmbJenisTiket";
            cmbJenisTiket.Size = new Size(250, 28);
            cmbJenisTiket.TabIndex = 8;
            // 
            // btnHitung
            // 
            btnHitung.BackColor = SystemColors.ActiveCaption;
            btnHitung.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHitung.Location = new Point(25, 305);
            btnHitung.Name = "btnHitung";
            btnHitung.Size = new Size(150, 45);
            btnHitung.TabIndex = 9;
            btnHitung.Text = "Hitung";
            btnHitung.UseVisualStyleBackColor = false;
            // 
            // btnReset
            // 
            btnReset.BackColor = SystemColors.GrayText;
            btnReset.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReset.Location = new Point(199, 305);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(120, 45);
            btnReset.TabIndex = 10;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            // 
            // btnKeluar
            // 
            btnKeluar.BackColor = SystemColors.MenuHighlight;
            btnKeluar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKeluar.Location = new Point(341, 305);
            btnKeluar.Name = "btnKeluar";
            btnKeluar.Size = new Size(120, 45);
            btnKeluar.TabIndex = 11;
            btnKeluar.Text = "Keluar";
            btnKeluar.UseVisualStyleBackColor = false;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtotal.Location = new Point(25, 430);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(68, 20);
            lblSubtotal.TabIndex = 12;
            lblSubtotal.Text = "Subtotal";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(25, 375);
            label6.Name = "label6";
            label6.Size = new Size(253, 41);
            label6.TabIndex = 13;
            label6.Text = "Hasil Pemesanan";
            label6.TextAlign = ContentAlignment.TopCenter;
            label6.Click += label6_Click;
            // 
            // lblBayar
            // 
            lblBayar.AutoSize = true;
            lblBayar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBayar.Location = new Point(25, 503);
            lblBayar.Name = "lblBayar";
            lblBayar.Size = new Size(49, 20);
            lblBayar.TabIndex = 14;
            lblBayar.Text = "Bayar";
            // 
            // lblDiskon
            // 
            lblDiskon.AutoSize = true;
            lblDiskon.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDiskon.Location = new Point(25, 468);
            lblDiskon.Name = "lblDiskon";
            lblDiskon.Size = new Size(57, 20);
            lblDiskon.TabIndex = 15;
            lblDiskon.Text = "Diskon";
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKategori.Location = new Point(25, 542);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(141, 20);
            lblKategori.TabIndex = 16;
            lblKategori.Text = "Kategori Penonton";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(213, 430);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 17;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(213, 468);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 18;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(213, 503);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 27);
            textBox4.TabIndex = 20;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(213, 542);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 21;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(832, 603);
            Controls.Add(textBox3);
            Controls.Add(textBox4);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(lblKategori);
            Controls.Add(lblDiskon);
            Controls.Add(lblBayar);
            Controls.Add(label6);
            Controls.Add(lblSubtotal);
            Controls.Add(btnKeluar);
            Controls.Add(btnReset);
            Controls.Add(btnHitung);
            Controls.Add(cmbJenisTiket);
            Controls.Add(txtUsia);
            Controls.Add(txtJumlah);
            Controls.Add(txtNama);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblJudul);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "APLIKASI PEMESANAN TIKET BIOSKOP";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblJudul;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtNama;
        private TextBox txtJumlah;
        private TextBox txtUsia;
        private ComboBox cmbJenisTiket;
        private Button btnHitung;
        private Button btnReset;
        private Button btnKeluar;
        private Label lblSubtotal;
        private Label label6;
        private Label lblBayar;
        private Label lblDiskon;
        private Label lblKategori;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox4;
        private TextBox textBox3;
    }
}
