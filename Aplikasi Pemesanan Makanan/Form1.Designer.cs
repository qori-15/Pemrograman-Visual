namespace Aplikasi_Pemesanan_Makanan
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
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblHarga = new System.Windows.Forms.Label();
            this.lblJumlah = new System.Windows.Forms.Label();
            this.grpMember = new System.Windows.Forms.GroupBox();
            this.rbNonMember = new System.Windows.Forms.RadioButton();
            this.rbMember = new System.Windows.Forms.RadioButton();
            this.btnHitung = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnKeluar = new System.Windows.Forms.Button();
            this.lblHasil = new System.Windows.Forms.Label();
            this.txtHasil = new System.Windows.Forms.TextBox();
            this.txtJumlah = new System.Windows.Forms.TextBox();
            this.grpMember.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblJudul
            // 
            this.lblJudul.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblJudul.Font = new System.Drawing.Font("Modern No. 20", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJudul.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblJudul.Location = new System.Drawing.Point(-90, 9);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(868, 96);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Aplikasi Pemesanan Makanan";
            this.lblJudul.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblHarga
            // 
            this.lblHarga.AutoSize = true;
            this.lblHarga.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblHarga.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHarga.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.lblHarga.Location = new System.Drawing.Point(197, 47);
            this.lblHarga.Name = "lblHarga";
            this.lblHarga.Size = new System.Drawing.Size(281, 22);
            this.lblHarga.TabIndex = 1;
            this.lblHarga.Text = "Harga Makanan : Rp.35000/ porsi";
            this.lblHarga.Click += new System.EventHandler(this.lblHarga_Click);
            // 
            // lblJumlah
            // 
            this.lblJumlah.BackColor = System.Drawing.Color.Silver;
            this.lblJumlah.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJumlah.Location = new System.Drawing.Point(-1, 105);
            this.lblJumlah.Name = "lblJumlah";
            this.lblJumlah.Size = new System.Drawing.Size(700, 650);
            this.lblJumlah.TabIndex = 2;
            this.lblJumlah.Text = "Jumlah Porsi :";
            // 
            // grpMember
            // 
            this.grpMember.Controls.Add(this.rbNonMember);
            this.grpMember.Controls.Add(this.rbMember);
            this.grpMember.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMember.Location = new System.Drawing.Point(16, 181);
            this.grpMember.Name = "grpMember";
            this.grpMember.Size = new System.Drawing.Size(200, 87);
            this.grpMember.TabIndex = 4;
            this.grpMember.TabStop = false;
            this.grpMember.Text = "Status Member";
            // 
            // rbNonMember
            // 
            this.rbNonMember.AutoSize = true;
            this.rbNonMember.Checked = true;
            this.rbNonMember.Font = new System.Drawing.Font("Modern No. 20", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbNonMember.Location = new System.Drawing.Point(6, 55);
            this.rbNonMember.Name = "rbNonMember";
            this.rbNonMember.Size = new System.Drawing.Size(110, 19);
            this.rbNonMember.TabIndex = 5;
            this.rbNonMember.TabStop = true;
            this.rbNonMember.Text = "Bukan Member";
            this.rbNonMember.UseVisualStyleBackColor = true;
            // 
            // rbMember
            // 
            this.rbMember.AutoSize = true;
            this.rbMember.Font = new System.Drawing.Font("Modern No. 20", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbMember.Location = new System.Drawing.Point(6, 30);
            this.rbMember.Name = "rbMember";
            this.rbMember.Size = new System.Drawing.Size(114, 19);
            this.rbMember.TabIndex = 5;
            this.rbMember.Text = "Ya,saya member";
            this.rbMember.UseVisualStyleBackColor = true;
            // 
            // btnHitung
            // 
            this.btnHitung.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnHitung.Font = new System.Drawing.Font("Modern No. 20", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHitung.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnHitung.Location = new System.Drawing.Point(16, 274);
            this.btnHitung.Name = "btnHitung";
            this.btnHitung.Size = new System.Drawing.Size(130, 50);
            this.btnHitung.TabIndex = 5;
            this.btnHitung.Text = "Hitung Total";
            this.btnHitung.UseVisualStyleBackColor = false;
            this.btnHitung.Click += new System.EventHandler(this.btnHitung_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnReset.Font = new System.Drawing.Font("Modern No. 20", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnReset.Location = new System.Drawing.Point(235, 274);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(130, 50);
            this.btnReset.TabIndex = 6;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            // 
            // btnKeluar
            // 
            this.btnKeluar.BackColor = System.Drawing.Color.Red;
            this.btnKeluar.Font = new System.Drawing.Font("Modern No. 20", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKeluar.Location = new System.Drawing.Point(451, 274);
            this.btnKeluar.Name = "btnKeluar";
            this.btnKeluar.Size = new System.Drawing.Size(130, 50);
            this.btnKeluar.TabIndex = 7;
            this.btnKeluar.Text = "Keluar";
            this.btnKeluar.UseVisualStyleBackColor = false;
            // 
            // lblHasil
            // 
            this.lblHasil.Font = new System.Drawing.Font("Modern No. 20", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHasil.Location = new System.Drawing.Point(0, 342);
            this.lblHasil.Name = "lblHasil";
            this.lblHasil.Size = new System.Drawing.Size(681, 275);
            this.lblHasil.TabIndex = 8;
            this.lblHasil.Text = "Rincian Pembayaran";
            // 
            // txtHasil
            // 
            this.txtHasil.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtHasil.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHasil.Location = new System.Drawing.Point(3, 364);
            this.txtHasil.Multiline = true;
            this.txtHasil.Name = "txtHasil";
            this.txtHasil.ReadOnly = true;
            this.txtHasil.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHasil.Size = new System.Drawing.Size(400, 220);
            this.txtHasil.TabIndex = 9;
            // 
            // txtJumlah
            // 
            this.txtJumlah.Location = new System.Drawing.Point(4, 137);
            this.txtJumlah.Name = "txtJumlah";
            this.txtJumlah.Size = new System.Drawing.Size(128, 22);
            this.txtJumlah.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(682, 603);
            this.Controls.Add(this.txtJumlah);
            this.Controls.Add(this.txtHasil);
            this.Controls.Add(this.lblHasil);
            this.Controls.Add(this.btnKeluar);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnHitung);
            this.Controls.Add(this.grpMember);
            this.Controls.Add(this.lblJumlah);
            this.Controls.Add(this.lblHarga);
            this.Controls.Add(this.lblJudul);
            this.Name = "Form1";
            this.Text = "Form1";
            this.grpMember.ResumeLayout(false);
            this.grpMember.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblHarga;
        private System.Windows.Forms.Label lblJumlah;
        private System.Windows.Forms.GroupBox grpMember;
        private System.Windows.Forms.RadioButton rbNonMember;
        private System.Windows.Forms.RadioButton rbMember;
        private System.Windows.Forms.Button btnHitung;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnKeluar;
        private System.Windows.Forms.Label lblHasil;
        private System.Windows.Forms.TextBox txtHasil;
        private System.Windows.Forms.TextBox txtJumlah;
    }
}

