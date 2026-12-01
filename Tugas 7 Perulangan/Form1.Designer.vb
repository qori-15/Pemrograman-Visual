<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblJudul = New Label()
        btnTampil = New Button()
        lstAngka = New ListBox()
        btnDoWhile = New Button()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.BackColor = Color.DarkKhaki
        lblJudul.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.Location = New Point(-30, 18)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(838, 48)
        lblJudul.TabIndex = 0
        lblJudul.Text = "PROGRAM PERULANGAN"
        lblJudul.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnTampil
        ' 
        btnTampil.AutoSize = True
        btnTampil.BackColor = Color.DarkBlue
        btnTampil.Font = New Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTampil.ForeColor = SystemColors.Control
        btnTampil.Location = New Point(216, 158)
        btnTampil.Name = "btnTampil"
        btnTampil.Size = New Size(169, 35)
        btnTampil.TabIndex = 1
        btnTampil.Text = "Tampilkan Angka"
        btnTampil.UseVisualStyleBackColor = False
        ' 
        ' lstAngka
        ' 
        lstAngka.BackColor = SystemColors.InfoText
        lstAngka.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lstAngka.ForeColor = SystemColors.Info
        lstAngka.FormattingEnabled = True
        lstAngka.Location = New Point(310, 218)
        lstAngka.Name = "lstAngka"
        lstAngka.Size = New Size(180, 264)
        lstAngka.TabIndex = 2
        ' 
        ' btnDoWhile
        ' 
        btnDoWhile.AutoSize = True
        btnDoWhile.BackColor = Color.Red
        btnDoWhile.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDoWhile.ForeColor = SystemColors.ControlLightLight
        btnDoWhile.Location = New Point(419, 160)
        btnDoWhile.Name = "btnDoWhile"
        btnDoWhile.Size = New Size(169, 33)
        btnDoWhile.TabIndex = 3
        btnDoWhile.Text = "Jalankan Do While"
        btnDoWhile.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 572)
        Controls.Add(btnDoWhile)
        Controls.Add(lstAngka)
        Controls.Add(btnTampil)
        Controls.Add(lblJudul)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents btnTampil As Button
    Friend WithEvents lstAngka As ListBox
    Friend WithEvents btnDoWhile As Button

End Class
