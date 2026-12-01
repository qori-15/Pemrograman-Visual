Option Strict On
Option Explicit On

Imports System.Data
Imports Npgsql
Imports NpgsqlTypes

Public Class FrmRentalDialog
    Private sedangMemuatData As Boolean = False
    Private kamusTarifKendaraan As New Dictionary(Of Integer, Decimal)()
    Private kamusTarifSopir As New Dictionary(Of Integer, Decimal)()
    Private durasiHari As Integer = 1
    Private tarifHarian As Decimal = 0D
    Private tarifSopirHarian As Decimal = 0D
    Private kodePromoTerpasang As String = String.Empty
    Private judulPromoTerpasang As String = String.Empty
    Private tipeDiskonPromo As String = String.Empty
    Private nilaiPromoTerpasang As Decimal = 0D
    Private minDurasiPromo As Integer = 1
    Private nominalDiskon As Decimal = 0D
    Private totalBiaya As Decimal = 0D
    Private nominalDp As Decimal = 0D
    Private sisaTagihan As Decimal = 0D
    Private preselectVehicleId As Integer = 0
    Private preselectTanggalMulai As DateTime? = Nothing

    Public Sub New()
        MyBase.New()
        InitializeComponent()
    End Sub

    Public Sub New(vehicleIdAwal As Integer, tanggalMulaiAwal As DateTime)
        Me.New()
        Me.preselectVehicleId = vehicleIdAwal
        Me.preselectTanggalMulai = tanggalMulaiAwal.Date
    End Sub

    Private Sub FrmRentalDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnSimpan
        Me.CancelButton = btnBatal
        btnSimpan.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnBatal.FlatAppearance.MouseOverBackColor = ModTheme.ColorNeutralHover
        btnTambahPelangganCepat.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentSoft
        btnTerapkanPromo.FlatAppearance.MouseOverBackColor = ModTheme.ColorBackground
        Dim tipTambahPelanggan As New ToolTip()
        tipTambahPelanggan.SetToolTip(btnTambahPelangganCepat, "Tambah pelanggan baru secara cepat")
        errRental.Clear()
        sedangMemuatData = True

        Dim tanggalAwalDefault As DateTime = If(preselectTanggalMulai.HasValue, preselectTanggalMulai.Value.Date, DateTime.Today)
        dtpTanggalMulai.Value = tanggalAwalDefault
        dtpTanggalSelesai.Value = tanggalAwalDefault.AddDays(1)
        txtJumlahDp.Text = "0"
        cboMetodeBayar.SelectedIndex = 0
        txtKodePromo.Text = String.Empty
        LepasPromoTerpasang(False)

        ModHelper.PastikanSkemaSopirSiap()
        ModHelper.PastikanSkemaPromoSiap()

        BuatKodeSewaOtomatis()
        MuatDaftarPelanggan()
        MuatDaftarKendaraan()
        MuatDaftarSopir()

        If preselectVehicleId > 0 Then
            cboKendaraan.SelectedValue = preselectVehicleId
        End If

        chkPakaiSopir.Checked = False
        cboSopir.Enabled = False
        sedangMemuatData = False
        HitungRingkasanBiaya()
        ModTheme.SesuaikanDialogDenganLayar(Me, True)
    End Sub

    Private Sub BuatKodeSewaOtomatis()
        Try
            Dim prefix As String = $"RNT-{DateTime.Today:yyyyMM}-"
            Dim sql As String = "SELECT COALESCE(MAX(CAST(RIGHT(rental_code, 3) AS INT)), 0) FROM rentals WHERE rental_code LIKE @prefix;"
            Dim objMax As Object = ModDatabase.ExecuteScalar(sql, New List(Of NpgsqlParameter) From {
                New NpgsqlParameter("@prefix", prefix & "%")
            })
            Dim urutan As Integer = ModHelper.ToSafeInteger(objMax) + 1
            lblKodeSewa.Text = $"{prefix}{urutan:D3}"
        Catch
            lblKodeSewa.Text = $"RNT-{DateTime.Today:yyyyMM}-001"
        End Try
    End Sub

    Private Sub MuatDaftarPelanggan()
        Try
            Dim sql As String = "SELECT customer_id, (full_name || ' - ' || identity_number) AS display_name FROM customers ORDER BY full_name ASC;"
            Dim dt As DataTable = ModDatabase.ExecuteQuery(sql)
            cboPelanggan.DisplayMember = "display_name"
            cboPelanggan.ValueMember = "customer_id"
            cboPelanggan.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar pelanggan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub MuatDaftarKendaraan()
        Try
            Dim idSebelumnya As Integer = 0
            If cboKendaraan.SelectedValue IsNot Nothing AndAlso TypeOf cboKendaraan.SelectedValue Is Integer Then
                idSebelumnya = Convert.ToInt32(cboKendaraan.SelectedValue)
            End If

            Dim tglMulai As DateTime = dtpTanggalMulai.Value.Date
            Dim tglSelesai As DateTime = If(dtpTanggalSelesai.Value.Date < tglMulai, tglMulai, dtpTanggalSelesai.Value.Date)

            kamusTarifKendaraan.Clear()
            Dim sql As String = "SELECT v.vehicle_id, v.plate_number, v.brand, v.model, v.daily_rate, v.status " &
                                "FROM vehicles v " &
                                "WHERE v.status <> 'Maintenance' " &
                                "AND NOT EXISTS (" &
                                "    SELECT 1 FROM rentals r " &
                                "    WHERE r.vehicle_id = v.vehicle_id " &
                                "    AND r.status IN ('Reserved', 'Active') " &
                                "    AND r.start_date <= @endDate AND r.end_date >= @startDate" &
                                ") " &
                                "ORDER BY CASE v.status WHEN 'Available' THEN 1 WHEN 'Reserved' THEN 2 WHEN 'Rented' THEN 3 ELSE 4 END ASC, v.plate_number ASC;"
            Dim params As New List(Of NpgsqlParameter) From {
                New NpgsqlParameter("@startDate", NpgsqlDbType.Date) With {.Value = DateOnly.FromDateTime(tglMulai)},
                New NpgsqlParameter("@endDate", NpgsqlDbType.Date) With {.Value = DateOnly.FromDateTime(tglSelesai)}
            }
            Dim dt As DataTable = ModDatabase.ExecuteQuery(sql, params)
            dt.Columns.Add("display_name", GetType(String))

            Dim masihTersedia As Boolean = False
            For Each row As DataRow In dt.Rows
                Dim idUnit As Integer = ModHelper.ToSafeInteger(row("vehicle_id"))
                Dim plat As String = Convert.ToString(row("plate_number"))
                Dim merek As String = Convert.ToString(row("brand"))
                Dim model As String = Convert.ToString(row("model"))
                Dim tarif As Decimal = ModHelper.ToSafeDecimal(row("daily_rate"))
                Dim statusUnit As String = Convert.ToString(row("status"))

                If idUnit = idSebelumnya Then
                    masihTersedia = True
                End If

                kamusTarifKendaraan(idUnit) = tarif
                row("display_name") = $"{plat} - {merek} {model} ({ModHelper.FormatRupiah(tarif)}/hari) [{statusUnit}]"
            Next

            cboKendaraan.DisplayMember = "display_name"
            cboKendaraan.ValueMember = "vehicle_id"
            cboKendaraan.DataSource = dt

            If masihTersedia AndAlso idSebelumnya > 0 Then
                cboKendaraan.SelectedValue = idSebelumnya
            ElseIf dt.Rows.Count > 0 Then
                cboKendaraan.SelectedIndex = 0
            Else
                cboKendaraan.SelectedIndex = -1
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar kendaraan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub MuatDaftarSopir()
        Try
            Dim idSebelumnya As Integer = 0
            If cboSopir.SelectedValue IsNot Nothing AndAlso TypeOf cboSopir.SelectedValue Is Integer Then
                idSebelumnya = Convert.ToInt32(cboSopir.SelectedValue)
            End If

            Dim tglMulai As DateTime = dtpTanggalMulai.Value.Date
            Dim tglSelesai As DateTime = If(dtpTanggalSelesai.Value.Date < tglMulai, tglMulai, dtpTanggalSelesai.Value.Date)

            kamusTarifSopir.Clear()
            Dim sql As String = "SELECT d.driver_id, d.full_name, d.license_number, d.daily_rate, d.status " &
                                "FROM drivers d " &
                                "WHERE d.status <> 'Inactive' " &
                                "AND NOT EXISTS (" &
                                "    SELECT 1 FROM rentals r " &
                                "    WHERE r.driver_id = d.driver_id " &
                                "    AND r.status IN ('Reserved', 'Active') " &
                                "    AND r.start_date <= @endDate AND r.end_date >= @startDate" &
                                ") " &
                                "ORDER BY CASE d.status WHEN 'Available' THEN 1 ELSE 2 END ASC, d.full_name ASC;"
            Dim params As New List(Of NpgsqlParameter) From {
                New NpgsqlParameter("@startDate", NpgsqlDbType.Date) With {.Value = DateOnly.FromDateTime(tglMulai)},
                New NpgsqlParameter("@endDate", NpgsqlDbType.Date) With {.Value = DateOnly.FromDateTime(tglSelesai)}
            }
            Dim dt As DataTable = ModDatabase.ExecuteQuery(sql, params)
            dt.Columns.Add("display_name", GetType(String))

            Dim masihTersedia As Boolean = False
            For Each row As DataRow In dt.Rows
                Dim idSopir As Integer = ModHelper.ToSafeInteger(row("driver_id"))
                Dim nama As String = Convert.ToString(row("full_name"))
                Dim tarif As Decimal = ModHelper.ToSafeDecimal(row("daily_rate"))
                Dim statusSopir As String = Convert.ToString(row("status"))

                If idSopir = idSebelumnya Then
                    masihTersedia = True
                End If

                kamusTarifSopir(idSopir) = tarif
                row("display_name") = $"{nama} ({ModHelper.FormatRupiah(tarif)}/hr) [{statusSopir}]"
            Next

            cboSopir.DisplayMember = "display_name"
            cboSopir.ValueMember = "driver_id"
            cboSopir.DataSource = dt

            If masihTersedia AndAlso idSebelumnya > 0 Then
                cboSopir.SelectedValue = idSebelumnya
            ElseIf dt.Rows.Count > 0 Then
                cboSopir.SelectedIndex = 0
            Else
                cboSopir.SelectedIndex = -1
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar sopir:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PerbaruiPilihanSesuaiTanggal()
        sedangMemuatData = True
        Try
            MuatDaftarKendaraan()
            MuatDaftarSopir()
        Finally
            sedangMemuatData = False
        End Try
        HitungRingkasanBiaya()
    End Sub

    Private Sub cboKendaraan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboKendaraan.SelectedIndexChanged
        If sedangMemuatData OrElse cboKendaraan.SelectedValue Is Nothing OrElse Not (TypeOf cboKendaraan.SelectedValue Is Integer) Then
            Return
        End If
        HitungRingkasanBiaya()
    End Sub

    Private Sub chkPakaiSopir_CheckedChanged(sender As Object, e As EventArgs) Handles chkPakaiSopir.CheckedChanged
        cboSopir.Enabled = chkPakaiSopir.Checked
        If sedangMemuatData Then Return
        HitungRingkasanBiaya()
    End Sub

    Private Sub cboSopir_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSopir.SelectedIndexChanged
        If sedangMemuatData Then Return
        HitungRingkasanBiaya()
    End Sub

    Private Sub dtpTanggalMulai_ValueChanged(sender As Object, e As EventArgs) Handles dtpTanggalMulai.ValueChanged
        If sedangMemuatData Then Return
        PerbaruiPilihanSesuaiTanggal()
    End Sub

    Private Sub dtpTanggalSelesai_ValueChanged(sender As Object, e As EventArgs) Handles dtpTanggalSelesai.ValueChanged
        If sedangMemuatData Then Return
        PerbaruiPilihanSesuaiTanggal()
    End Sub

    Private Sub txtJumlahDp_TextChanged(sender As Object, e As EventArgs) Handles txtJumlahDp.TextChanged
        If sedangMemuatData Then Return
        HitungRingkasanBiaya()
    End Sub

    Private Sub txtKodePromo_TextChanged(sender As Object, e As EventArgs) Handles txtKodePromo.TextChanged
        If sedangMemuatData Then Return
        Dim teksInput As String = txtKodePromo.Text.Trim().ToUpperInvariant()
        If Not String.IsNullOrEmpty(kodePromoTerpasang) AndAlso Not String.Equals(teksInput, kodePromoTerpasang, StringComparison.OrdinalIgnoreCase) Then
            LepasPromoTerpasang(True)
            HitungRingkasanBiaya()
        End If
    End Sub

    Private Sub btnTerapkanPromo_Click(sender As Object, e As EventArgs) Handles btnTerapkanPromo.Click
        errRental.SetError(txtKodePromo, String.Empty)

        If Not String.IsNullOrEmpty(kodePromoTerpasang) AndAlso
           String.Equals(txtKodePromo.Text.Trim(), kodePromoTerpasang, StringComparison.OrdinalIgnoreCase) Then
            txtKodePromo.Text = String.Empty
            LepasPromoTerpasang(True)
            HitungRingkasanBiaya()
            Return
        End If

        Dim kodeInput As String = txtKodePromo.Text.Trim().Replace(" ", String.Empty).ToUpperInvariant()
        txtKodePromo.Text = kodeInput

        If String.IsNullOrEmpty(kodeInput) Then
            LepasPromoTerpasang(True)
            errRental.SetError(txtKodePromo, "Masukkan kode promo terlebih dahulu.")
            HitungRingkasanBiaya()
            Return
        End If

        Try
            Dim sql As String = "SELECT promo_code, title, discount_type, discount_value, min_duration_days, valid_from, valid_until, is_active " &
                                "FROM promos WHERE UPPER(promo_code) = @kode LIMIT 1;"
            Dim dt As DataTable = ModDatabase.ExecuteQuery(sql, New List(Of NpgsqlParameter) From {
                New NpgsqlParameter("@kode", kodeInput)
            })

            If dt.Rows.Count = 0 Then
                LepasPromoTerpasang(False)
                lblStatusPromo.Text = $"Kode promo '{kodeInput}' tidak ditemukan."
                lblStatusPromo.ForeColor = ModTheme.ColorDangerDark
                HitungRingkasanBiaya()
                Return
            End If

            Dim row As DataRow = dt.Rows(0)
            If Not Convert.ToBoolean(row("is_active")) Then
                LepasPromoTerpasang(False)
                lblStatusPromo.Text = $"Kode promo '{kodeInput}' sedang nonaktif."
                lblStatusPromo.ForeColor = ModTheme.ColorDangerDark
                HitungRingkasanBiaya()
                Return
            End If

            Dim tglDari As DateTime = ModHelper.ToSafeDateTime(row("valid_from")).Date
            Dim tglSampai As DateTime = ModHelper.ToSafeDateTime(row("valid_until")).Date
            If DateTime.Today < tglDari OrElse DateTime.Today > tglSampai Then
                LepasPromoTerpasang(False)
                lblStatusPromo.Text = $"Promo '{kodeInput}' hanya berlaku {tglDari:dd/MM/yy} - {tglSampai:dd/MM/yy}."
                lblStatusPromo.ForeColor = ModTheme.ColorDangerDark
                HitungRingkasanBiaya()
                Return
            End If

            Dim durasiSaatIni As Integer = Math.Max(1, (dtpTanggalSelesai.Value.Date - dtpTanggalMulai.Value.Date).Days)
            Dim minDurasi As Integer = Math.Max(1, ModHelper.ToSafeInteger(row("min_duration_days")))
            If durasiSaatIni < minDurasi Then
                LepasPromoTerpasang(False)
                lblStatusPromo.Text = $"Promo '{kodeInput}' minimal untuk sewa {minDurasi} hari (saat ini {durasiSaatIni} hari)."
                lblStatusPromo.ForeColor = ModTheme.ColorDangerDark
                HitungRingkasanBiaya()
                Return
            End If

            kodePromoTerpasang = Convert.ToString(row("promo_code")).Trim().ToUpperInvariant()
            judulPromoTerpasang = Convert.ToString(row("title")).Trim()
            tipeDiskonPromo = Convert.ToString(row("discount_type")).Trim()
            nilaiPromoTerpasang = ModHelper.ToSafeDecimal(row("discount_value"))
            minDurasiPromo = minDurasi

            btnTerapkanPromo.Text = "  Lepas"
            btnTerapkanPromo.IconChar = FontAwesome.Sharp.IconChar.Xmark
            btnTerapkanPromo.IconColor = ModTheme.ColorDangerDark
            btnTerapkanPromo.ForeColor = ModTheme.ColorDangerDark
            lblStatusPromo.Text = $"Promo {kodePromoTerpasang} aktif: {judulPromoTerpasang}"
            lblStatusPromo.ForeColor = ModTheme.ColorSuccessDark

            HitungRingkasanBiaya()
        Catch ex As Exception
            MessageBox.Show("Gagal memverifikasi kode promo:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LepasPromoTerpasang(resetPesanDefault As Boolean)
        kodePromoTerpasang = String.Empty
        judulPromoTerpasang = String.Empty
        tipeDiskonPromo = String.Empty
        nilaiPromoTerpasang = 0D
        minDurasiPromo = 1
        nominalDiskon = 0D

        btnTerapkanPromo.Text = "  Pakai"
        btnTerapkanPromo.IconChar = FontAwesome.Sharp.IconChar.Tag
        btnTerapkanPromo.IconColor = ModTheme.ColorAccent
        btnTerapkanPromo.ForeColor = ModTheme.ColorTextPrimary

        If resetPesanDefault Then
            lblStatusPromo.Text = "Kosongkan jika tidak menggunakan kode promo"
            lblStatusPromo.ForeColor = ModTheme.ColorTextSecondary
        End If
    End Sub

    Private Sub HitungRingkasanBiaya()
        Dim idKendaraan As Integer = 0
        If cboKendaraan.SelectedValue IsNot Nothing AndAlso TypeOf cboKendaraan.SelectedValue Is Integer Then
            idKendaraan = Convert.ToInt32(cboKendaraan.SelectedValue)
        End If

        Dim idSopir As Integer = 0
        If chkPakaiSopir.Checked AndAlso cboSopir.SelectedValue IsNot Nothing AndAlso TypeOf cboSopir.SelectedValue Is Integer Then
            idSopir = Convert.ToInt32(cboSopir.SelectedValue)
        End If

        tarifHarian = If(kamusTarifKendaraan.ContainsKey(idKendaraan), kamusTarifKendaraan(idKendaraan), 0D)
        tarifSopirHarian = If(idSopir > 0 AndAlso kamusTarifSopir.ContainsKey(idSopir), kamusTarifSopir(idSopir), 0D)
        durasiHari = Math.Max(1, (dtpTanggalSelesai.Value.Date - dtpTanggalMulai.Value.Date).Days)

        Dim subtotalBiaya As Decimal = CDec(durasiHari) * (tarifHarian + tarifSopirHarian)
        If Not String.IsNullOrEmpty(kodePromoTerpasang) Then
            If durasiHari < minDurasiPromo Then
                Dim kodeDilepas As String = kodePromoTerpasang
                Dim minSyarat As Integer = minDurasiPromo
                LepasPromoTerpasang(False)
                lblStatusPromo.Text = $"Promo {kodeDilepas} dilepas (minimal sewa {minSyarat} hari)."
                lblStatusPromo.ForeColor = ModTheme.ColorDangerDark
            Else
                If String.Equals(tipeDiskonPromo, "Persen", StringComparison.OrdinalIgnoreCase) Then
                    nominalDiskon = Math.Round(subtotalBiaya * (nilaiPromoTerpasang / 100D), 0, MidpointRounding.AwayFromZero)
                Else
                    nominalDiskon = nilaiPromoTerpasang
                End If
                nominalDiskon = Math.Min(subtotalBiaya, Math.Max(0D, nominalDiskon))
            End If
        Else
            nominalDiskon = 0D
        End If

        totalBiaya = Math.Max(0D, subtotalBiaya - nominalDiskon)

        Dim dpInput As Decimal = 0D
        If ModHelper.TryParseNominal(txtJumlahDp.Text, dpInput) AndAlso dpInput >= 0D Then
            nominalDp = dpInput
        Else
            nominalDp = 0D
        End If

        sisaTagihan = Math.Max(0D, totalBiaya - nominalDp)

        lblDurasiHari.Text = $"{durasiHari} Hari"
        lblTarifHarian.Text = ModHelper.FormatRupiah(tarifHarian)
        If tarifSopirHarian > 0D Then
            lblTarifSopir.Text = ModHelper.FormatRupiah(tarifSopirHarian)
            lblTarifSopir.ForeColor = Color.White
        Else
            lblTarifSopir.Text = "Lepas Kunci"
            lblTarifSopir.ForeColor = ModTheme.ColorSidebarMuted
        End If
        If nominalDiskon > 0D Then
            lblDiskonPromo.Text = "- " & ModHelper.FormatRupiah(nominalDiskon)
            lblDiskonPromo.ForeColor = Color.FromArgb(134, 239, 172)
        Else
            lblDiskonPromo.Text = "-"
            lblDiskonPromo.ForeColor = ModTheme.ColorSidebarMuted
        End If
        lblTotalBiaya.Text = ModHelper.FormatRupiah(totalBiaya)
        lblSisaTagihan.Text = ModHelper.FormatRupiah(sisaTagihan)
        lblSisaTagihan.ForeColor = If(sisaTagihan > 0D, ModTheme.ColorGold, Color.FromArgb(134, 239, 172))
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        HitungRingkasanBiaya()
        If Not ValidasiInput() Then
            Return
        End If

        Dim customerIdTerpilih As Integer = Convert.ToInt32(cboPelanggan.SelectedValue)
        Dim vehicleIdTerpilih As Integer = Convert.ToInt32(cboKendaraan.SelectedValue)
        Dim driverIdTerpilih As Integer = 0
        If chkPakaiSopir.Checked AndAlso cboSopir.SelectedValue IsNot Nothing AndAlso TypeOf cboSopir.SelectedValue Is Integer Then
            driverIdTerpilih = Convert.ToInt32(cboSopir.SelectedValue)
        End If
        Dim tglMulai As DateTime = dtpTanggalMulai.Value.Date
        Dim tglSelesai As DateTime = dtpTanggalSelesai.Value.Date

        Try
            ' Cek Anti Double-Booking Kendaraan
            Dim sqlBentrok As String = "SELECT rental_code, start_date, end_date FROM rentals " &
                                       "WHERE vehicle_id = @vehicleId AND status IN ('Reserved', 'Active') " &
                                       "AND start_date <= @endDate AND end_date >= @startDate LIMIT 1;"
            Dim paramMulaiBentrok As New NpgsqlParameter("@startDate", NpgsqlDbType.Date) With {
                .Value = DateOnly.FromDateTime(tglMulai)
            }
            Dim paramSelesaiBentrok As New NpgsqlParameter("@endDate", NpgsqlDbType.Date) With {
                .Value = DateOnly.FromDateTime(tglSelesai)
            }
            Dim paramsBentrok As New List(Of NpgsqlParameter) From {
                New NpgsqlParameter("@vehicleId", vehicleIdTerpilih),
                paramMulaiBentrok,
                paramSelesaiBentrok
            }

            Dim dtBentrok As DataTable = ModDatabase.ExecuteQuery(sqlBentrok, paramsBentrok)
            If dtBentrok.Rows.Count > 0 Then
                Dim rowBentrok As DataRow = dtBentrok.Rows(0)
                Dim kodeBentrok As String = Convert.ToString(rowBentrok("rental_code"))
                Dim mulaiBentrok As DateTime = ModHelper.ToSafeDateTime(rowBentrok("start_date"))
                Dim selesaiBentrok As DateTime = ModHelper.ToSafeDateTime(rowBentrok("end_date"))

                MessageBox.Show(
                    $"Unit kendaraan ini sudah memiliki jadwal sewa aktif/reservasi ({kodeBentrok}) pada rentang {mulaiBentrok:dd/MM/yyyy} s.d. {selesaiBentrok:dd/MM/yyyy}." &
                    Environment.NewLine & "Silakan pilih unit lain atau sesuaikan tanggal sewa.",
                    "Jadwal Bentrok (Anti Double-Booking)",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                )
                Return
            End If

            ' Cek Anti Double-Booking Sopir
            If driverIdTerpilih > 0 Then
                Dim sqlBentrokSopir As String = "SELECT rental_code, start_date, end_date FROM rentals " &
                                                "WHERE driver_id = @driverId AND status IN ('Reserved', 'Active') " &
                                                "AND start_date <= @endDate AND end_date >= @startDate LIMIT 1;"
                Dim paramsBentrokSopir As New List(Of NpgsqlParameter) From {
                    New NpgsqlParameter("@driverId", driverIdTerpilih),
                    New NpgsqlParameter("@startDate", NpgsqlDbType.Date) With {.Value = DateOnly.FromDateTime(tglMulai)},
                    New NpgsqlParameter("@endDate", NpgsqlDbType.Date) With {.Value = DateOnly.FromDateTime(tglSelesai)}
                }

                Dim dtBentrokSopir As DataTable = ModDatabase.ExecuteQuery(sqlBentrokSopir, paramsBentrokSopir)
                If dtBentrokSopir.Rows.Count > 0 Then
                    Dim rowBentrokS As DataRow = dtBentrokSopir.Rows(0)
                    Dim kodeBentrokS As String = Convert.ToString(rowBentrokS("rental_code"))
                    Dim mulaiBentrokS As DateTime = ModHelper.ToSafeDateTime(rowBentrokS("start_date"))
                    Dim selesaiBentrokS As DateTime = ModHelper.ToSafeDateTime(rowBentrokS("end_date"))

                    MessageBox.Show(
                        $"Sopir yang dipilih sudah terjadwal pada transaksi {kodeBentrokS} ({mulaiBentrokS:dd/MM/yyyy} s.d. {selesaiBentrokS:dd/MM/yyyy})." &
                        Environment.NewLine & "Silakan pilih sopir lain atau gunakan mode Lepas Kunci.",
                        "Jadwal Sopir Bentrok",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    )
                    Return
                End If
            End If

            ' Validasi ulang kode promo di database sebelum menyimpan
            If Not String.IsNullOrEmpty(kodePromoTerpasang) Then
                Dim sqlCekPromo As String = "SELECT is_active, min_duration_days, valid_from, valid_until " &
                                            "FROM promos WHERE UPPER(promo_code) = @kode LIMIT 1;"
                Dim dtPromoCek As DataTable = ModDatabase.ExecuteQuery(sqlCekPromo, New List(Of NpgsqlParameter) From {
                    New NpgsqlParameter("@kode", kodePromoTerpasang)
                })
                Dim promoValid As Boolean = False
                If dtPromoCek.Rows.Count > 0 Then
                    Dim rP As DataRow = dtPromoCek.Rows(0)
                    Dim pAktif As Boolean = Convert.ToBoolean(rP("is_active"))
                    Dim pDari As DateTime = ModHelper.ToSafeDateTime(rP("valid_from")).Date
                    Dim pSampai As DateTime = ModHelper.ToSafeDateTime(rP("valid_until")).Date
                    Dim pMin As Integer = Math.Max(1, ModHelper.ToSafeInteger(rP("min_duration_days")))
                    promoValid = pAktif AndAlso DateTime.Today >= pDari AndAlso DateTime.Today <= pSampai AndAlso durasiHari >= pMin
                End If

                If Not promoValid Then
                    LepasPromoTerpasang(False)
                    lblStatusPromo.Text = "Kode promo sudah tidak aktif atau masa berlakunya berakhir."
                    lblStatusPromo.ForeColor = ModTheme.ColorDangerDark
                    HitungRingkasanBiaya()
                    MessageBox.Show("Kode promo yang diterapkan sudah tidak berlaku. Silakan periksa kembali ringkasan biaya.", "Promo Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End If

            Dim statusSewa As String = If(tglMulai > DateTime.Today, "Reserved", "Active")
            Dim statusUnit As String = If(tglMulai > DateTime.Today, "Reserved", "Rented")
            Dim userIdAktif As Integer = If(ModSession.userId > 0, ModSession.userId, 1)

            Using conn As NpgsqlConnection = ModDatabase.GetConnection()
                conn.Open()
                Using trans As NpgsqlTransaction = conn.BeginTransaction()
                    Try
                        BuatKodeSewaOtomatis()
                        Dim kodeSewaFinal As String = lblKodeSewa.Text

                        Dim sqlInsertRental As String = "INSERT INTO rentals (rental_code, customer_id, vehicle_id, driver_id, driver_fee_per_day, promo_code, discount_amount, user_id, start_date, end_date, duration_days, daily_rate_snapshot, total_rent_cost, dp_paid, remaining_balance, status, notes) " &
                                                        "VALUES (@kode, @customerId, @vehicleId, @driverId, @driverFee, @promoCode, @discountAmount, @userId, @startDate, @endDate, @durasi, @tarif, @total, @dp, @sisa, @status, @notes) RETURNING rental_id;"
                        Dim rentalIdBaru As Integer = 0
                        Using cmdRental As New NpgsqlCommand(sqlInsertRental, conn, trans)
                            cmdRental.Parameters.AddWithValue("@kode", kodeSewaFinal)
                            cmdRental.Parameters.AddWithValue("@customerId", customerIdTerpilih)
                            cmdRental.Parameters.AddWithValue("@vehicleId", vehicleIdTerpilih)
                            cmdRental.Parameters.AddWithValue("@driverId", If(driverIdTerpilih > 0, CObj(driverIdTerpilih), DBNull.Value))
                            cmdRental.Parameters.AddWithValue("@driverFee", If(driverIdTerpilih > 0, tarifSopirHarian, 0D))
                            cmdRental.Parameters.AddWithValue("@promoCode", If(Not String.IsNullOrEmpty(kodePromoTerpasang) AndAlso nominalDiskon > 0D, CObj(kodePromoTerpasang), DBNull.Value))
                            cmdRental.Parameters.AddWithValue("@discountAmount", If(Not String.IsNullOrEmpty(kodePromoTerpasang) AndAlso nominalDiskon > 0D, nominalDiskon, 0D))
                            cmdRental.Parameters.AddWithValue("@userId", userIdAktif)
                            cmdRental.Parameters.Add(New NpgsqlParameter("@startDate", NpgsqlDbType.Date) With {.Value = DateOnly.FromDateTime(tglMulai)})
                            cmdRental.Parameters.Add(New NpgsqlParameter("@endDate", NpgsqlDbType.Date) With {.Value = DateOnly.FromDateTime(tglSelesai)})
                            cmdRental.Parameters.AddWithValue("@durasi", durasiHari)
                            cmdRental.Parameters.AddWithValue("@tarif", tarifHarian)
                            cmdRental.Parameters.AddWithValue("@total", totalBiaya)
                            cmdRental.Parameters.AddWithValue("@dp", nominalDp)
                            cmdRental.Parameters.AddWithValue("@sisa", sisaTagihan)
                            cmdRental.Parameters.AddWithValue("@status", statusSewa)
                            cmdRental.Parameters.AddWithValue("@notes", txtCatatan.Text.Trim())

                            rentalIdBaru = ModHelper.ToSafeInteger(cmdRental.ExecuteScalar())
                        End Using

                        If nominalDp > 0D Then
                            Dim sqlInsertPayment As String = "INSERT INTO payments (rental_id, user_id, payment_type, amount, payment_method, payment_date, notes) " &
                                                             "VALUES (@rentalId, @userId, 'DP', @amount, @method, CURRENT_TIMESTAMP, @notes);"
                            Using cmdPay As New NpgsqlCommand(sqlInsertPayment, conn, trans)
                                cmdPay.Parameters.AddWithValue("@rentalId", rentalIdBaru)
                                cmdPay.Parameters.AddWithValue("@userId", userIdAktif)
                                cmdPay.Parameters.AddWithValue("@amount", nominalDp)
                                cmdPay.Parameters.AddWithValue("@method", Convert.ToString(cboMetodeBayar.SelectedItem))
                                cmdPay.Parameters.AddWithValue("@notes", $"Pembayaran awal transaksi {kodeSewaFinal}")
                                cmdPay.ExecuteNonQuery()
                            End Using
                        End If

                        Dim sqlUpdateVehicle As String = "UPDATE vehicles SET status = @statusUnit WHERE vehicle_id = @vehicleId;"
                        Using cmdVehicle As New NpgsqlCommand(sqlUpdateVehicle, conn, trans)
                            cmdVehicle.Parameters.AddWithValue("@statusUnit", statusUnit)
                            cmdVehicle.Parameters.AddWithValue("@vehicleId", vehicleIdTerpilih)
                            cmdVehicle.ExecuteNonQuery()
                        End Using

                        If driverIdTerpilih > 0 Then
                            ModHelper.SinkronkanStatusSopir(conn, trans, driverIdTerpilih)
                        End If

                        trans.Commit()
                        Me.DialogResult = DialogResult.OK
                        Me.Close()
                    Catch
                        trans.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan transaksi penyewaan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidasiInput() As Boolean
        errRental.Clear()
        Dim valid As Boolean = True

        If cboPelanggan.SelectedValue Is Nothing OrElse Not (TypeOf cboPelanggan.SelectedValue Is Integer) Then
            errRental.SetError(cboPelanggan, "Pelanggan wajib dipilih.")
            valid = False
        End If

        If cboKendaraan.SelectedValue Is Nothing OrElse Not (TypeOf cboKendaraan.SelectedValue Is Integer) Then
            errRental.SetError(cboKendaraan, "Unit kendaraan wajib dipilih.")
            valid = False
        End If

        If chkPakaiSopir.Checked AndAlso (cboSopir.SelectedValue Is Nothing OrElse Not (TypeOf cboSopir.SelectedValue Is Integer)) Then
            errRental.SetError(cboSopir, "Pilih sopir yang bertugas atau matikan centang jasa sopir.")
            valid = False
        End If

        If dtpTanggalSelesai.Value.Date < dtpTanggalMulai.Value.Date Then
            errRental.SetError(dtpTanggalSelesai, "Tanggal rencana kembali tidak boleh sebelum tanggal mulai sewa.")
            valid = False
        End If

        Dim dpCek As Decimal = 0D
        If Not ModHelper.TryParseNominal(txtJumlahDp.Text, dpCek) OrElse dpCek < 0D Then
            errRental.SetError(txtJumlahDp, "Jumlah DP harus berupa angka 0 atau lebih.")
            valid = False
        ElseIf dpCek > totalBiaya Then
            errRental.SetError(txtJumlahDp, "Jumlah DP tidak boleh melebihi total biaya sewa.")
            valid = False
        End If

        If cboMetodeBayar.SelectedIndex < 0 Then
            errRental.SetError(cboMetodeBayar, "Pilih metode pembayaran.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub btnTambahPelangganCepat_Click(sender As Object, e As EventArgs) Handles btnTambahPelangganCepat.Click
        Using dlg As New FrmCustomerDialog()
            dlg.customerId = 0
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MuatDaftarPelanggan()
                Try
                    Dim idTerbaru As Integer = ModHelper.ToSafeInteger(ModDatabase.ExecuteScalar("SELECT COALESCE(MAX(customer_id), 0) FROM customers;"))
                    If idTerbaru > 0 Then
                        cboPelanggan.SelectedValue = idTerbaru
                    End If
                Catch
                End Try
            End If
        End Using
    End Sub
End Class
