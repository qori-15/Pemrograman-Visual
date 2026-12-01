namespace Perulangan_Array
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
            this.btnFOR = new System.Windows.Forms.Button();
            this.btnWhile = new System.Windows.Forms.Button();
            this.lstHasil = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // lblJudul
            // 
            this.lblJudul.AutoSize = true;
            this.lblJudul.BackColor = System.Drawing.Color.IndianRed;
            this.lblJudul.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJudul.Location = new System.Drawing.Point(208, 9);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(378, 32);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "PROGRAM PERULANGAN";
            // 
            // btnFOR
            // 
            this.btnFOR.BackColor = System.Drawing.Color.OrangeRed;
            this.btnFOR.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFOR.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnFOR.Location = new System.Drawing.Point(214, 99);
            this.btnFOR.Name = "btnFOR";
            this.btnFOR.Size = new System.Drawing.Size(111, 46);
            this.btnFOR.TabIndex = 1;
            this.btnFOR.Text = "Jalankan FOR";
            this.btnFOR.UseVisualStyleBackColor = false;
            // 
            // btnWhile
            // 
            this.btnWhile.BackColor = System.Drawing.Color.Gray;
            this.btnWhile.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWhile.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnWhile.Location = new System.Drawing.Point(466, 99);
            this.btnWhile.Name = "btnWhile";
            this.btnWhile.Size = new System.Drawing.Size(111, 46);
            this.btnWhile.TabIndex = 2;
            this.btnWhile.Text = "Jalankan While";
            this.btnWhile.UseVisualStyleBackColor = false;
            // 
            // lstHasil
            // 
            this.lstHasil.FormattingEnabled = true;
            this.lstHasil.ItemHeight = 16;
            this.lstHasil.Location = new System.Drawing.Point(29, 168);
            this.lstHasil.Name = "lstHasil";
            this.lstHasil.Size = new System.Drawing.Size(120, 84);
            this.lstHasil.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkRed;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lstHasil);
            this.Controls.Add(this.btnWhile);
            this.Controls.Add(this.btnFOR);
            this.Controls.Add(this.lblJudul);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Button btnFOR;
        private System.Windows.Forms.Button btnWhile;
        private System.Windows.Forms.ListBox lstHasil;
    }
}

