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
        lbl1 = New Label()
        lbl2 = New Label()
        Panel1 = New Panel()
        btn1 = New Button()
        btn2 = New Button()
        btn3 = New Button()
        cb = New CheckBox()
        lbl3 = New Label()
        lbl4 = New Label()
        lbl5 = New Label()
        lbl8 = New Label()
        NumericUpDown1 = New NumericUpDown()
        NumericUpDown2 = New NumericUpDown()
        cb2 = New CheckBox()
        lbl10 = New Label()
        lbl11 = New Label()
        Panel1.SuspendLayout()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lbl1
        ' 
        lbl1.AutoSize = True
        lbl1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl1.Location = New Point(34, 19)
        lbl1.Name = "lbl1"
        lbl1.Size = New Size(184, 28)
        lbl1.TabIndex = 0
        lbl1.Text = "Asisten Presentasi"
        ' 
        ' lbl2
        ' 
        lbl2.AutoSize = True
        lbl2.Font = New Font("Segoe UI", 10F)
        lbl2.Location = New Point(34, 56)
        lbl2.Name = "lbl2"
        lbl2.Size = New Size(343, 23)
        lbl2.TabIndex = 1
        lbl2.Text = "Jaga durasi tanpa meninggalkan slide anda."
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ActiveCaptionText
        Panel1.Controls.Add(lbl5)
        Panel1.Controls.Add(lbl4)
        Panel1.Controls.Add(lbl3)
        Panel1.Location = New Point(34, 124)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(500, 192)
        Panel1.TabIndex = 2
        ' 
        ' btn1
        ' 
        btn1.BackColor = SystemColors.HotTrack
        btn1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btn1.ForeColor = SystemColors.ButtonHighlight
        btn1.Location = New Point(34, 359)
        btn1.Name = "btn1"
        btn1.Size = New Size(343, 50)
        btn1.TabIndex = 4
        btn1.Text = "Mulai presentasi"
        btn1.UseVisualStyleBackColor = False
        ' 
        ' btn2
        ' 
        btn2.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btn2.Location = New Point(400, 359)
        btn2.Name = "btn2"
        btn2.Size = New Size(134, 50)
        btn2.TabIndex = 5
        btn2.Text = "Ulangi"
        btn2.UseVisualStyleBackColor = True
        ' 
        ' btn3
        ' 
        btn3.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btn3.Location = New Point(402, 424)
        btn3.Name = "btn3"
        btn3.Size = New Size(132, 51)
        btn3.TabIndex = 6
        btn3.Text = "Mode ringkas"
        btn3.UseVisualStyleBackColor = True
        ' 
        ' cb
        ' 
        cb.AutoSize = True
        cb.Location = New Point(34, 424)
        cb.Name = "cb"
        cb.Size = New Size(198, 24)
        cb.TabIndex = 7
        cb.Text = "Tetap di atas aplikasi lain"
        cb.UseVisualStyleBackColor = True
        ' 
        ' lbl3
        ' 
        lbl3.AutoSize = True
        lbl3.Font = New Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl3.ForeColor = SystemColors.ButtonHighlight
        lbl3.Location = New Point(152, 44)
        lbl3.Name = "lbl3"
        lbl3.Size = New Size(191, 81)
        lbl3.TabIndex = 8
        lbl3.Text = "05:00"
        ' 
        ' lbl4
        ' 
        lbl4.AutoSize = True
        lbl4.ForeColor = SystemColors.ButtonHighlight
        lbl4.Location = New Point(191, 15)
        lbl4.Name = "lbl4"
        lbl4.Size = New Size(109, 20)
        lbl4.TabIndex = 9
        lbl4.Text = "Siap presentasi"
        ' 
        ' lbl5
        ' 
        lbl5.AutoSize = True
        lbl5.ForeColor = SystemColors.ButtonHighlight
        lbl5.Location = New Point(119, 156)
        lbl5.Name = "lbl5"
        lbl5.Size = New Size(264, 20)
        lbl5.TabIndex = 10
        lbl5.Text = "Atur durasi, lalu mulai ketika anda siap"
        ' 
        ' lbl8
        ' 
        lbl8.AutoSize = True
        lbl8.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl8.Location = New Point(34, 474)
        lbl8.Name = "lbl8"
        lbl8.Size = New Size(130, 20)
        lbl8.TabIndex = 0
        lbl8.Text = "Durasi presentasi"
        ' 
        ' NumericUpDown1
        ' 
        NumericUpDown1.Location = New Point(68, 512)
        NumericUpDown1.Name = "NumericUpDown1"
        NumericUpDown1.Size = New Size(112, 27)
        NumericUpDown1.TabIndex = 8
        ' 
        ' NumericUpDown2
        ' 
        NumericUpDown2.Location = New Point(255, 512)
        NumericUpDown2.Name = "NumericUpDown2"
        NumericUpDown2.Size = New Size(110, 27)
        NumericUpDown2.TabIndex = 9
        ' 
        ' cb2
        ' 
        cb2.AutoSize = True
        cb2.Location = New Point(394, 515)
        cb2.Name = "cb2"
        cb2.Size = New Size(146, 24)
        cb2.TabIndex = 10
        cb2.Text = "bunyi saat selesai"
        cb2.UseVisualStyleBackColor = True
        ' 
        ' lbl10
        ' 
        lbl10.AutoSize = True
        lbl10.Location = New Point(32, 515)
        lbl10.Name = "lbl10"
        lbl10.Size = New Size(30, 20)
        lbl10.TabIndex = 11
        lbl10.Text = "Me"
        ' 
        ' lbl11
        ' 
        lbl11.AutoSize = True
        lbl11.Location = New Point(205, 516)
        lbl11.Name = "lbl11"
        lbl11.Size = New Size(44, 20)
        lbl11.TabIndex = 12
        lbl11.Text = "Detik"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(552, 739)
        Controls.Add(lbl11)
        Controls.Add(lbl10)
        Controls.Add(cb2)
        Controls.Add(NumericUpDown2)
        Controls.Add(NumericUpDown1)
        Controls.Add(lbl8)
        Controls.Add(cb)
        Controls.Add(btn3)
        Controls.Add(btn2)
        Controls.Add(btn1)
        Controls.Add(Panel1)
        Controls.Add(lbl2)
        Controls.Add(lbl1)
        Name = "Form1"
        Text = "Form1"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lbl1 As Label
    Friend WithEvents lbl2 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btn1 As Button
    Friend WithEvents btn2 As Button
    Friend WithEvents btn3 As Button
    Friend WithEvents cb As CheckBox
    Friend WithEvents lbl5 As Label
    Friend WithEvents lbl4 As Label
    Friend WithEvents lbl3 As Label
    Friend WithEvents lbl8 As Label
    Friend WithEvents NumericUpDown1 As NumericUpDown
    Friend WithEvents NumericUpDown2 As NumericUpDown
    Friend WithEvents cb2 As CheckBox
    Friend WithEvents lbl10 As Label
    Friend WithEvents lbl11 As Label

End Class
