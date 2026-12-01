Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UcDashboard
    Inherits System.Windows.Forms.UserControl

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
        tlpKartuStatistik = New TableLayoutPanel()
        pnlKartuTotalUnit = New RoundedPanel()
        pnlIkonTotalUnit = New RoundedPanel()
        picTotalUnit = New FontAwesome.Sharp.IconPictureBox()
        lblSubTotalUnit = New Label()
        lblNilaiTotalUnit = New Label()
        lblJudulTotalUnit = New Label()
        pnlKartuTersedia = New RoundedPanel()
        pnlIkonTersedia = New RoundedPanel()
        picTersedia = New FontAwesome.Sharp.IconPictureBox()
        lblSubTersedia = New Label()
        lblNilaiTersedia = New Label()
        lblJudulTersedia = New Label()
        pnlKartuDisewa = New RoundedPanel()
        pnlIkonDisewa = New RoundedPanel()
        picDisewa = New FontAwesome.Sharp.IconPictureBox()
        lblSubDisewa = New Label()
        lblNilaiDisewa = New Label()
        lblJudulDisewa = New Label()
        pnlKartuPendapatan = New RoundedPanel()
        pnlIkonPendapatan = New RoundedPanel()
        picPendapatan = New FontAwesome.Sharp.IconPictureBox()
        lblSubPendapatan = New Label()
        lblNilaiPendapatan = New Label()
        lblJudulPendapatan = New Label()
        pnlGrafikContainer = New RoundedPanel()
        pnlGrafik = New RoundedPanel()
        pnlHeaderGrafik = New Panel()
        lblRingkasanGrafik = New Label()
        lblJudulGrafik = New Label()
        picJudulGrafik = New FontAwesome.Sharp.IconPictureBox()
        pnlSpacerTengah = New Panel()
        pnlTabelAktif = New RoundedPanel()
        dgvTransaksiAktif = New DataGridView()
        pnlHeaderTabelAktif = New Panel()
        btnRefreshDashboard = New RoundedButton()
        pnlBadgeTerlambat = New RoundedPanel()
        lblBadgeTerlambat = New Label()
        lblJudulTabelAktif = New Label()
        picJudulTabelAktif = New FontAwesome.Sharp.IconPictureBox()
        tlpKartuStatistik.SuspendLayout()
        pnlKartuTotalUnit.SuspendLayout()
        pnlIkonTotalUnit.SuspendLayout()
        CType(picTotalUnit, ComponentModel.ISupportInitialize).BeginInit()
        pnlKartuTersedia.SuspendLayout()
        pnlIkonTersedia.SuspendLayout()
        CType(picTersedia, ComponentModel.ISupportInitialize).BeginInit()
        pnlKartuDisewa.SuspendLayout()
        pnlIkonDisewa.SuspendLayout()
        CType(picDisewa, ComponentModel.ISupportInitialize).BeginInit()
        pnlKartuPendapatan.SuspendLayout()
        pnlIkonPendapatan.SuspendLayout()
        CType(picPendapatan, ComponentModel.ISupportInitialize).BeginInit()
        pnlGrafikContainer.SuspendLayout()
        pnlHeaderGrafik.SuspendLayout()
        CType(picJudulGrafik, ComponentModel.ISupportInitialize).BeginInit()
        pnlTabelAktif.SuspendLayout()
        CType(dgvTransaksiAktif, ComponentModel.ISupportInitialize).BeginInit()
        pnlHeaderTabelAktif.SuspendLayout()
        pnlBadgeTerlambat.SuspendLayout()
        CType(picJudulTabelAktif, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' tlpKartuStatistik
        ' 
        tlpKartuStatistik.ColumnCount = 4
        tlpKartuStatistik.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlpKartuStatistik.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlpKartuStatistik.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlpKartuStatistik.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        tlpKartuStatistik.Controls.Add(pnlKartuTotalUnit, 0, 0)
        tlpKartuStatistik.Controls.Add(pnlKartuTersedia, 1, 0)
        tlpKartuStatistik.Controls.Add(pnlKartuDisewa, 2, 0)
        tlpKartuStatistik.Controls.Add(pnlKartuPendapatan, 3, 0)
        tlpKartuStatistik.Dock = DockStyle.Top
        tlpKartuStatistik.Location = New Point(0, 0)
        tlpKartuStatistik.Margin = New Padding(3, 4, 3, 4)
        tlpKartuStatistik.Name = "tlpKartuStatistik"
        tlpKartuStatistik.Padding = New Padding(0, 0, 0, 13)
        tlpKartuStatistik.RowCount = 1
        tlpKartuStatistik.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpKartuStatistik.Size = New Size(1099, 139)
        tlpKartuStatistik.TabIndex = 0
        ' 
        ' pnlKartuTotalUnit
        ' 
        pnlKartuTotalUnit.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlKartuTotalUnit.BackColor = Color.White
        pnlKartuTotalUnit.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlKartuTotalUnit.Controls.Add(pnlIkonTotalUnit)
        pnlKartuTotalUnit.Controls.Add(lblSubTotalUnit)
        pnlKartuTotalUnit.Controls.Add(lblNilaiTotalUnit)
        pnlKartuTotalUnit.Controls.Add(lblJudulTotalUnit)
        pnlKartuTotalUnit.Dock = DockStyle.Fill
        pnlKartuTotalUnit.Location = New Point(0, 0)
        pnlKartuTotalUnit.Margin = New Padding(0, 0, 9, 0)
        pnlKartuTotalUnit.Name = "pnlKartuTotalUnit"
        pnlKartuTotalUnit.Size = New Size(265, 126)
        pnlKartuTotalUnit.TabIndex = 0
        ' 
        ' pnlIkonTotalUnit
        ' 
        pnlIkonTotalUnit.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlIkonTotalUnit.BackColor = Color.FromArgb(CByte(247), CByte(243), CByte(236))
        pnlIkonTotalUnit.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlIkonTotalUnit.BorderThickness = 0
        pnlIkonTotalUnit.Controls.Add(picTotalUnit)
        pnlIkonTotalUnit.CornerRadius = 19
        pnlIkonTotalUnit.Location = New Point(14, 37)
        pnlIkonTotalUnit.Margin = New Padding(3, 4, 3, 4)
        pnlIkonTotalUnit.Name = "pnlIkonTotalUnit"
        pnlIkonTotalUnit.Size = New Size(43, 51)
        pnlIkonTotalUnit.TabIndex = 3
        ' 
        ' picTotalUnit
        ' 
        picTotalUnit.BackColor = Color.FromArgb(CByte(247), CByte(243), CByte(236))
        picTotalUnit.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        picTotalUnit.IconChar = FontAwesome.Sharp.IconChar.Car
        picTotalUnit.IconColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        picTotalUnit.IconFont = FontAwesome.Sharp.IconFont.Auto
        picTotalUnit.IconSize = 21
        picTotalUnit.Location = New Point(11, 13)
        picTotalUnit.Margin = New Padding(3, 4, 3, 4)
        picTotalUnit.Name = "picTotalUnit"
        picTotalUnit.Size = New Size(21, 24)
        picTotalUnit.TabIndex = 0
        picTotalUnit.TabStop = False
        ' 
        ' lblSubTotalUnit
        ' 
        lblSubTotalUnit.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblSubTotalUnit.AutoEllipsis = True
        lblSubTotalUnit.Font = New Font("Segoe UI", 8F)
        lblSubTotalUnit.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblSubTotalUnit.Location = New Point(66, 88)
        lblSubTotalUnit.Name = "lblSubTotalUnit"
        lblSubTotalUnit.Size = New Size(186, 21)
        lblSubTotalUnit.TabIndex = 2
        lblSubTotalUnit.Text = "Total unit terdaftar"
        ' 
        ' lblNilaiTotalUnit
        ' 
        lblNilaiTotalUnit.AutoSize = True
        lblNilaiTotalUnit.Font = New Font("Segoe UI", 17F, FontStyle.Bold)
        lblNilaiTotalUnit.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        lblNilaiTotalUnit.Location = New Point(66, 40)
        lblNilaiTotalUnit.Name = "lblNilaiTotalUnit"
        lblNilaiTotalUnit.Size = New Size(34, 40)
        lblNilaiTotalUnit.TabIndex = 1
        lblNilaiTotalUnit.Text = "0"
        ' 
        ' lblJudulTotalUnit
        ' 
        lblJudulTotalUnit.AutoSize = True
        lblJudulTotalUnit.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblJudulTotalUnit.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblJudulTotalUnit.Location = New Point(66, 15)
        lblJudulTotalUnit.Name = "lblJudulTotalUnit"
        lblJudulTotalUnit.Size = New Size(104, 20)
        lblJudulTotalUnit.TabIndex = 0
        lblJudulTotalUnit.Text = "Total Armada"
        ' 
        ' pnlKartuTersedia
        ' 
        pnlKartuTersedia.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlKartuTersedia.BackColor = Color.White
        pnlKartuTersedia.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlKartuTersedia.Controls.Add(pnlIkonTersedia)
        pnlKartuTersedia.Controls.Add(lblSubTersedia)
        pnlKartuTersedia.Controls.Add(lblNilaiTersedia)
        pnlKartuTersedia.Controls.Add(lblJudulTersedia)
        pnlKartuTersedia.Dock = DockStyle.Fill
        pnlKartuTersedia.Location = New Point(279, 0)
        pnlKartuTersedia.Margin = New Padding(5, 0, 9, 0)
        pnlKartuTersedia.Name = "pnlKartuTersedia"
        pnlKartuTersedia.Size = New Size(260, 126)
        pnlKartuTersedia.TabIndex = 1
        ' 
        ' pnlIkonTersedia
        ' 
        pnlIkonTersedia.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlIkonTersedia.BackColor = Color.FromArgb(CByte(236), CByte(245), CByte(239))
        pnlIkonTersedia.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlIkonTersedia.BorderThickness = 0
        pnlIkonTersedia.Controls.Add(picTersedia)
        pnlIkonTersedia.CornerRadius = 19
        pnlIkonTersedia.Location = New Point(14, 37)
        pnlIkonTersedia.Margin = New Padding(3, 4, 3, 4)
        pnlIkonTersedia.Name = "pnlIkonTersedia"
        pnlIkonTersedia.Size = New Size(43, 51)
        pnlIkonTersedia.TabIndex = 3
        ' 
        ' picTersedia
        ' 
        picTersedia.BackColor = Color.FromArgb(CByte(236), CByte(245), CByte(239))
        picTersedia.ForeColor = Color.FromArgb(CByte(22), CByte(101), CByte(52))
        picTersedia.IconChar = FontAwesome.Sharp.IconChar.CheckCircle
        picTersedia.IconColor = Color.FromArgb(CByte(22), CByte(101), CByte(52))
        picTersedia.IconFont = FontAwesome.Sharp.IconFont.Auto
        picTersedia.IconSize = 21
        picTersedia.Location = New Point(11, 13)
        picTersedia.Margin = New Padding(3, 4, 3, 4)
        picTersedia.Name = "picTersedia"
        picTersedia.Size = New Size(21, 24)
        picTersedia.TabIndex = 0
        picTersedia.TabStop = False
        ' 
        ' lblSubTersedia
        ' 
        lblSubTersedia.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblSubTersedia.AutoEllipsis = True
        lblSubTersedia.Font = New Font("Segoe UI", 8F)
        lblSubTersedia.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblSubTersedia.Location = New Point(66, 88)
        lblSubTersedia.Name = "lblSubTersedia"
        lblSubTersedia.Size = New Size(181, 21)
        lblSubTersedia.TabIndex = 2
        lblSubTersedia.Text = "Siap disewakan hari ini"
        ' 
        ' lblNilaiTersedia
        ' 
        lblNilaiTersedia.AutoSize = True
        lblNilaiTersedia.Font = New Font("Segoe UI", 17F, FontStyle.Bold)
        lblNilaiTersedia.ForeColor = Color.FromArgb(CByte(22), CByte(101), CByte(52))
        lblNilaiTersedia.Location = New Point(66, 40)
        lblNilaiTersedia.Name = "lblNilaiTersedia"
        lblNilaiTersedia.Size = New Size(34, 40)
        lblNilaiTersedia.TabIndex = 1
        lblNilaiTersedia.Text = "0"
        ' 
        ' lblJudulTersedia
        ' 
        lblJudulTersedia.AutoSize = True
        lblJudulTersedia.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblJudulTersedia.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblJudulTersedia.Location = New Point(66, 15)
        lblJudulTersedia.Name = "lblJudulTersedia"
        lblJudulTersedia.Size = New Size(101, 20)
        lblJudulTersedia.TabIndex = 0
        lblJudulTersedia.Text = "Unit Tersedia"
        ' 
        ' pnlKartuDisewa
        ' 
        pnlKartuDisewa.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlKartuDisewa.BackColor = Color.White
        pnlKartuDisewa.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlKartuDisewa.Controls.Add(pnlIkonDisewa)
        pnlKartuDisewa.Controls.Add(lblSubDisewa)
        pnlKartuDisewa.Controls.Add(lblNilaiDisewa)
        pnlKartuDisewa.Controls.Add(lblJudulDisewa)
        pnlKartuDisewa.Dock = DockStyle.Fill
        pnlKartuDisewa.Location = New Point(553, 0)
        pnlKartuDisewa.Margin = New Padding(5, 0, 9, 0)
        pnlKartuDisewa.Name = "pnlKartuDisewa"
        pnlKartuDisewa.Size = New Size(260, 126)
        pnlKartuDisewa.TabIndex = 2
        ' 
        ' pnlIkonDisewa
        ' 
        pnlIkonDisewa.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlIkonDisewa.BackColor = Color.FromArgb(CByte(252), CByte(233), CByte(220))
        pnlIkonDisewa.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlIkonDisewa.BorderThickness = 0
        pnlIkonDisewa.Controls.Add(picDisewa)
        pnlIkonDisewa.CornerRadius = 19
        pnlIkonDisewa.Location = New Point(14, 37)
        pnlIkonDisewa.Margin = New Padding(3, 4, 3, 4)
        pnlIkonDisewa.Name = "pnlIkonDisewa"
        pnlIkonDisewa.Size = New Size(43, 51)
        pnlIkonDisewa.TabIndex = 3
        ' 
        ' picDisewa
        ' 
        picDisewa.BackColor = Color.FromArgb(CByte(252), CByte(233), CByte(220))
        picDisewa.ForeColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        picDisewa.IconChar = FontAwesome.Sharp.IconChar.Key
        picDisewa.IconColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        picDisewa.IconFont = FontAwesome.Sharp.IconFont.Auto
        picDisewa.IconSize = 21
        picDisewa.Location = New Point(11, 13)
        picDisewa.Margin = New Padding(3, 4, 3, 4)
        picDisewa.Name = "picDisewa"
        picDisewa.Size = New Size(21, 24)
        picDisewa.TabIndex = 0
        picDisewa.TabStop = False
        ' 
        ' lblSubDisewa
        ' 
        lblSubDisewa.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblSubDisewa.AutoEllipsis = True
        lblSubDisewa.Font = New Font("Segoe UI", 8F)
        lblSubDisewa.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblSubDisewa.Location = New Point(66, 88)
        lblSubDisewa.Name = "lblSubDisewa"
        lblSubDisewa.Size = New Size(181, 21)
        lblSubDisewa.TabIndex = 2
        lblSubDisewa.Text = "Proses sewa aktif"
        ' 
        ' lblNilaiDisewa
        ' 
        lblNilaiDisewa.AutoSize = True
        lblNilaiDisewa.Font = New Font("Segoe UI", 17F, FontStyle.Bold)
        lblNilaiDisewa.ForeColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        lblNilaiDisewa.Location = New Point(66, 40)
        lblNilaiDisewa.Name = "lblNilaiDisewa"
        lblNilaiDisewa.Size = New Size(34, 40)
        lblNilaiDisewa.TabIndex = 1
        lblNilaiDisewa.Text = "0"
        ' 
        ' lblJudulDisewa
        ' 
        lblJudulDisewa.AutoSize = True
        lblJudulDisewa.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblJudulDisewa.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblJudulDisewa.Location = New Point(66, 15)
        lblJudulDisewa.Name = "lblJudulDisewa"
        lblJudulDisewa.Size = New Size(114, 20)
        lblJudulDisewa.TabIndex = 0
        lblJudulDisewa.Text = "Sedang Disewa"
        ' 
        ' pnlKartuPendapatan
        ' 
        pnlKartuPendapatan.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlKartuPendapatan.BackColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        pnlKartuPendapatan.BorderColor = Color.FromArgb(CByte(61), CByte(46), CByte(36))
        pnlKartuPendapatan.Controls.Add(pnlIkonPendapatan)
        pnlKartuPendapatan.Controls.Add(lblSubPendapatan)
        pnlKartuPendapatan.Controls.Add(lblNilaiPendapatan)
        pnlKartuPendapatan.Controls.Add(lblJudulPendapatan)
        pnlKartuPendapatan.Dock = DockStyle.Fill
        pnlKartuPendapatan.Location = New Point(827, 0)
        pnlKartuPendapatan.Margin = New Padding(5, 0, 0, 0)
        pnlKartuPendapatan.Name = "pnlKartuPendapatan"
        pnlKartuPendapatan.Size = New Size(272, 126)
        pnlKartuPendapatan.TabIndex = 3
        ' 
        ' pnlIkonPendapatan
        ' 
        pnlIkonPendapatan.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlIkonPendapatan.BackColor = Color.FromArgb(CByte(48), CByte(32), CByte(22))
        pnlIkonPendapatan.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlIkonPendapatan.BorderThickness = 0
        pnlIkonPendapatan.Controls.Add(picPendapatan)
        pnlIkonPendapatan.CornerRadius = 19
        pnlIkonPendapatan.Location = New Point(14, 37)
        pnlIkonPendapatan.Margin = New Padding(3, 4, 3, 4)
        pnlIkonPendapatan.Name = "pnlIkonPendapatan"
        pnlIkonPendapatan.Size = New Size(43, 51)
        pnlIkonPendapatan.TabIndex = 3
        ' 
        ' picPendapatan
        ' 
        picPendapatan.BackColor = Color.FromArgb(CByte(48), CByte(32), CByte(22))
        picPendapatan.ForeColor = Color.FromArgb(CByte(217), CByte(154), CByte(69))
        picPendapatan.IconChar = FontAwesome.Sharp.IconChar.SackDollar
        picPendapatan.IconColor = Color.FromArgb(CByte(217), CByte(154), CByte(69))
        picPendapatan.IconFont = FontAwesome.Sharp.IconFont.Auto
        picPendapatan.IconSize = 21
        picPendapatan.Location = New Point(11, 13)
        picPendapatan.Margin = New Padding(3, 4, 3, 4)
        picPendapatan.Name = "picPendapatan"
        picPendapatan.Size = New Size(21, 24)
        picPendapatan.TabIndex = 0
        picPendapatan.TabStop = False
        ' 
        ' lblSubPendapatan
        ' 
        lblSubPendapatan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblSubPendapatan.AutoEllipsis = True
        lblSubPendapatan.Font = New Font("Segoe UI", 8F)
        lblSubPendapatan.ForeColor = Color.FromArgb(CByte(217), CByte(154), CByte(69))
        lblSubPendapatan.Location = New Point(66, 88)
        lblSubPendapatan.Name = "lblSubPendapatan"
        lblSubPendapatan.Size = New Size(194, 21)
        lblSubPendapatan.TabIndex = 2
        lblSubPendapatan.Text = "Akumulasi bulan berjalan"
        ' 
        ' lblNilaiPendapatan
        ' 
        lblNilaiPendapatan.AutoSize = True
        lblNilaiPendapatan.Font = New Font("Segoe UI", 14.5F, FontStyle.Bold)
        lblNilaiPendapatan.ForeColor = Color.White
        lblNilaiPendapatan.Location = New Point(66, 44)
        lblNilaiPendapatan.Name = "lblNilaiPendapatan"
        lblNilaiPendapatan.Size = New Size(68, 35)
        lblNilaiPendapatan.TabIndex = 1
        lblNilaiPendapatan.Text = "Rp 0"
        ' 
        ' lblJudulPendapatan
        ' 
        lblJudulPendapatan.AutoSize = True
        lblJudulPendapatan.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblJudulPendapatan.ForeColor = Color.FromArgb(CByte(228), CByte(219), CByte(210))
        lblJudulPendapatan.Location = New Point(66, 15)
        lblJudulPendapatan.Name = "lblJudulPendapatan"
        lblJudulPendapatan.Size = New Size(158, 20)
        lblJudulPendapatan.TabIndex = 0
        lblJudulPendapatan.Text = "Pendapatan Bulan Ini"
        ' 
        ' pnlGrafikContainer
        ' 
        pnlGrafikContainer.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlGrafikContainer.BackColor = Color.White
        pnlGrafikContainer.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlGrafikContainer.Controls.Add(pnlGrafik)
        pnlGrafikContainer.Controls.Add(pnlHeaderGrafik)
        pnlGrafikContainer.Dock = DockStyle.Top
        pnlGrafikContainer.Location = New Point(0, 139)
        pnlGrafikContainer.Margin = New Padding(3, 4, 3, 4)
        pnlGrafikContainer.Name = "pnlGrafikContainer"
        pnlGrafikContainer.Padding = New Padding(18, 13, 18, 13)
        pnlGrafikContainer.Size = New Size(1099, 341)
        pnlGrafikContainer.TabIndex = 1
        ' 
        ' pnlGrafik
        ' 
        pnlGrafik.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlGrafik.BackColor = Color.White
        pnlGrafik.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlGrafik.BorderThickness = 0
        pnlGrafik.CornerRadius = 0
        pnlGrafik.Dock = DockStyle.Fill
        pnlGrafik.Location = New Point(18, 48)
        pnlGrafik.Margin = New Padding(3, 4, 3, 4)
        pnlGrafik.Name = "pnlGrafik"
        pnlGrafik.Size = New Size(1063, 280)
        pnlGrafik.TabIndex = 1
        ' 
        ' pnlHeaderGrafik
        ' 
        pnlHeaderGrafik.BackColor = Color.White
        pnlHeaderGrafik.Controls.Add(lblRingkasanGrafik)
        pnlHeaderGrafik.Controls.Add(lblJudulGrafik)
        pnlHeaderGrafik.Controls.Add(picJudulGrafik)
        pnlHeaderGrafik.Dock = DockStyle.Top
        pnlHeaderGrafik.Location = New Point(18, 13)
        pnlHeaderGrafik.Margin = New Padding(3, 4, 3, 4)
        pnlHeaderGrafik.Name = "pnlHeaderGrafik"
        pnlHeaderGrafik.Size = New Size(1063, 35)
        pnlHeaderGrafik.TabIndex = 0
        ' 
        ' lblRingkasanGrafik
        ' 
        lblRingkasanGrafik.AutoSize = True
        lblRingkasanGrafik.Dock = DockStyle.Right
        lblRingkasanGrafik.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblRingkasanGrafik.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblRingkasanGrafik.Location = New Point(766, 0)
        lblRingkasanGrafik.Name = "lblRingkasanGrafik"
        lblRingkasanGrafik.Padding = New Padding(0, 3, 0, 0)
        lblRingkasanGrafik.Size = New Size(297, 23)
        lblRingkasanGrafik.TabIndex = 2
        lblRingkasanGrafik.Text = "Total 6 Bulan: Rp 0  |  Rata-rata: Rp 0/bln"
        lblRingkasanGrafik.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' lblJudulGrafik
        ' 
        lblJudulGrafik.AutoSize = True
        lblJudulGrafik.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        lblJudulGrafik.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        lblJudulGrafik.Location = New Point(27, 3)
        lblJudulGrafik.Name = "lblJudulGrafik"
        lblJudulGrafik.Size = New Size(451, 25)
        lblJudulGrafik.TabIndex = 1
        lblJudulGrafik.Text = "Grafik Pendapatan Sewa Bulanan (6 Bulan Terakhir)"
        ' 
        ' picJudulGrafik
        ' 
        picJudulGrafik.BackColor = Color.White
        picJudulGrafik.ForeColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        picJudulGrafik.IconChar = FontAwesome.Sharp.IconChar.ChartLine
        picJudulGrafik.IconColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        picJudulGrafik.IconFont = FontAwesome.Sharp.IconFont.Auto
        picJudulGrafik.IconSize = 21
        picJudulGrafik.Location = New Point(0, 4)
        picJudulGrafik.Margin = New Padding(3, 4, 3, 4)
        picJudulGrafik.Name = "picJudulGrafik"
        picJudulGrafik.Size = New Size(21, 24)
        picJudulGrafik.TabIndex = 0
        picJudulGrafik.TabStop = False
        ' 
        ' pnlSpacerTengah
        ' 
        pnlSpacerTengah.BackColor = Color.FromArgb(CByte(247), CByte(243), CByte(236))
        pnlSpacerTengah.Dock = DockStyle.Top
        pnlSpacerTengah.Location = New Point(0, 480)
        pnlSpacerTengah.Margin = New Padding(3, 4, 3, 4)
        pnlSpacerTengah.Name = "pnlSpacerTengah"
        pnlSpacerTengah.Size = New Size(1099, 16)
        pnlSpacerTengah.TabIndex = 2
        ' 
        ' pnlTabelAktif
        ' 
        pnlTabelAktif.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlTabelAktif.BackColor = Color.White
        pnlTabelAktif.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlTabelAktif.Controls.Add(dgvTransaksiAktif)
        pnlTabelAktif.Controls.Add(pnlHeaderTabelAktif)
        pnlTabelAktif.Dock = DockStyle.Top
        pnlTabelAktif.Location = New Point(0, 496)
        pnlTabelAktif.Margin = New Padding(3, 4, 3, 4)
        pnlTabelAktif.Name = "pnlTabelAktif"
        pnlTabelAktif.Padding = New Padding(18, 13, 18, 16)
        pnlTabelAktif.Size = New Size(1099, 507)
        pnlTabelAktif.TabIndex = 3
        ' 
        ' dgvTransaksiAktif
        ' 
        dgvTransaksiAktif.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTransaksiAktif.Dock = DockStyle.Fill
        dgvTransaksiAktif.Location = New Point(18, 61)
        dgvTransaksiAktif.Margin = New Padding(3, 4, 3, 4)
        dgvTransaksiAktif.Name = "dgvTransaksiAktif"
        dgvTransaksiAktif.RowHeadersWidth = 51
        dgvTransaksiAktif.Size = New Size(1063, 430)
        dgvTransaksiAktif.TabIndex = 1
        ' 
        ' pnlHeaderTabelAktif
        ' 
        pnlHeaderTabelAktif.BackColor = Color.White
        pnlHeaderTabelAktif.Controls.Add(btnRefreshDashboard)
        pnlHeaderTabelAktif.Controls.Add(pnlBadgeTerlambat)
        pnlHeaderTabelAktif.Controls.Add(lblJudulTabelAktif)
        pnlHeaderTabelAktif.Controls.Add(picJudulTabelAktif)
        pnlHeaderTabelAktif.Dock = DockStyle.Top
        pnlHeaderTabelAktif.Location = New Point(18, 13)
        pnlHeaderTabelAktif.Margin = New Padding(3, 4, 3, 4)
        pnlHeaderTabelAktif.Name = "pnlHeaderTabelAktif"
        pnlHeaderTabelAktif.Padding = New Padding(0, 0, 0, 8)
        pnlHeaderTabelAktif.Size = New Size(1063, 48)
        pnlHeaderTabelAktif.TabIndex = 0
        ' 
        ' btnRefreshDashboard
        ' 
        btnRefreshDashboard.BackColor = Color.White
        btnRefreshDashboard.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        btnRefreshDashboard.BorderThickness = 1
        btnRefreshDashboard.Cursor = Cursors.Hand
        btnRefreshDashboard.Dock = DockStyle.Right
        btnRefreshDashboard.FlatAppearance.BorderSize = 0
        btnRefreshDashboard.FlatStyle = FlatStyle.Flat
        btnRefreshDashboard.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnRefreshDashboard.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        btnRefreshDashboard.IconChar = FontAwesome.Sharp.IconChar.Refresh
        btnRefreshDashboard.IconColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        btnRefreshDashboard.IconFont = FontAwesome.Sharp.IconFont.Auto
        btnRefreshDashboard.IconSize = 14
        btnRefreshDashboard.ImageAlign = ContentAlignment.MiddleLeft
        btnRefreshDashboard.Location = New Point(956, 0)
        btnRefreshDashboard.Margin = New Padding(3, 4, 3, 4)
        btnRefreshDashboard.Name = "btnRefreshDashboard"
        btnRefreshDashboard.Padding = New Padding(9, 0, 2, 0)
        btnRefreshDashboard.Size = New Size(107, 40)
        btnRefreshDashboard.TabIndex = 3
        btnRefreshDashboard.Text = " Refresh"
        btnRefreshDashboard.TextImageRelation = TextImageRelation.ImageBeforeText
        btnRefreshDashboard.UseVisualStyleBackColor = False
        ' 
        ' pnlBadgeTerlambat
        ' 
        pnlBadgeTerlambat.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlBadgeTerlambat.BackColor = Color.FromArgb(CByte(250), CByte(238), CByte(238))
        pnlBadgeTerlambat.BorderColor = Color.FromArgb(CByte(232), CByte(194), CByte(194))
        pnlBadgeTerlambat.Controls.Add(lblBadgeTerlambat)
        pnlBadgeTerlambat.CornerRadius = 11
        pnlBadgeTerlambat.Location = New Point(357, 4)
        pnlBadgeTerlambat.Margin = New Padding(3, 4, 3, 4)
        pnlBadgeTerlambat.Name = "pnlBadgeTerlambat"
        pnlBadgeTerlambat.Size = New Size(110, 29)
        pnlBadgeTerlambat.TabIndex = 2
        pnlBadgeTerlambat.Visible = False
        ' 
        ' lblBadgeTerlambat
        ' 
        lblBadgeTerlambat.BackColor = Color.Transparent
        lblBadgeTerlambat.Dock = DockStyle.Fill
        lblBadgeTerlambat.Font = New Font("Segoe UI", 8F, FontStyle.Bold)
        lblBadgeTerlambat.ForeColor = Color.FromArgb(CByte(153), CByte(27), CByte(27))
        lblBadgeTerlambat.Location = New Point(0, 0)
        lblBadgeTerlambat.Name = "lblBadgeTerlambat"
        lblBadgeTerlambat.Size = New Size(110, 29)
        lblBadgeTerlambat.TabIndex = 0
        lblBadgeTerlambat.Text = "0 Terlambat"
        lblBadgeTerlambat.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblJudulTabelAktif
        ' 
        lblJudulTabelAktif.AutoSize = True
        lblJudulTabelAktif.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        lblJudulTabelAktif.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        lblJudulTabelAktif.Location = New Point(27, 5)
        lblJudulTabelAktif.Name = "lblJudulTabelAktif"
        lblJudulTabelAktif.Size = New Size(346, 25)
        lblJudulTabelAktif.TabIndex = 1
        lblJudulTabelAktif.Text = "Transaksi Aktif & Jadwal Pengembalian"
        lblJudulTabelAktif.UseMnemonic = False
        ' 
        ' picJudulTabelAktif
        ' 
        picJudulTabelAktif.BackColor = Color.White
        picJudulTabelAktif.ForeColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        picJudulTabelAktif.IconChar = FontAwesome.Sharp.IconChar.FileInvoiceDollar
        picJudulTabelAktif.IconColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        picJudulTabelAktif.IconFont = FontAwesome.Sharp.IconFont.Auto
        picJudulTabelAktif.IconSize = 21
        picJudulTabelAktif.Location = New Point(0, 7)
        picJudulTabelAktif.Margin = New Padding(3, 4, 3, 4)
        picJudulTabelAktif.Name = "picJudulTabelAktif"
        picJudulTabelAktif.Size = New Size(21, 24)
        picJudulTabelAktif.TabIndex = 0
        picJudulTabelAktif.TabStop = False
        ' 
        ' UcDashboard
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        BackColor = Color.FromArgb(CByte(247), CByte(243), CByte(236))
        Controls.Add(pnlTabelAktif)
        Controls.Add(pnlSpacerTengah)
        Controls.Add(pnlGrafikContainer)
        Controls.Add(tlpKartuStatistik)
        Margin = New Padding(3, 4, 3, 4)
        Name = "UcDashboard"
        Size = New Size(1099, 827)
        tlpKartuStatistik.ResumeLayout(False)
        pnlKartuTotalUnit.ResumeLayout(False)
        pnlKartuTotalUnit.PerformLayout()
        pnlIkonTotalUnit.ResumeLayout(False)
        CType(picTotalUnit, ComponentModel.ISupportInitialize).EndInit()
        pnlKartuTersedia.ResumeLayout(False)
        pnlKartuTersedia.PerformLayout()
        pnlIkonTersedia.ResumeLayout(False)
        CType(picTersedia, ComponentModel.ISupportInitialize).EndInit()
        pnlKartuDisewa.ResumeLayout(False)
        pnlKartuDisewa.PerformLayout()
        pnlIkonDisewa.ResumeLayout(False)
        CType(picDisewa, ComponentModel.ISupportInitialize).EndInit()
        pnlKartuPendapatan.ResumeLayout(False)
        pnlKartuPendapatan.PerformLayout()
        pnlIkonPendapatan.ResumeLayout(False)
        CType(picPendapatan, ComponentModel.ISupportInitialize).EndInit()
        pnlGrafikContainer.ResumeLayout(False)
        pnlHeaderGrafik.ResumeLayout(False)
        pnlHeaderGrafik.PerformLayout()
        CType(picJudulGrafik, ComponentModel.ISupportInitialize).EndInit()
        pnlTabelAktif.ResumeLayout(False)
        CType(dgvTransaksiAktif, ComponentModel.ISupportInitialize).EndInit()
        pnlHeaderTabelAktif.ResumeLayout(False)
        pnlHeaderTabelAktif.PerformLayout()
        pnlBadgeTerlambat.ResumeLayout(False)
        CType(picJudulTabelAktif, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)

    End Sub

    Friend WithEvents tlpKartuStatistik As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlKartuTotalUnit As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlIkonTotalUnit As Global.RentFlow.RoundedPanel
    Friend WithEvents picTotalUnit As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblSubTotalUnit As System.Windows.Forms.Label
    Friend WithEvents lblNilaiTotalUnit As System.Windows.Forms.Label
    Friend WithEvents lblJudulTotalUnit As System.Windows.Forms.Label
    Friend WithEvents pnlKartuTersedia As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlIkonTersedia As Global.RentFlow.RoundedPanel
    Friend WithEvents picTersedia As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblSubTersedia As System.Windows.Forms.Label
    Friend WithEvents lblNilaiTersedia As System.Windows.Forms.Label
    Friend WithEvents lblJudulTersedia As System.Windows.Forms.Label
    Friend WithEvents pnlKartuDisewa As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlIkonDisewa As Global.RentFlow.RoundedPanel
    Friend WithEvents picDisewa As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblSubDisewa As System.Windows.Forms.Label
    Friend WithEvents lblNilaiDisewa As System.Windows.Forms.Label
    Friend WithEvents lblJudulDisewa As System.Windows.Forms.Label
    Friend WithEvents pnlKartuPendapatan As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlIkonPendapatan As Global.RentFlow.RoundedPanel
    Friend WithEvents picPendapatan As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblSubPendapatan As System.Windows.Forms.Label
    Friend WithEvents lblNilaiPendapatan As System.Windows.Forms.Label
    Friend WithEvents lblJudulPendapatan As System.Windows.Forms.Label
    Friend WithEvents pnlGrafikContainer As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlGrafik As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlHeaderGrafik As System.Windows.Forms.Panel
    Friend WithEvents picJudulGrafik As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblJudulGrafik As System.Windows.Forms.Label
    Friend WithEvents lblRingkasanGrafik As System.Windows.Forms.Label
    Friend WithEvents pnlSpacerTengah As System.Windows.Forms.Panel
    Friend WithEvents pnlTabelAktif As Global.RentFlow.RoundedPanel
    Friend WithEvents dgvTransaksiAktif As System.Windows.Forms.DataGridView
    Friend WithEvents pnlHeaderTabelAktif As System.Windows.Forms.Panel
    Friend WithEvents picJudulTabelAktif As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents pnlBadgeTerlambat As Global.RentFlow.RoundedPanel
    Friend WithEvents lblBadgeTerlambat As System.Windows.Forms.Label
    Friend WithEvents btnRefreshDashboard As Global.RentFlow.RoundedButton
    Friend WithEvents lblJudulTabelAktif As System.Windows.Forms.Label

End Class
