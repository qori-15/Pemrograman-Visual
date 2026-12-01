namespace ApkTiketBioskop
{
    partial class Form1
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblHari = new System.Windows.Forms.Label();
            this.cmbHari = new System.Windows.Forms.ComboBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtJumlah = new System.Windows.Forms.TextBox();
            this.btnHitung = new System.Windows.Forms.Button();
            this.lblJumlah = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblTitle.Font = new System.Drawing.Font("Mongolian Baiti", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblTitle.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblTitle.Location = new System.Drawing.Point(251, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(333, 56);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Aplikasi Pemesanan Tiket";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHari
            // 
            this.lblHari.AutoSize = true;
            this.lblHari.Location = new System.Drawing.Point(103, 103);
            this.lblHari.Name = "lblHari";
            this.lblHari.Size = new System.Drawing.Size(63, 16);
            this.lblHari.TabIndex = 1;
            this.lblHari.Text = "Pilih Hari:";
            // 
            // cmbHari
            // 
            this.cmbHari.FormattingEnabled = true;
            this.cmbHari.Items.AddRange(new object[] {
            "Senin - Kamis",
            "",
            "Jumat",
            "",
            "Sabtu - Minggu"});
            this.cmbHari.Location = new System.Drawing.Point(256, 100);
            this.cmbHari.Name = "cmbHari";
            this.cmbHari.Size = new System.Drawing.Size(121, 24);
            this.cmbHari.TabIndex = 2;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(103, 272);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(114, 16);
            this.lblTotal.TabIndex = 3;
            this.lblTotal.Text = "Total Bayar:  Rp 0";
            // 
            // txtJumlah
            // 
            this.txtJumlah.Location = new System.Drawing.Point(256, 155);
            this.txtJumlah.Name = "txtJumlah";
            this.txtJumlah.Size = new System.Drawing.Size(100, 22);
            this.txtJumlah.TabIndex = 4;
            // 
            // btnHitung
            // 
            this.btnHitung.Location = new System.Drawing.Point(256, 211);
            this.btnHitung.Name = "btnHitung";
            this.btnHitung.Size = new System.Drawing.Size(143, 34);
            this.btnHitung.TabIndex = 5;
            this.btnHitung.Text = "Hitung Total Bayar";
            this.btnHitung.UseVisualStyleBackColor = true;
            this.btnHitung.Click += new System.EventHandler(this.btnHitung_Click);
            // 
            // lblJumlah
            // 
            this.lblJumlah.AutoSize = true;
            this.lblJumlah.Location = new System.Drawing.Point(103, 155);
            this.lblJumlah.Name = "lblJumlah";
            this.lblJumlah.Size = new System.Drawing.Size(86, 16);
            this.lblJumlah.TabIndex = 6;
            this.lblJumlah.Text = "Jumlah Tiket:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblJumlah);
            this.Controls.Add(this.btnHitung);
            this.Controls.Add(this.txtJumlah);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.cmbHari);
            this.Controls.Add(this.lblHari);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHari;
        private System.Windows.Forms.ComboBox cmbHari;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtJumlah;
        private System.Windows.Forms.Button btnHitung;
        private System.Windows.Forms.Label lblJumlah;
    }
}

