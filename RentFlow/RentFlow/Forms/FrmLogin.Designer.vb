Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmLogin
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        pnlBrandHero = New Panel()
        lblSloganHero = New Label()
        lblBrandHero = New Label()
        picLogo = New PictureBox()
        pnlLoginForm = New Panel()
        pnlCardLogin = New RoundedPanel()
        lblFooterForm = New Label()
        btnLogin = New RoundedButton()
        chkTampilkanPassword = New CheckBox()
        txtPassword = New ModernTextBox()
        lblPassword = New Label()
        txtUsername = New ModernTextBox()
        lblUsername = New Label()
        lblSubjudul = New Label()
        lblJudul = New Label()
        errLogin = New ErrorProvider(components)
        pnlBrandHero.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlLoginForm.SuspendLayout()
        pnlCardLogin.SuspendLayout()
        CType(errLogin, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlBrandHero
        ' 
        pnlBrandHero.BackColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        pnlBrandHero.Controls.Add(lblSloganHero)
        pnlBrandHero.Controls.Add(lblBrandHero)
        pnlBrandHero.Controls.Add(picLogo)
        pnlBrandHero.Dock = DockStyle.Left
        pnlBrandHero.Location = New Point(0, 0)
        pnlBrandHero.Margin = New Padding(3, 4, 3, 4)
        pnlBrandHero.Name = "pnlBrandHero"
        pnlBrandHero.Size = New Size(411, 693)
        pnlBrandHero.TabIndex = 0
        ' 
        ' lblSloganHero
        ' 
        lblSloganHero.AutoSize = True
        lblSloganHero.BackColor = Color.Transparent
        lblSloganHero.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblSloganHero.ForeColor = Color.FromArgb(CByte(217), CByte(154), CByte(69))
        lblSloganHero.Location = New Point(98, 75)
        lblSloganHero.Name = "lblSloganHero"
        lblSloganHero.Size = New Size(206, 20)
        lblSloganHero.TabIndex = 2
        lblSloganHero.Text = "Fleet & Rental Management"
        lblSloganHero.UseMnemonic = False
        ' 
        ' lblBrandHero
        ' 
        lblBrandHero.AutoSize = True
        lblBrandHero.BackColor = Color.Transparent
        lblBrandHero.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
        lblBrandHero.ForeColor = Color.White
        lblBrandHero.Location = New Point(96, 32)
        lblBrandHero.Name = "lblBrandHero"
        lblBrandHero.Size = New Size(150, 41)
        lblBrandHero.TabIndex = 1
        lblBrandHero.Text = "RentFlow"
        ' 
        ' picLogo
        ' 
        picLogo.BackColor = Color.Transparent
        picLogo.Location = New Point(30, 32)
        picLogo.Margin = New Padding(3, 4, 3, 4)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(57, 67)
        picLogo.SizeMode = PictureBoxSizeMode.Zoom
        picLogo.TabIndex = 0
        picLogo.TabStop = False
        ' 
        ' pnlLoginForm
        ' 
        pnlLoginForm.BackColor = Color.FromArgb(CByte(238), CByte(241), CByte(245))
        pnlLoginForm.Controls.Add(pnlCardLogin)
        pnlLoginForm.Dock = DockStyle.Fill
        pnlLoginForm.Location = New Point(411, 0)
        pnlLoginForm.Margin = New Padding(3, 4, 3, 4)
        pnlLoginForm.Name = "pnlLoginForm"
        pnlLoginForm.Size = New Size(549, 693)
        pnlLoginForm.TabIndex = 1
        ' 
        ' pnlCardLogin
        ' 
        pnlCardLogin.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlCardLogin.BackColor = Color.White
        pnlCardLogin.BorderColor = Color.FromArgb(CByte(216), CByte(222), CByte(230))
        pnlCardLogin.Controls.Add(lblFooterForm)
        pnlCardLogin.Controls.Add(btnLogin)
        pnlCardLogin.Controls.Add(chkTampilkanPassword)
        pnlCardLogin.Controls.Add(txtPassword)
        pnlCardLogin.Controls.Add(lblPassword)
        pnlCardLogin.Controls.Add(txtUsername)
        pnlCardLogin.Controls.Add(lblUsername)
        pnlCardLogin.Controls.Add(lblSubjudul)
        pnlCardLogin.Controls.Add(lblJudul)
        pnlCardLogin.CornerRadius = 14
        pnlCardLogin.Location = New Point(41, 61)
        pnlCardLogin.Margin = New Padding(3, 4, 3, 4)
        pnlCardLogin.Name = "pnlCardLogin"
        pnlCardLogin.Size = New Size(466, 571)
        pnlCardLogin.TabIndex = 0
        ' 
        ' lblFooterForm
        ' 
        lblFooterForm.Font = New Font("Segoe UI", 8F)
        lblFooterForm.ForeColor = Color.FromArgb(CByte(163), CByte(150), CByte(139))
        lblFooterForm.Location = New Point(37, 491)
        lblFooterForm.Name = "lblFooterForm"
        lblFooterForm.Size = New Size(393, 32)
        lblFooterForm.TabIndex = 8
        lblFooterForm.Text = "Tekan Enter untuk masuk  |  Ctrl+Alt+L untuk kunci layar"
        lblFooterForm.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        btnLogin.BorderColor = Color.Transparent
        btnLogin.Cursor = Cursors.Hand
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        btnLogin.ForeColor = Color.White
        btnLogin.IconChar = FontAwesome.Sharp.IconChar.RightToBracket
        btnLogin.IconColor = Color.White
        btnLogin.IconFont = FontAwesome.Sharp.IconFont.Auto
        btnLogin.IconSize = 18
        btnLogin.ImageAlign = ContentAlignment.MiddleLeft
        btnLogin.Location = New Point(37, 392)
        btnLogin.Margin = New Padding(3, 4, 3, 4)
        btnLogin.Name = "btnLogin"
        btnLogin.Padding = New Padding(110, 0, 0, 0)
        btnLogin.Size = New Size(393, 59)
        btnLogin.TabIndex = 7
        btnLogin.Text = "  Masuk Sistem"
        btnLogin.TextAlign = ContentAlignment.MiddleLeft
        btnLogin.TextImageRelation = TextImageRelation.ImageBeforeText
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' chkTampilkanPassword
        ' 
        chkTampilkanPassword.AutoSize = True
        chkTampilkanPassword.Cursor = Cursors.Hand
        chkTampilkanPassword.Font = New Font("Segoe UI", 8.75F)
        chkTampilkanPassword.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        chkTampilkanPassword.Location = New Point(37, 339)
        chkTampilkanPassword.Margin = New Padding(3, 4, 3, 4)
        chkTampilkanPassword.Name = "chkTampilkanPassword"
        chkTampilkanPassword.Size = New Size(165, 24)
        chkTampilkanPassword.TabIndex = 6
        chkTampilkanPassword.Text = "Tampilkan password"
        chkTampilkanPassword.UseVisualStyleBackColor = True
        ' 
        ' txtPassword
        ' 
        txtPassword.BackColor = Color.White
        txtPassword.BorderColor = Color.FromArgb(CByte(216), CByte(222), CByte(230))
        txtPassword.FocusBorderColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        txtPassword.Font = New Font("Segoe UI", 10F)
        txtPassword.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        txtPassword.IconChar = FontAwesome.Sharp.IconChar.Lock
        txtPassword.IconColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        txtPassword.Location = New Point(37, 269)
        txtPassword.Margin = New Padding(3, 4, 3, 4)
        txtPassword.MinimumSize = New Size(69, 40)
        txtPassword.Name = "txtPassword"
        txtPassword.PlaceholderText = "Masukkan password Anda"
        txtPassword.Size = New Size(393, 51)
        txtPassword.TabIndex = 5
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblPassword.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        lblPassword.Location = New Point(37, 240)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(76, 20)
        lblPassword.TabIndex = 4
        lblPassword.Text = "Password"
        ' 
        ' txtUsername
        ' 
        txtUsername.BackColor = Color.White
        txtUsername.BorderColor = Color.FromArgb(CByte(216), CByte(222), CByte(230))
        txtUsername.FocusBorderColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        txtUsername.Font = New Font("Segoe UI", 10F)
        txtUsername.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        txtUsername.IconChar = FontAwesome.Sharp.IconChar.User
        txtUsername.IconColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        txtUsername.Location = New Point(37, 171)
        txtUsername.Margin = New Padding(3, 4, 3, 4)
        txtUsername.MinimumSize = New Size(69, 40)
        txtUsername.Name = "txtUsername"
        txtUsername.PlaceholderText = "Masukkan username Anda"
        txtUsername.Size = New Size(393, 51)
        txtUsername.TabIndex = 3
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblUsername.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        lblUsername.Location = New Point(37, 136)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(80, 20)
        lblUsername.TabIndex = 2
        lblUsername.Text = "Username"
        ' 
        ' lblSubjudul
        ' 
        lblSubjudul.AutoSize = True
        lblSubjudul.Font = New Font("Segoe UI", 9F)
        lblSubjudul.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblSubjudul.Location = New Point(37, 87)
        lblSubjudul.Name = "lblSubjudul"
        lblSubjudul.Size = New Size(371, 20)
        lblSubjudul.TabIndex = 1
        lblSubjudul.Text = "Silakan masuk menggunakan akun Admin atau Petugas"
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 17F, FontStyle.Bold)
        lblJudul.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        lblJudul.Location = New Point(34, 40)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(188, 40)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Masuk Akun"
        ' 
        ' errLogin
        ' 
        errLogin.ContainerControl = Me
        ' 
        ' FrmLogin
        ' 
        AcceptButton = btnLogin
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(238), CByte(241), CByte(245))
        ClientSize = New Size(960, 693)
        Controls.Add(pnlLoginForm)
        Controls.Add(pnlBrandHero)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(3, 4, 3, 4)
        MaximizeBox = False
        Name = "FrmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "RentFlow - Login Sistem"
        pnlBrandHero.ResumeLayout(False)
        pnlBrandHero.PerformLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlLoginForm.ResumeLayout(False)
        pnlCardLogin.ResumeLayout(False)
        pnlCardLogin.PerformLayout()
        CType(errLogin, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)

    End Sub

    Friend WithEvents pnlBrandHero As System.Windows.Forms.Panel
    Friend WithEvents picLogo As System.Windows.Forms.PictureBox
    Friend WithEvents lblBrandHero As System.Windows.Forms.Label
    Friend WithEvents lblSloganHero As System.Windows.Forms.Label
    Friend WithEvents pnlLoginForm As System.Windows.Forms.Panel
    Friend WithEvents pnlCardLogin As Global.RentFlow.RoundedPanel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblSubjudul As System.Windows.Forms.Label
    Friend WithEvents lblUsername As System.Windows.Forms.Label
    Friend WithEvents txtUsername As Global.RentFlow.ModernTextBox
    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents txtPassword As Global.RentFlow.ModernTextBox
    Friend WithEvents chkTampilkanPassword As System.Windows.Forms.CheckBox
    Friend WithEvents btnLogin As Global.RentFlow.RoundedButton
    Friend WithEvents lblFooterForm As System.Windows.Forms.Label
    Friend WithEvents errLogin As System.Windows.Forms.ErrorProvider

End Class
