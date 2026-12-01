Option Strict On
Option Explicit On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UcReports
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
        pnlToolbar = New RoundedPanel()
        flpTombolAksi = New FlowLayoutPanel()
        btnTampilkanLaporan = New RoundedButton()
        btnExportExcel = New RoundedButton()
        flpFilterKiri = New FlowLayoutPanel()
        lblJenisLaporan = New Label()
        cboJenisLaporan = New ModernComboBox()
        lblDari = New Label()
        pnlDariTanggal = New RoundedPanel()
        pnlClipDari = New Panel()
        dtpDariTanggal = New DateTimePicker()
        lblSampai = New Label()
        pnlSampaiTanggal = New RoundedPanel()
        pnlClipSampai = New Panel()
        dtpSampaiTanggal = New DateTimePicker()
        pnlSpacerAtas = New Panel()
        tlpRingkasanLaporan = New TableLayoutPanel()
        pnlKartuPemasukan = New RoundedPanel()
        pnlIkonPemasukan = New RoundedPanel()
        picPemasukan = New FontAwesome.Sharp.IconPictureBox()
        lblSubPemasukan = New Label()
        lblTotalPemasukan = New Label()
        lblJudulPemasukan = New Label()
        pnlKartuPengeluaran = New RoundedPanel()
        pnlIkonPengeluaran = New RoundedPanel()
        picPengeluaran = New FontAwesome.Sharp.IconPictureBox()
        lblSubPengeluaran = New Label()
        lblTotalPengeluaran = New Label()
        lblJudulPengeluaran = New Label()
        pnlKartuLabaBersih = New RoundedPanel()
        pnlIkonLabaBersih = New RoundedPanel()
        picLabaBersih = New FontAwesome.Sharp.IconPictureBox()
        lblSubLabaBersih = New Label()
        lblLabaBersih = New Label()
        lblJudulLabaBersih = New Label()
        pnlGridContainer = New RoundedPanel()
        dgvLaporan = New DataGridView()
        pnlHeaderTabelLaporan = New Panel()
        lblRingkasanTabel = New Label()
        lblJudulTabelLaporan = New Label()
        picJudulTabelLaporan = New FontAwesome.Sharp.IconPictureBox()
        sfdExcel = New SaveFileDialog()
        pnlToolbar.SuspendLayout()
        flpTombolAksi.SuspendLayout()
        flpFilterKiri.SuspendLayout()
        pnlDariTanggal.SuspendLayout()
        pnlClipDari.SuspendLayout()
        pnlSampaiTanggal.SuspendLayout()
        pnlClipSampai.SuspendLayout()
        tlpRingkasanLaporan.SuspendLayout()
        pnlKartuPemasukan.SuspendLayout()
        pnlIkonPemasukan.SuspendLayout()
        CType(picPemasukan, ComponentModel.ISupportInitialize).BeginInit()
        pnlKartuPengeluaran.SuspendLayout()
        pnlIkonPengeluaran.SuspendLayout()
        CType(picPengeluaran, ComponentModel.ISupportInitialize).BeginInit()
        pnlKartuLabaBersih.SuspendLayout()
        pnlIkonLabaBersih.SuspendLayout()
        CType(picLabaBersih, ComponentModel.ISupportInitialize).BeginInit()
        pnlGridContainer.SuspendLayout()
        CType(dgvLaporan, ComponentModel.ISupportInitialize).BeginInit()
        pnlHeaderTabelLaporan.SuspendLayout()
        CType(picJudulTabelLaporan, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlToolbar
        ' 
        pnlToolbar.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlToolbar.BackColor = Color.White
        pnlToolbar.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlToolbar.Controls.Add(flpTombolAksi)
        pnlToolbar.Controls.Add(flpFilterKiri)
        pnlToolbar.Dock = DockStyle.Top
        pnlToolbar.Location = New Point(0, 0)
        pnlToolbar.Margin = New Padding(3, 4, 3, 4)
        pnlToolbar.Name = "pnlToolbar"
        pnlToolbar.Padding = New Padding(14, 8, 14, 8)
        pnlToolbar.Size = New Size(1120, 77)
        pnlToolbar.TabIndex = 0
        ' 
        ' flpTombolAksi
        ' 
        flpTombolAksi.AutoSize = True
        flpTombolAksi.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpTombolAksi.BackColor = Color.White
        flpTombolAksi.Controls.Add(btnTampilkanLaporan)
        flpTombolAksi.Controls.Add(btnExportExcel)
        flpTombolAksi.Dock = DockStyle.Right
        flpTombolAksi.Location = New Point(822, 8)
        flpTombolAksi.Margin = New Padding(0)
        flpTombolAksi.Name = "flpTombolAksi"
        flpTombolAksi.Padding = New Padding(0, 8, 0, 0)
        flpTombolAksi.Size = New Size(284, 61)
        flpTombolAksi.TabIndex = 1
        flpTombolAksi.WrapContents = False
        ' 
        ' btnTampilkanLaporan
        ' 
        btnTampilkanLaporan.BackColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        btnTampilkanLaporan.BorderColor = Color.Transparent
        btnTampilkanLaporan.Cursor = Cursors.Hand
        btnTampilkanLaporan.FlatAppearance.BorderSize = 0
        btnTampilkanLaporan.FlatStyle = FlatStyle.Flat
        btnTampilkanLaporan.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnTampilkanLaporan.ForeColor = Color.White
        btnTampilkanLaporan.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlassChart
        btnTampilkanLaporan.IconColor = Color.White
        btnTampilkanLaporan.IconFont = FontAwesome.Sharp.IconFont.Auto
        btnTampilkanLaporan.IconSize = 14
        btnTampilkanLaporan.ImageAlign = ContentAlignment.MiddleLeft
        btnTampilkanLaporan.Location = New Point(5, 8)
        btnTampilkanLaporan.Margin = New Padding(5, 0, 0, 0)
        btnTampilkanLaporan.Name = "btnTampilkanLaporan"
        btnTampilkanLaporan.Padding = New Padding(9, 0, 5, 0)
        btnTampilkanLaporan.Size = New Size(131, 45)
        btnTampilkanLaporan.TabIndex = 0
        btnTampilkanLaporan.Text = " Tampilkan"
        btnTampilkanLaporan.TextImageRelation = TextImageRelation.ImageBeforeText
        btnTampilkanLaporan.UseVisualStyleBackColor = False
        ' 
        ' btnExportExcel
        ' 
        btnExportExcel.BackColor = Color.White
        btnExportExcel.BorderColor = Color.FromArgb(CByte(198), CByte(223), CByte(206))
        btnExportExcel.BorderThickness = 1
        btnExportExcel.Cursor = Cursors.Hand
        btnExportExcel.FlatAppearance.BorderSize = 0
        btnExportExcel.FlatStyle = FlatStyle.Flat
        btnExportExcel.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnExportExcel.ForeColor = Color.FromArgb(CByte(22), CByte(101), CByte(52))
        btnExportExcel.IconChar = FontAwesome.Sharp.IconChar.FileExcel
        btnExportExcel.IconColor = Color.FromArgb(CByte(22), CByte(101), CByte(52))
        btnExportExcel.IconFont = FontAwesome.Sharp.IconFont.Auto
        btnExportExcel.IconSize = 14
        btnExportExcel.ImageAlign = ContentAlignment.MiddleLeft
        btnExportExcel.Location = New Point(141, 8)
        btnExportExcel.Margin = New Padding(5, 0, 0, 0)
        btnExportExcel.Name = "btnExportExcel"
        btnExportExcel.Padding = New Padding(9, 0, 5, 0)
        btnExportExcel.Size = New Size(143, 45)
        btnExportExcel.TabIndex = 1
        btnExportExcel.Text = " Export Excel"
        btnExportExcel.TextImageRelation = TextImageRelation.ImageBeforeText
        btnExportExcel.UseVisualStyleBackColor = False
        ' 
        ' flpFilterKiri
        ' 
        flpFilterKiri.AutoSize = True
        flpFilterKiri.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpFilterKiri.BackColor = Color.White
        flpFilterKiri.Controls.Add(lblJenisLaporan)
        flpFilterKiri.Controls.Add(cboJenisLaporan)
        flpFilterKiri.Controls.Add(lblDari)
        flpFilterKiri.Controls.Add(pnlDariTanggal)
        flpFilterKiri.Controls.Add(lblSampai)
        flpFilterKiri.Controls.Add(pnlSampaiTanggal)
        flpFilterKiri.Dock = DockStyle.Left
        flpFilterKiri.Location = New Point(14, 8)
        flpFilterKiri.Margin = New Padding(0)
        flpFilterKiri.Name = "flpFilterKiri"
        flpFilterKiri.Padding = New Padding(0, 8, 0, 0)
        flpFilterKiri.Size = New Size(728, 61)
        flpFilterKiri.TabIndex = 0
        flpFilterKiri.WrapContents = False
        ' 
        ' lblJenisLaporan
        ' 
        lblJenisLaporan.AutoSize = True
        lblJenisLaporan.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblJenisLaporan.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblJenisLaporan.Location = New Point(0, 19)
        lblJenisLaporan.Margin = New Padding(0, 11, 5, 0)
        lblJenisLaporan.Name = "lblJenisLaporan"
        lblJenisLaporan.Size = New Size(70, 20)
        lblJenisLaporan.TabIndex = 0
        lblJenisLaporan.Text = "Laporan:"
        ' 
        ' cboJenisLaporan
        ' 
        cboJenisLaporan.BackColor = Color.White
        cboJenisLaporan.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        cboJenisLaporan.FocusBorderColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        cboJenisLaporan.Font = New Font("Segoe UI", 9F)
        cboJenisLaporan.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        cboJenisLaporan.Items.AddRange(New Object() {"Rekap Pendapatan Sewa", "Rekap Pengeluaran & Servis", "Rekap Keterlambatan & Denda"})
        cboJenisLaporan.Location = New Point(75, 9)
        cboJenisLaporan.Margin = New Padding(0, 1, 11, 0)
        cboJenisLaporan.MinimumSize = New Size(69, 37)
        cboJenisLaporan.Name = "cboJenisLaporan"
        cboJenisLaporan.Size = New Size(231, 43)
        cboJenisLaporan.TabIndex = 1
        ' 
        ' lblDari
        ' 
        lblDari.AutoSize = True
        lblDari.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblDari.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblDari.Location = New Point(317, 19)
        lblDari.Margin = New Padding(0, 11, 5, 0)
        lblDari.Name = "lblDari"
        lblDari.Size = New Size(42, 20)
        lblDari.TabIndex = 2
        lblDari.Text = "Dari:"
        ' 
        ' pnlDariTanggal
        ' 
        pnlDariTanggal.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlDariTanggal.BackColor = Color.White
        pnlDariTanggal.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlDariTanggal.Controls.Add(pnlClipDari)
        pnlDariTanggal.CornerRadius = 8
        pnlDariTanggal.Location = New Point(364, 9)
        pnlDariTanggal.Margin = New Padding(0, 1, 11, 0)
        pnlDariTanggal.Name = "pnlDariTanggal"
        pnlDariTanggal.Size = New Size(142, 43)
        pnlDariTanggal.TabIndex = 3
        ' 
        ' pnlClipDari
        ' 
        pnlClipDari.BackColor = Color.White
        pnlClipDari.Controls.Add(dtpDariTanggal)
        pnlClipDari.Location = New Point(7, 8)
        pnlClipDari.Margin = New Padding(3, 4, 3, 4)
        pnlClipDari.Name = "pnlClipDari"
        pnlClipDari.Size = New Size(128, 27)
        pnlClipDari.TabIndex = 0
        ' 
        ' dtpDariTanggal
        ' 
        dtpDariTanggal.CalendarForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        dtpDariTanggal.CalendarTitleBackColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        dtpDariTanggal.CalendarTitleForeColor = Color.White
        dtpDariTanggal.CalendarTrailingForeColor = Color.FromArgb(CByte(163), CByte(150), CByte(139))
        dtpDariTanggal.CustomFormat = "dd/MM/yyyy"
        dtpDariTanggal.Font = New Font("Segoe UI", 9F)
        dtpDariTanggal.Format = DateTimePickerFormat.Custom
        dtpDariTanggal.Location = New Point(-2, -3)
        dtpDariTanggal.Margin = New Padding(3, 4, 3, 4)
        dtpDariTanggal.Name = "dtpDariTanggal"
        dtpDariTanggal.Size = New Size(132, 27)
        dtpDariTanggal.TabIndex = 0
        ' 
        ' lblSampai
        ' 
        lblSampai.AutoSize = True
        lblSampai.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblSampai.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblSampai.Location = New Point(517, 19)
        lblSampai.Margin = New Padding(0, 11, 5, 0)
        lblSampai.Name = "lblSampai"
        lblSampai.Size = New Size(64, 20)
        lblSampai.TabIndex = 4
        lblSampai.Text = "Sampai:"
        ' 
        ' pnlSampaiTanggal
        ' 
        pnlSampaiTanggal.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlSampaiTanggal.BackColor = Color.White
        pnlSampaiTanggal.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlSampaiTanggal.Controls.Add(pnlClipSampai)
        pnlSampaiTanggal.CornerRadius = 8
        pnlSampaiTanggal.Location = New Point(586, 9)
        pnlSampaiTanggal.Margin = New Padding(0, 1, 0, 0)
        pnlSampaiTanggal.Name = "pnlSampaiTanggal"
        pnlSampaiTanggal.Size = New Size(142, 43)
        pnlSampaiTanggal.TabIndex = 5
        ' 
        ' pnlClipSampai
        ' 
        pnlClipSampai.BackColor = Color.White
        pnlClipSampai.Controls.Add(dtpSampaiTanggal)
        pnlClipSampai.Location = New Point(7, 8)
        pnlClipSampai.Margin = New Padding(3, 4, 3, 4)
        pnlClipSampai.Name = "pnlClipSampai"
        pnlClipSampai.Size = New Size(128, 27)
        pnlClipSampai.TabIndex = 0
        ' 
        ' dtpSampaiTanggal
        ' 
        dtpSampaiTanggal.CalendarForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        dtpSampaiTanggal.CalendarTitleBackColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        dtpSampaiTanggal.CalendarTitleForeColor = Color.White
        dtpSampaiTanggal.CalendarTrailingForeColor = Color.FromArgb(CByte(163), CByte(150), CByte(139))
        dtpSampaiTanggal.CustomFormat = "dd/MM/yyyy"
        dtpSampaiTanggal.Font = New Font("Segoe UI", 9F)
        dtpSampaiTanggal.Format = DateTimePickerFormat.Custom
        dtpSampaiTanggal.Location = New Point(-2, -3)
        dtpSampaiTanggal.Margin = New Padding(3, 4, 3, 4)
        dtpSampaiTanggal.Name = "dtpSampaiTanggal"
        dtpSampaiTanggal.Size = New Size(132, 27)
        dtpSampaiTanggal.TabIndex = 0
        ' 
        ' pnlSpacerAtas
        ' 
        pnlSpacerAtas.BackColor = Color.FromArgb(CByte(247), CByte(243), CByte(236))
        pnlSpacerAtas.Dock = DockStyle.Top
        pnlSpacerAtas.Location = New Point(0, 77)
        pnlSpacerAtas.Margin = New Padding(3, 4, 3, 4)
        pnlSpacerAtas.Name = "pnlSpacerAtas"
        pnlSpacerAtas.Size = New Size(1120, 13)
        pnlSpacerAtas.TabIndex = 1
        ' 
        ' tlpRingkasanLaporan
        ' 
        tlpRingkasanLaporan.ColumnCount = 3
        tlpRingkasanLaporan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tlpRingkasanLaporan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tlpRingkasanLaporan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        tlpRingkasanLaporan.Controls.Add(pnlKartuPemasukan, 0, 0)
        tlpRingkasanLaporan.Controls.Add(pnlKartuPengeluaran, 1, 0)
        tlpRingkasanLaporan.Controls.Add(pnlKartuLabaBersih, 2, 0)
        tlpRingkasanLaporan.Dock = DockStyle.Top
        tlpRingkasanLaporan.Location = New Point(0, 90)
        tlpRingkasanLaporan.Margin = New Padding(3, 4, 3, 4)
        tlpRingkasanLaporan.Name = "tlpRingkasanLaporan"
        tlpRingkasanLaporan.Padding = New Padding(0, 0, 0, 13)
        tlpRingkasanLaporan.RowCount = 1
        tlpRingkasanLaporan.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpRingkasanLaporan.Size = New Size(1120, 139)
        tlpRingkasanLaporan.TabIndex = 2
        ' 
        ' pnlKartuPemasukan
        ' 
        pnlKartuPemasukan.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlKartuPemasukan.BackColor = Color.White
        pnlKartuPemasukan.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlKartuPemasukan.Controls.Add(pnlIkonPemasukan)
        pnlKartuPemasukan.Controls.Add(lblSubPemasukan)
        pnlKartuPemasukan.Controls.Add(lblTotalPemasukan)
        pnlKartuPemasukan.Controls.Add(lblJudulPemasukan)
        pnlKartuPemasukan.Dock = DockStyle.Fill
        pnlKartuPemasukan.Location = New Point(0, 0)
        pnlKartuPemasukan.Margin = New Padding(0, 0, 9, 0)
        pnlKartuPemasukan.Name = "pnlKartuPemasukan"
        pnlKartuPemasukan.Size = New Size(364, 126)
        pnlKartuPemasukan.TabIndex = 0
        ' 
        ' pnlIkonPemasukan
        ' 
        pnlIkonPemasukan.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlIkonPemasukan.BackColor = Color.FromArgb(CByte(236), CByte(245), CByte(239))
        pnlIkonPemasukan.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlIkonPemasukan.BorderThickness = 0
        pnlIkonPemasukan.Controls.Add(picPemasukan)
        pnlIkonPemasukan.CornerRadius = 19
        pnlIkonPemasukan.Location = New Point(16, 37)
        pnlIkonPemasukan.Margin = New Padding(3, 4, 3, 4)
        pnlIkonPemasukan.Name = "pnlIkonPemasukan"
        pnlIkonPemasukan.Size = New Size(43, 51)
        pnlIkonPemasukan.TabIndex = 3
        ' 
        ' picPemasukan
        ' 
        picPemasukan.BackColor = Color.FromArgb(CByte(236), CByte(245), CByte(239))
        picPemasukan.ForeColor = Color.FromArgb(CByte(22), CByte(101), CByte(52))
        picPemasukan.IconChar = FontAwesome.Sharp.IconChar.SackDollar
        picPemasukan.IconColor = Color.FromArgb(CByte(22), CByte(101), CByte(52))
        picPemasukan.IconFont = FontAwesome.Sharp.IconFont.Auto
        picPemasukan.IconSize = 21
        picPemasukan.Location = New Point(11, 13)
        picPemasukan.Margin = New Padding(3, 4, 3, 4)
        picPemasukan.Name = "picPemasukan"
        picPemasukan.Size = New Size(21, 24)
        picPemasukan.TabIndex = 0
        picPemasukan.TabStop = False
        ' 
        ' lblSubPemasukan
        ' 
        lblSubPemasukan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblSubPemasukan.AutoEllipsis = True
        lblSubPemasukan.Font = New Font("Segoe UI", 8F)
        lblSubPemasukan.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblSubPemasukan.Location = New Point(71, 88)
        lblSubPemasukan.Name = "lblSubPemasukan"
        lblSubPemasukan.Size = New Size(278, 21)
        lblSubPemasukan.TabIndex = 2
        lblSubPemasukan.Text = "0 pembayaran tercatat"
        ' 
        ' lblTotalPemasukan
        ' 
        lblTotalPemasukan.AutoSize = True
        lblTotalPemasukan.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        lblTotalPemasukan.ForeColor = Color.FromArgb(CByte(22), CByte(101), CByte(52))
        lblTotalPemasukan.Location = New Point(71, 41)
        lblTotalPemasukan.Name = "lblTotalPemasukan"
        lblTotalPemasukan.Size = New Size(75, 37)
        lblTotalPemasukan.TabIndex = 1
        lblTotalPemasukan.Text = "Rp 0"
        ' 
        ' lblJudulPemasukan
        ' 
        lblJudulPemasukan.AutoSize = True
        lblJudulPemasukan.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblJudulPemasukan.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblJudulPemasukan.Location = New Point(71, 15)
        lblJudulPemasukan.Name = "lblJudulPemasukan"
        lblJudulPemasukan.Size = New Size(197, 20)
        lblJudulPemasukan.TabIndex = 0
        lblJudulPemasukan.Text = "Total Pemasukan (Periode)"
        ' 
        ' pnlKartuPengeluaran
        ' 
        pnlKartuPengeluaran.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlKartuPengeluaran.BackColor = Color.White
        pnlKartuPengeluaran.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlKartuPengeluaran.Controls.Add(pnlIkonPengeluaran)
        pnlKartuPengeluaran.Controls.Add(lblSubPengeluaran)
        pnlKartuPengeluaran.Controls.Add(lblTotalPengeluaran)
        pnlKartuPengeluaran.Controls.Add(lblJudulPengeluaran)
        pnlKartuPengeluaran.Dock = DockStyle.Fill
        pnlKartuPengeluaran.Location = New Point(378, 0)
        pnlKartuPengeluaran.Margin = New Padding(5, 0, 9, 0)
        pnlKartuPengeluaran.Name = "pnlKartuPengeluaran"
        pnlKartuPengeluaran.Size = New Size(359, 126)
        pnlKartuPengeluaran.TabIndex = 1
        ' 
        ' pnlIkonPengeluaran
        ' 
        pnlIkonPengeluaran.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlIkonPengeluaran.BackColor = Color.FromArgb(CByte(250), CByte(238), CByte(238))
        pnlIkonPengeluaran.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlIkonPengeluaran.BorderThickness = 0
        pnlIkonPengeluaran.Controls.Add(picPengeluaran)
        pnlIkonPengeluaran.CornerRadius = 19
        pnlIkonPengeluaran.Location = New Point(16, 37)
        pnlIkonPengeluaran.Margin = New Padding(3, 4, 3, 4)
        pnlIkonPengeluaran.Name = "pnlIkonPengeluaran"
        pnlIkonPengeluaran.Size = New Size(43, 51)
        pnlIkonPengeluaran.TabIndex = 3
        ' 
        ' picPengeluaran
        ' 
        picPengeluaran.BackColor = Color.FromArgb(CByte(250), CByte(238), CByte(238))
        picPengeluaran.ForeColor = Color.FromArgb(CByte(153), CByte(27), CByte(27))
        picPengeluaran.IconChar = FontAwesome.Sharp.IconChar.Tools
        picPengeluaran.IconColor = Color.FromArgb(CByte(153), CByte(27), CByte(27))
        picPengeluaran.IconFont = FontAwesome.Sharp.IconFont.Auto
        picPengeluaran.IconSize = 21
        picPengeluaran.Location = New Point(11, 13)
        picPengeluaran.Margin = New Padding(3, 4, 3, 4)
        picPengeluaran.Name = "picPengeluaran"
        picPengeluaran.Size = New Size(21, 24)
        picPengeluaran.TabIndex = 0
        picPengeluaran.TabStop = False
        ' 
        ' lblSubPengeluaran
        ' 
        lblSubPengeluaran.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblSubPengeluaran.AutoEllipsis = True
        lblSubPengeluaran.Font = New Font("Segoe UI", 8F)
        lblSubPengeluaran.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblSubPengeluaran.Location = New Point(71, 88)
        lblSubPengeluaran.Name = "lblSubPengeluaran"
        lblSubPengeluaran.Size = New Size(272, 21)
        lblSubPengeluaran.TabIndex = 2
        lblSubPengeluaran.Text = "0 catatan biaya operasional"
        ' 
        ' lblTotalPengeluaran
        ' 
        lblTotalPengeluaran.AutoSize = True
        lblTotalPengeluaran.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        lblTotalPengeluaran.ForeColor = Color.FromArgb(CByte(220), CByte(38), CByte(38))
        lblTotalPengeluaran.Location = New Point(71, 41)
        lblTotalPengeluaran.Name = "lblTotalPengeluaran"
        lblTotalPengeluaran.Size = New Size(75, 37)
        lblTotalPengeluaran.TabIndex = 1
        lblTotalPengeluaran.Text = "Rp 0"
        ' 
        ' lblJudulPengeluaran
        ' 
        lblJudulPengeluaran.AutoSize = True
        lblJudulPengeluaran.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblJudulPengeluaran.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblJudulPengeluaran.Location = New Point(71, 15)
        lblJudulPengeluaran.Name = "lblJudulPengeluaran"
        lblJudulPengeluaran.Size = New Size(198, 20)
        lblJudulPengeluaran.TabIndex = 0
        lblJudulPengeluaran.Text = "Total Pengeluaran & Servis"
        lblJudulPengeluaran.UseMnemonic = False
        ' 
        ' pnlKartuLabaBersih
        ' 
        pnlKartuLabaBersih.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlKartuLabaBersih.BackColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        pnlKartuLabaBersih.BorderColor = Color.FromArgb(CByte(61), CByte(46), CByte(36))
        pnlKartuLabaBersih.Controls.Add(pnlIkonLabaBersih)
        pnlKartuLabaBersih.Controls.Add(lblSubLabaBersih)
        pnlKartuLabaBersih.Controls.Add(lblLabaBersih)
        pnlKartuLabaBersih.Controls.Add(lblJudulLabaBersih)
        pnlKartuLabaBersih.Dock = DockStyle.Fill
        pnlKartuLabaBersih.Location = New Point(751, 0)
        pnlKartuLabaBersih.Margin = New Padding(5, 0, 0, 0)
        pnlKartuLabaBersih.Name = "pnlKartuLabaBersih"
        pnlKartuLabaBersih.Size = New Size(369, 126)
        pnlKartuLabaBersih.TabIndex = 2
        ' 
        ' pnlIkonLabaBersih
        ' 
        pnlIkonLabaBersih.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlIkonLabaBersih.BackColor = Color.FromArgb(CByte(48), CByte(32), CByte(22))
        pnlIkonLabaBersih.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlIkonLabaBersih.BorderThickness = 0
        pnlIkonLabaBersih.Controls.Add(picLabaBersih)
        pnlIkonLabaBersih.CornerRadius = 19
        pnlIkonLabaBersih.Location = New Point(16, 37)
        pnlIkonLabaBersih.Margin = New Padding(3, 4, 3, 4)
        pnlIkonLabaBersih.Name = "pnlIkonLabaBersih"
        pnlIkonLabaBersih.Size = New Size(43, 51)
        pnlIkonLabaBersih.TabIndex = 3
        ' 
        ' picLabaBersih
        ' 
        picLabaBersih.BackColor = Color.FromArgb(CByte(48), CByte(32), CByte(22))
        picLabaBersih.ForeColor = Color.FromArgb(CByte(217), CByte(154), CByte(69))
        picLabaBersih.IconChar = FontAwesome.Sharp.IconChar.ChartLine
        picLabaBersih.IconColor = Color.FromArgb(CByte(217), CByte(154), CByte(69))
        picLabaBersih.IconFont = FontAwesome.Sharp.IconFont.Auto
        picLabaBersih.IconSize = 21
        picLabaBersih.Location = New Point(11, 13)
        picLabaBersih.Margin = New Padding(3, 4, 3, 4)
        picLabaBersih.Name = "picLabaBersih"
        picLabaBersih.Size = New Size(21, 24)
        picLabaBersih.TabIndex = 0
        picLabaBersih.TabStop = False
        ' 
        ' lblSubLabaBersih
        ' 
        lblSubLabaBersih.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblSubLabaBersih.AutoEllipsis = True
        lblSubLabaBersih.Font = New Font("Segoe UI", 8F)
        lblSubLabaBersih.ForeColor = Color.FromArgb(CByte(217), CByte(154), CByte(69))
        lblSubLabaBersih.Location = New Point(71, 88)
        lblSubLabaBersih.Name = "lblSubLabaBersih"
        lblSubLabaBersih.Size = New Size(282, 21)
        lblSubLabaBersih.TabIndex = 2
        lblSubLabaBersih.Text = "Margin bersih: 0%"
        ' 
        ' lblLabaBersih
        ' 
        lblLabaBersih.AutoSize = True
        lblLabaBersih.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        lblLabaBersih.ForeColor = Color.White
        lblLabaBersih.Location = New Point(71, 41)
        lblLabaBersih.Name = "lblLabaBersih"
        lblLabaBersih.Size = New Size(75, 37)
        lblLabaBersih.TabIndex = 1
        lblLabaBersih.Text = "Rp 0"
        ' 
        ' lblJudulLabaBersih
        ' 
        lblJudulLabaBersih.AutoSize = True
        lblJudulLabaBersih.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblJudulLabaBersih.ForeColor = Color.FromArgb(CByte(228), CByte(219), CByte(210))
        lblJudulLabaBersih.Location = New Point(71, 15)
        lblJudulLabaBersih.Name = "lblJudulLabaBersih"
        lblJudulLabaBersih.Size = New Size(238, 20)
        lblJudulLabaBersih.TabIndex = 0
        lblJudulLabaBersih.Text = "Laba Bersih (Pemasukan - Biaya)"
        ' 
        ' pnlGridContainer
        ' 
        pnlGridContainer.AccentLeftColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        pnlGridContainer.BackColor = Color.White
        pnlGridContainer.BorderColor = Color.FromArgb(CByte(229), CByte(216), CByte(198))
        pnlGridContainer.Controls.Add(dgvLaporan)
        pnlGridContainer.Controls.Add(pnlHeaderTabelLaporan)
        pnlGridContainer.Dock = DockStyle.Fill
        pnlGridContainer.Location = New Point(0, 229)
        pnlGridContainer.Margin = New Padding(3, 4, 3, 4)
        pnlGridContainer.Name = "pnlGridContainer"
        pnlGridContainer.Padding = New Padding(18, 13, 18, 16)
        pnlGridContainer.Size = New Size(1120, 598)
        pnlGridContainer.TabIndex = 3
        ' 
        ' dgvLaporan
        ' 
        dgvLaporan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvLaporan.Dock = DockStyle.Fill
        dgvLaporan.Location = New Point(18, 58)
        dgvLaporan.Margin = New Padding(3, 4, 3, 4)
        dgvLaporan.Name = "dgvLaporan"
        dgvLaporan.RowHeadersWidth = 51
        dgvLaporan.Size = New Size(1084, 524)
        dgvLaporan.TabIndex = 1
        ' 
        ' pnlHeaderTabelLaporan
        ' 
        pnlHeaderTabelLaporan.BackColor = Color.White
        pnlHeaderTabelLaporan.Controls.Add(lblRingkasanTabel)
        pnlHeaderTabelLaporan.Controls.Add(lblJudulTabelLaporan)
        pnlHeaderTabelLaporan.Controls.Add(picJudulTabelLaporan)
        pnlHeaderTabelLaporan.Dock = DockStyle.Top
        pnlHeaderTabelLaporan.Location = New Point(18, 13)
        pnlHeaderTabelLaporan.Margin = New Padding(3, 4, 3, 4)
        pnlHeaderTabelLaporan.Name = "pnlHeaderTabelLaporan"
        pnlHeaderTabelLaporan.Padding = New Padding(0, 0, 0, 8)
        pnlHeaderTabelLaporan.Size = New Size(1084, 45)
        pnlHeaderTabelLaporan.TabIndex = 0
        ' 
        ' lblRingkasanTabel
        ' 
        lblRingkasanTabel.AutoSize = True
        lblRingkasanTabel.Dock = DockStyle.Right
        lblRingkasanTabel.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblRingkasanTabel.ForeColor = Color.FromArgb(CByte(110), CByte(98), CByte(89))
        lblRingkasanTabel.Location = New Point(797, 0)
        lblRingkasanTabel.Name = "lblRingkasanTabel"
        lblRingkasanTabel.Padding = New Padding(0, 0, 0, 5)
        lblRingkasanTabel.Size = New Size(287, 25)
        lblRingkasanTabel.TabIndex = 2
        lblRingkasanTabel.Text = "Menampilkan 0 data  |  Total tabel: Rp 0"
        lblRingkasanTabel.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' lblJudulTabelLaporan
        ' 
        lblJudulTabelLaporan.AutoSize = True
        lblJudulTabelLaporan.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        lblJudulTabelLaporan.ForeColor = Color.FromArgb(CByte(33), CByte(24), CByte(18))
        lblJudulTabelLaporan.Location = New Point(27, 4)
        lblJudulTabelLaporan.Name = "lblJudulTabelLaporan"
        lblJudulTabelLaporan.Size = New Size(288, 25)
        lblJudulTabelLaporan.TabIndex = 1
        lblJudulTabelLaporan.Text = "Rincian Rekap Pendapatan Sewa"
        lblJudulTabelLaporan.UseMnemonic = False
        ' 
        ' picJudulTabelLaporan
        ' 
        picJudulTabelLaporan.BackColor = Color.White
        picJudulTabelLaporan.ForeColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        picJudulTabelLaporan.IconChar = FontAwesome.Sharp.IconChar.FileInvoiceDollar
        picJudulTabelLaporan.IconColor = Color.FromArgb(CByte(201), CByte(75), CByte(39))
        picJudulTabelLaporan.IconFont = FontAwesome.Sharp.IconFont.Auto
        picJudulTabelLaporan.IconSize = 21
        picJudulTabelLaporan.Location = New Point(0, 5)
        picJudulTabelLaporan.Margin = New Padding(3, 4, 3, 4)
        picJudulTabelLaporan.Name = "picJudulTabelLaporan"
        picJudulTabelLaporan.Size = New Size(21, 24)
        picJudulTabelLaporan.TabIndex = 0
        picJudulTabelLaporan.TabStop = False
        ' 
        ' sfdExcel
        ' 
        sfdExcel.Filter = "Excel Workbook|*.xlsx"
        sfdExcel.Title = "Simpan Laporan Excel RentFlow"
        ' 
        ' UcReports
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(247), CByte(243), CByte(236))
        Controls.Add(pnlGridContainer)
        Controls.Add(tlpRingkasanLaporan)
        Controls.Add(pnlSpacerAtas)
        Controls.Add(pnlToolbar)
        Margin = New Padding(3, 4, 3, 4)
        Name = "UcReports"
        Size = New Size(1120, 827)
        pnlToolbar.ResumeLayout(False)
        pnlToolbar.PerformLayout()
        flpTombolAksi.ResumeLayout(False)
        flpFilterKiri.ResumeLayout(False)
        flpFilterKiri.PerformLayout()
        pnlDariTanggal.ResumeLayout(False)
        pnlClipDari.ResumeLayout(False)
        pnlSampaiTanggal.ResumeLayout(False)
        pnlClipSampai.ResumeLayout(False)
        tlpRingkasanLaporan.ResumeLayout(False)
        pnlKartuPemasukan.ResumeLayout(False)
        pnlKartuPemasukan.PerformLayout()
        pnlIkonPemasukan.ResumeLayout(False)
        CType(picPemasukan, ComponentModel.ISupportInitialize).EndInit()
        pnlKartuPengeluaran.ResumeLayout(False)
        pnlKartuPengeluaran.PerformLayout()
        pnlIkonPengeluaran.ResumeLayout(False)
        CType(picPengeluaran, ComponentModel.ISupportInitialize).EndInit()
        pnlKartuLabaBersih.ResumeLayout(False)
        pnlKartuLabaBersih.PerformLayout()
        pnlIkonLabaBersih.ResumeLayout(False)
        CType(picLabaBersih, ComponentModel.ISupportInitialize).EndInit()
        pnlGridContainer.ResumeLayout(False)
        CType(dgvLaporan, ComponentModel.ISupportInitialize).EndInit()
        pnlHeaderTabelLaporan.ResumeLayout(False)
        pnlHeaderTabelLaporan.PerformLayout()
        CType(picJudulTabelLaporan, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)

    End Sub

    Friend WithEvents pnlToolbar As Global.RentFlow.RoundedPanel
    Friend WithEvents flpFilterKiri As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents flpTombolAksi As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnTampilkanLaporan As Global.RentFlow.RoundedButton
    Friend WithEvents btnExportExcel As Global.RentFlow.RoundedButton
    Friend WithEvents pnlSampaiTanggal As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlClipSampai As System.Windows.Forms.Panel
    Friend WithEvents dtpSampaiTanggal As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblSampai As System.Windows.Forms.Label
    Friend WithEvents pnlDariTanggal As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlClipDari As System.Windows.Forms.Panel
    Friend WithEvents dtpDariTanggal As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblDari As System.Windows.Forms.Label
    Friend WithEvents cboJenisLaporan As Global.RentFlow.ModernComboBox
    Friend WithEvents lblJenisLaporan As System.Windows.Forms.Label
    Friend WithEvents pnlSpacerAtas As System.Windows.Forms.Panel
    Friend WithEvents tlpRingkasanLaporan As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlKartuPemasukan As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlIkonPemasukan As Global.RentFlow.RoundedPanel
    Friend WithEvents picPemasukan As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblSubPemasukan As System.Windows.Forms.Label
    Friend WithEvents lblTotalPemasukan As System.Windows.Forms.Label
    Friend WithEvents lblJudulPemasukan As System.Windows.Forms.Label
    Friend WithEvents pnlKartuPengeluaran As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlIkonPengeluaran As Global.RentFlow.RoundedPanel
    Friend WithEvents picPengeluaran As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblSubPengeluaran As System.Windows.Forms.Label
    Friend WithEvents lblTotalPengeluaran As System.Windows.Forms.Label
    Friend WithEvents lblJudulPengeluaran As System.Windows.Forms.Label
    Friend WithEvents pnlKartuLabaBersih As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlIkonLabaBersih As Global.RentFlow.RoundedPanel
    Friend WithEvents picLabaBersih As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblSubLabaBersih As System.Windows.Forms.Label
    Friend WithEvents lblLabaBersih As System.Windows.Forms.Label
    Friend WithEvents lblJudulLabaBersih As System.Windows.Forms.Label
    Friend WithEvents pnlGridContainer As Global.RentFlow.RoundedPanel
    Friend WithEvents pnlHeaderTabelLaporan As System.Windows.Forms.Panel
    Friend WithEvents picJudulTabelLaporan As FontAwesome.Sharp.IconPictureBox
    Friend WithEvents lblJudulTabelLaporan As System.Windows.Forms.Label
    Friend WithEvents lblRingkasanTabel As System.Windows.Forms.Label
    Friend WithEvents dgvLaporan As System.Windows.Forms.DataGridView
    Friend WithEvents sfdExcel As System.Windows.Forms.SaveFileDialog

End Class
