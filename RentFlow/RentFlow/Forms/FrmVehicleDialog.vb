Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports System.Globalization
Imports Npgsql

Public Class FrmVehicleDialog
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property vehicleId As Integer = 0

    Private base64Foto As String = String.Empty

    Private Sub FrmVehicleDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnSimpan
        Me.CancelButton = btnBatal
        btnPilihFoto.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnHapusFoto.FlatAppearance.MouseOverBackColor = ModTheme.ColorDangerHoverSoft
        btnSimpan.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnBatal.FlatAppearance.MouseOverBackColor = ModTheme.ColorNeutralHover
        errVehicle.Clear()

        If vehicleId = 0 Then
            Me.Text = "Tambah Unit Kendaraan"
            lblJudulDialog.Text = "Tambah Unit Kendaraan"
            cboKategori.SelectedIndex = 0
            cboTransmisi.SelectedIndex = 0
            cboStatus.SelectedIndex = 0
            nudTahun.Value = 2024D
            base64Foto = String.Empty
            picFotoKendaraan.BorderStyle = BorderStyle.None
            picFotoKendaraan.Image = ModHelper.BuatGambarEmptyState(232, 174, "Belum Ada Foto Unit")
        Else
            Me.Text = "Edit Unit Kendaraan"
            lblJudulDialog.Text = "Edit Unit Kendaraan"
            picFotoKendaraan.BorderStyle = BorderStyle.None
            MuatDataKendaraan()
        End If
        ModTheme.SesuaikanDialogDenganLayar(Me, True)
    End Sub

    Private Sub MuatDataKendaraan()
        Try
            Dim sql As String = "SELECT plate_number, brand, model, category, manufacture_year, transmission, daily_rate, late_fee_per_day, status, COALESCE(notes, '') AS notes, COALESCE(image_base64, '') AS image_base64 FROM vehicles WHERE vehicle_id = @id LIMIT 1;"
            Dim params As New List(Of NpgsqlParameter) From {
                New NpgsqlParameter("@id", vehicleId)
            }

            Dim dt As DataTable = ModDatabase.ExecuteQuery(sql, params)
            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data kendaraan tidak ditemukan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
                Return
            End If

            Dim row As DataRow = dt.Rows(0)
            txtPlatNomor.Text = Convert.ToString(row("plate_number"))
            txtMerek.Text = Convert.ToString(row("brand"))
            txtModel.Text = Convert.ToString(row("model"))

            Dim kategori As String = Convert.ToString(row("category"))
            If Not cboKategori.Items.Contains(kategori) AndAlso Not String.IsNullOrEmpty(kategori) Then
                cboKategori.Items.Add(kategori)
            End If
            cboKategori.SelectedItem = kategori

            Dim tahun As Integer = If(IsDBNull(row("manufacture_year")), 2024, ModHelper.ToSafeInteger(row("manufacture_year")))
            If tahun < CInt(nudTahun.Minimum) Then tahun = CInt(nudTahun.Minimum)
            If tahun > CInt(nudTahun.Maximum) Then tahun = CInt(nudTahun.Maximum)
            nudTahun.Value = CDec(tahun)

            Dim transmisi As String = Convert.ToString(row("transmission"))
            If Not cboTransmisi.Items.Contains(transmisi) AndAlso Not String.IsNullOrEmpty(transmisi) Then
                cboTransmisi.Items.Add(transmisi)
            End If
            cboTransmisi.SelectedItem = transmisi

            Dim tarif As Decimal = ModHelper.ToSafeDecimal(row("daily_rate"))
            Dim denda As Decimal = ModHelper.ToSafeDecimal(row("late_fee_per_day"))
            txtTarifHarian.Text = tarif.ToString("0", CultureInfo.InvariantCulture)
            txtDendaPerHari.Text = denda.ToString("0", CultureInfo.InvariantCulture)

            Dim statusUnit As String = Convert.ToString(row("status"))
            If Not cboStatus.Items.Contains(statusUnit) AndAlso Not String.IsNullOrEmpty(statusUnit) Then
                cboStatus.Items.Add(statusUnit)
            End If
            cboStatus.SelectedItem = statusUnit

            txtCatatan.Text = Convert.ToString(row("notes"))

            base64Foto = Convert.ToString(row("image_base64"))
            If picFotoKendaraan.Image IsNot Nothing Then
                picFotoKendaraan.Image.Dispose()
            End If
            Dim imgUnit As Image = ModHelper.Base64ToImage(base64Foto)
            picFotoKendaraan.Image = If(imgUnit, ModHelper.BuatGambarEmptyState(232, 174, "Belum Ada Foto Unit"))
        Catch ex As Exception
            MessageBox.Show("Gagal memuat detail kendaraan:" & Environment.NewLine & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnPilihFoto_Click(sender As Object, e As EventArgs) Handles btnPilihFoto.Click
        If ofdGambar.ShowDialog(Me) = DialogResult.OK Then
            Try
                Using gambarDariFile As Image = Image.FromFile(ofdGambar.FileName)
                    base64Foto = ModHelper.ImageToCompressedBase64(gambarDariFile)
                End Using

                If picFotoKendaraan.Image IsNot Nothing Then
                    picFotoKendaraan.Image.Dispose()
                End If
                picFotoKendaraan.Image = ModHelper.Base64ToImage(base64Foto)
            Catch ex As Exception
                MessageBox.Show("Gagal memuat file gambar:" & Environment.NewLine & ex.Message, "Kesalahan Gambar", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnHapusFoto_Click(sender As Object, e As EventArgs) Handles btnHapusFoto.Click
        If picFotoKendaraan.Image IsNot Nothing Then
            picFotoKendaraan.Image.Dispose()
        End If
        picFotoKendaraan.Image = ModHelper.BuatGambarEmptyState(232, 174, "Belum Ada Foto Unit")
        base64Foto = String.Empty
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Dim tarifValid As Decimal = 0D
        Dim dendaValid As Decimal = 0D

        If Not ValidasiInput(tarifValid, dendaValid) Then
            Return
        End If

        Try
            Dim sqlCek As String = "SELECT COUNT(*) FROM vehicles WHERE UPPER(plate_number) = UPPER(@plat) AND vehicle_id <> @id;"
            Dim paramsCek As New List(Of NpgsqlParameter) From {
                New NpgsqlParameter("@plat", txtPlatNomor.Text.Trim()),
                New NpgsqlParameter("@id", vehicleId)
            }
            Dim jumlahDuplikat As Integer = ModHelper.ToSafeInteger(ModDatabase.ExecuteScalar(sqlCek, paramsCek))

            If jumlahDuplikat > 0 Then
                errVehicle.SetError(txtPlatNomor, "Plat nomor sudah terdaftar pada unit lain.")
                MessageBox.Show("Plat nomor kendaraan sudah terdaftar di database. Gunakan plat nomor yang berbeda.", "Duplikasi Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPlatNomor.Focus()
                Return
            End If

            Dim sqlSimpan As String
            If vehicleId = 0 Then
                sqlSimpan = "INSERT INTO vehicles (plate_number, brand, model, category, manufacture_year, transmission, daily_rate, late_fee_per_day, status, notes, image_base64) " &
                            "VALUES (@plat, @merek, @model, @kategori, @tahun, @transmisi, @tarif, @denda, @status, @catatan, @foto);"
            Else
                sqlSimpan = "UPDATE vehicles SET plate_number = @plat, brand = @merek, model = @model, category = @kategori, " &
                            "manufacture_year = @tahun, transmission = @transmisi, daily_rate = @tarif, late_fee_per_day = @denda, " &
                            "status = @status, notes = @catatan, image_base64 = @foto WHERE vehicle_id = @id;"
            End If

            Dim nilaiFotoDb As Object = If(String.IsNullOrWhiteSpace(base64Foto), CType(DBNull.Value, Object), CType(base64Foto, Object))

            Dim paramsSimpan As New List(Of NpgsqlParameter) From {
                New NpgsqlParameter("@plat", txtPlatNomor.Text.Trim().ToUpperInvariant()),
                New NpgsqlParameter("@merek", txtMerek.Text.Trim()),
                New NpgsqlParameter("@model", txtModel.Text.Trim()),
                New NpgsqlParameter("@kategori", Convert.ToString(cboKategori.SelectedItem)),
                New NpgsqlParameter("@tahun", Convert.ToInt32(nudTahun.Value)),
                New NpgsqlParameter("@transmisi", Convert.ToString(cboTransmisi.SelectedItem)),
                New NpgsqlParameter("@tarif", tarifValid),
                New NpgsqlParameter("@denda", dendaValid),
                New NpgsqlParameter("@status", Convert.ToString(cboStatus.SelectedItem)),
                New NpgsqlParameter("@catatan", txtCatatan.Text.Trim()),
                New NpgsqlParameter("@foto", nilaiFotoDb)
            }

            If vehicleId > 0 Then
                paramsSimpan.Add(New NpgsqlParameter("@id", vehicleId))
            End If

            ModDatabase.ExecuteNonQuery(sqlSimpan, paramsSimpan)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data kendaraan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidasiInput(ByRef tarifOut As Decimal, ByRef dendaOut As Decimal) As Boolean
        errVehicle.Clear()
        Dim valid As Boolean = True

        If String.IsNullOrWhiteSpace(txtPlatNomor.Text) Then
            errVehicle.SetError(txtPlatNomor, "Plat nomor wajib diisi.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtMerek.Text) Then
            errVehicle.SetError(txtMerek, "Merek kendaraan wajib diisi.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtModel.Text) Then
            errVehicle.SetError(txtModel, "Model kendaraan wajib diisi.")
            valid = False
        End If

        If cboKategori.SelectedIndex < 0 Then
            errVehicle.SetError(cboKategori, "Pilih kategori kendaraan.")
            valid = False
        End If

        If cboTransmisi.SelectedIndex < 0 Then
            errVehicle.SetError(cboTransmisi, "Pilih jenis transmisi.")
            valid = False
        End If

        If cboStatus.SelectedIndex < 0 Then
            errVehicle.SetError(cboStatus, "Pilih status kendaraan.")
            valid = False
        End If

        If Not ModHelper.TryParseNominal(txtTarifHarian.Text, tarifOut) OrElse tarifOut <= 0D Then
            errVehicle.SetError(txtTarifHarian, "Tarif harian harus berupa angka lebih dari 0.")
            valid = False
        End If

        If Not ModHelper.TryParseNominal(txtDendaPerHari.Text, dendaOut) OrElse dendaOut <= 0D Then
            errVehicle.SetError(txtDendaPerHari, "Denda per hari harus berupa angka lebih dari 0.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub FrmVehicleDialog_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        ModHelper.BersihkanGambarKontrol(Me)
    End Sub
End Class
