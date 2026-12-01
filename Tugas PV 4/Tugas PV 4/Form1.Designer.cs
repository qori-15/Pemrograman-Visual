namespace Tugas_PV_4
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
            lblBerat = new Label();
            txtBerat = new TextBox();
            lbLayanan = new Label();
            cmbLayanan = new ComboBox();
            btnHitung = new Button();
            lblHasil = new Label();
            SuspendLayout();
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.BackColor = SystemColors.ButtonHighlight;
            lblJudul.Font = new Font("Bauhaus 93", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblJudul.Location = new Point(12, 9);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(214, 32);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Aplikasi Laundry";
            // 
            // lblBerat
            // 
            lblBerat.AutoSize = true;
            lblBerat.BackColor = SystemColors.ButtonHighlight;
            lblBerat.Font = new Font("Bauhaus 93", 10.2F, FontStyle.Underline, GraphicsUnit.Point, 0);
            lblBerat.Location = new Point(12, 69);
            lblBerat.Name = "lblBerat";
            lblBerat.Size = new Size(144, 19);
            lblBerat.TabIndex = 1;
            lblBerat.Text = "Berat Cucian (kg)";
            // 
            // txtBerat
            // 
            txtBerat.Location = new Point(164, 69);
            txtBerat.Name = "txtBerat";
            txtBerat.Size = new Size(34, 27);
            txtBerat.TabIndex = 2;
            // 
            // lbLayanan
            // 
            lbLayanan.AutoSize = true;
            lbLayanan.BackColor = SystemColors.ButtonHighlight;
            lbLayanan.Font = new Font("Bauhaus 93", 10.2F, FontStyle.Underline, GraphicsUnit.Point, 0);
            lbLayanan.Location = new Point(12, 109);
            lbLayanan.Name = "lbLayanan";
            lbLayanan.Size = new Size(110, 19);
            lbLayanan.TabIndex = 3;
            lbLayanan.Text = "Jenis Layanan";
            // 
            // cmbLayanan
            // 
            cmbLayanan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLayanan.FormattingEnabled = true;
            cmbLayanan.Location = new Point(164, 108);
            cmbLayanan.Name = "cmbLayanan";
            cmbLayanan.Size = new Size(73, 28);
            cmbLayanan.TabIndex = 4;
            // 
            // btnHitung
            // 
            btnHitung.Location = new Point(164, 155);
            btnHitung.Name = "btnHitung";
            btnHitung.Size = new Size(139, 29);
            btnHitung.TabIndex = 5;
            btnHitung.Text = "Hitung Biaya";
            btnHitung.UseVisualStyleBackColor = true;
            btnHitung.Click += btnHitung_Click;
            // 
            // lblHasil
            // 
            lblHasil.BackColor = SystemColors.ButtonHighlight;
            lblHasil.Font = new Font("Bauhaus 93", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHasil.Location = new Point(164, 187);
            lblHasil.Name = "lblHasil";
            lblHasil.Size = new Size(317, 128);
            lblHasil.TabIndex = 6;
            lblHasil.Text = "Hasil";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GrayText;
            ClientSize = new Size(582, 403);
            Controls.Add(lblHasil);
            Controls.Add(btnHitung);
            Controls.Add(cmbLayanan);
            Controls.Add(lbLayanan);
            Controls.Add(txtBerat);
            Controls.Add(lblBerat);
            Controls.Add(lblJudul);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LaundryKu";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblJudul;
        private Label lblBerat;
        private TextBox txtBerat;
        private Label lbLayanan;
        private ComboBox cmbLayanan;
        private Button btnHitung;
        private Label lblHasil;
    }
}
