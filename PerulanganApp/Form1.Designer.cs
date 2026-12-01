namespace PerulanganApp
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
            this.grpFor = new System.Windows.Forms.GroupBox();
            this.lblForInfo = new System.Windows.Forms.Label();
            this.btnFOR = new System.Windows.Forms.Button();
            this.grpWHILE = new System.Windows.Forms.GroupBox();
            this.lblBatas = new System.Windows.Forms.Label();
            this.txtBatas = new System.Windows.Forms.TextBox();
            this.grpFor.SuspendLayout();
            this.grpWHILE.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblJudul
            // 
            this.lblJudul.BackColor = System.Drawing.Color.Teal;
            this.lblJudul.Font = new System.Drawing.Font("Palatino Linotype", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJudul.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblJudul.Location = new System.Drawing.Point(-7, 0);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(800, 79);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "APLIKASI PERULANGAN VB.NET";
            this.lblJudul.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // grpFor
            // 
            this.grpFor.BackColor = System.Drawing.Color.Teal;
            this.grpFor.Controls.Add(this.btnFOR);
            this.grpFor.Controls.Add(this.lblForInfo);
            this.grpFor.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFor.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.grpFor.Location = new System.Drawing.Point(25, 105);
            this.grpFor.Name = "grpFor";
            this.grpFor.Size = new System.Drawing.Size(714, 161);
            this.grpFor.TabIndex = 1;
            this.grpFor.TabStop = false;
            this.grpFor.Text = "Perulangan FOR...NEXT";
            // 
            // lblForInfo
            // 
            this.lblForInfo.AutoSize = true;
            this.lblForInfo.Font = new System.Drawing.Font("MS Reference Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblForInfo.Location = new System.Drawing.Point(18, 28);
            this.lblForInfo.Name = "lblForInfo";
            this.lblForInfo.Size = new System.Drawing.Size(401, 16);
            this.lblForInfo.TabIndex = 0;
            this.lblForInfo.Text = "Menampilkan angka 1 sampai 10 dan Menghitung Jumlahnya";
            // 
            // btnFOR
            // 
            this.btnFOR.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnFOR.Font = new System.Drawing.Font("MS Reference Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFOR.Location = new System.Drawing.Point(21, 113);
            this.btnFOR.Name = "btnFOR";
            this.btnFOR.Size = new System.Drawing.Size(670, 42);
            this.btnFOR.TabIndex = 1;
            this.btnFOR.Text = "Jalankan FOR";
            this.btnFOR.UseVisualStyleBackColor = false;
            // 
            // grpWHILE
            // 
            this.grpWHILE.BackColor = System.Drawing.Color.Teal;
            this.grpWHILE.Controls.Add(this.txtBatas);
            this.grpWHILE.Controls.Add(this.lblBatas);
            this.grpWHILE.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpWHILE.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.grpWHILE.Location = new System.Drawing.Point(25, 307);
            this.grpWHILE.Name = "grpWHILE";
            this.grpWHILE.Size = new System.Drawing.Size(721, 176);
            this.grpWHILE.TabIndex = 2;
            this.grpWHILE.TabStop = false;
            this.grpWHILE.Text = "Perulangan WHILE...END WHILE";
            // 
            // lblBatas
            // 
            this.lblBatas.AutoSize = true;
            this.lblBatas.Font = new System.Drawing.Font("MS Reference Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBatas.Location = new System.Drawing.Point(17, 28);
            this.lblBatas.Name = "lblBatas";
            this.lblBatas.Size = new System.Drawing.Size(163, 16);
            this.lblBatas.TabIndex = 0;
            this.lblBatas.Text = "Masukkan batas angka:";
            // 
            // txtBatas
            // 
            this.txtBatas.Font = new System.Drawing.Font("MS Reference Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBatas.Location = new System.Drawing.Point(22, 47);
            this.txtBatas.Name = "txtBatas";
            this.txtBatas.Size = new System.Drawing.Size(670, 23);
            this.txtBatas.TabIndex = 1;
            this.txtBatas.Text = "10";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(782, 553);
            this.Controls.Add(this.grpWHILE);
            this.Controls.Add(this.grpFor);
            this.Controls.Add(this.lblJudul);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Aplikasi Perulangan VB.NET";
            this.grpFor.ResumeLayout(false);
            this.grpFor.PerformLayout();
            this.grpWHILE.ResumeLayout(false);
            this.grpWHILE.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.GroupBox grpFor;
        private System.Windows.Forms.Label lblForInfo;
        private System.Windows.Forms.Button btnFOR;
        private System.Windows.Forms.GroupBox grpWHILE;
        private System.Windows.Forms.TextBox txtBatas;
        private System.Windows.Forms.Label lblBatas;
    }
}

