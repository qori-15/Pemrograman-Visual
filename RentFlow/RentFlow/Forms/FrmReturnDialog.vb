Option Strict On
Option Explicit On

Imports System.Data
Imports Npgsql
Imports NpgsqlTypes

Public Class FrmReturnDialog
    Private rentalIdTarget As Integer = 0
    Private vehicleIdTarget As Integer = 0
    Private driverIdTarget As Integer = 0
    Private tanggalRencanaKembali As DateTime = DateTime.Today
    Private dendaPerHari As Decimal = 0D
    Private sisaTagihanAwal As Decimal = 0D
    Private hariTelat As Integer = 0
    Private totalDenda As Decimal = 0D
    Private biayaKerusakan As Decimal = 0D
    Private totalPelunasan As Decimal = 0D

    Public Sub New(rentalId As Integer)
        MyBase.New()
        InitializeComponent()
        Me.rentalIdTarget = rentalId
    End Sub

    Private Sub FrmReturnDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnProsesKembali
        Me.CancelButton = btnBatal
        btnProsesKembali.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnBatal.FlatAppearance.MouseOverBackColor = ModTheme.ColorNeutralHover
        errReturn.Clear()
        dtpTanggalKembaliAktual.Value = DateTime.Today
        txtBiayaKerusakan.Text = "0"
        txtKondisiKendaraan.Text = "Baik / Normal"
        cboMetodeBayar.SelectedIndex = 0

        If rentalIdTarget > 0 Then
            MuatDetailTransaksi()
        End If
        ModTheme.SesuaikanDialogDenganLayar(Me, True)
    End Sub

    Private Sub MuatDetailTransaksi()
        Try
            Dim sql As String = "SELECT r.rental_id, r.rental_code, r.vehicle_id, COALESCE(r.driver_id, 0) AS driver_id, r.end_date, r.remaining_balance, " &
                                "c.full_name, c.identity_number, v.plate_number, v.brand, v.model, v.late_fee_per_day " &
                                "FROM rentals r " &
                                "INNER JOIN customers c ON r.customer_id = c.customer_id " &
                                "INNER JOIN vehicles v ON r.vehicle_id = v.vehicle_id " &
                                "WHERE r.rental_id = @id LIMIT 1;"
            Dim params As New List(Of NpgsqlParameter) From {
                New NpgsqlParameter("@id", rentalIdTarget)
            }

            Dim dt As DataTable = ModDatabase.ExecuteQuery(sql, params)
            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data transaksi sewa tidak ditemukan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
                Return
            End If

            Dim row As DataRow = dt.Rows(0)
            vehicleIdTarget = ModHelper.ToSafeInteger(row("vehicle_id"))
            driverIdTarget = ModHelper.ToSafeInteger(row("driver_id"))
            tanggalRencanaKembali = ModHelper.ToSafeDateTime(row("end_date")).Date
            dendaPerHari = ModHelper.ToSafeDecimal(row("late_fee_per_day"))
            sisaTagihanAwal = ModHelper.ToSafeDecimal(row("remaining_balance"))

            lblKodeSewa.Text = Convert.ToString(row("rental_code"))
            lblInfoPelanggan.Text = $"{row("full_name")} ({row("identity_number")})"
            lblInfoKendaraan.Text = $"{row("plate_number")} - {row("brand")} {row("model")}"
            lblRencanaKembali.Text = tanggalRencanaKembali.ToString("dd/MM/yyyy")
            lblDendaPerHari.Text = ModHelper.FormatRupiah(dendaPerHari)
            lblSisaTagihanAwal.Text = ModHelper.FormatRupiah(sisaTagihanAwal)

            HitungDendaDanPelunasan()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat detail transaksi:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dtpTanggalKembaliAktual_ValueChanged(sender As Object, e As EventArgs) Handles dtpTanggalKembaliAktual.ValueChanged
        HitungDendaDanPelunasan()
    End Sub

    Private Sub txtBiayaKerusakan_TextChanged(sender As Object, e As EventArgs) Handles txtBiayaKerusakan.TextChanged
        HitungDendaDanPelunasan()
    End Sub

    Private Sub HitungDendaDanPelunasan()
        hariTelat = Math.Max(0, (dtpTanggalKembaliAktual.Value.Date - tanggalRencanaKembali.Date).Days)
        totalDenda = CDec(hariTelat) * dendaPerHari

        Dim kerusakanParsed As Decimal = 0D
        If ModHelper.TryParseNominal(txtBiayaKerusakan.Text, kerusakanParsed) AndAlso kerusakanParsed >= 0D Then
            biayaKerusakan = kerusakanParsed
        Else
            biayaKerusakan = 0D
        End If

        totalPelunasan = sisaTagihanAwal + totalDenda + biayaKerusakan

        lblJumlahHariTelat.Text = $"{hariTelat} Hari"
        lblTotalDenda.Text = ModHelper.FormatRupiah(totalDenda)
        lblTotalPelunasan.Text = ModHelper.FormatRupiah(totalPelunasan)
    End Sub

    Private Sub btnProsesKembali_Click(sender As Object, e As EventArgs) Handles btnProsesKembali.Click
        HitungDendaDanPelunasan()
        If Not ValidasiInput() Then
            Return
        End If

        Dim userIdAktif As Integer = If(ModSession.userId > 0, ModSession.userId, 1)

        Try
            Using conn As NpgsqlConnection = ModDatabase.GetConnection()
                conn.Open()
                Using trans As NpgsqlTransaction = conn.BeginTransaction()
                    Try
                        Dim sqlInsertReturn As String = "INSERT INTO returns (rental_id, user_id, actual_return_date, late_days, late_fee, damage_fee, vehicle_condition, final_settled_amount, notes) " &
                                                        "VALUES (@rentalId, @userId, @actualDate, @lateDays, @lateFee, @damageFee, @condition, @finalAmount, @notes);"
                        Using cmdRet As New NpgsqlCommand(sqlInsertReturn, conn, trans)
                            cmdRet.Parameters.AddWithValue("@rentalId", rentalIdTarget)
                            cmdRet.Parameters.AddWithValue("@userId", userIdAktif)
                            cmdRet.Parameters.Add(New NpgsqlParameter("@actualDate", NpgsqlDbType.Date) With {.Value = DateOnly.FromDateTime(dtpTanggalKembaliAktual.Value.Date)})
                            cmdRet.Parameters.AddWithValue("@lateDays", hariTelat)
                            cmdRet.Parameters.AddWithValue("@lateFee", totalDenda)
                            cmdRet.Parameters.AddWithValue("@damageFee", biayaKerusakan)
                            cmdRet.Parameters.AddWithValue("@condition", txtKondisiKendaraan.Text.Trim())
                            cmdRet.Parameters.AddWithValue("@finalAmount", totalPelunasan)
                            cmdRet.Parameters.AddWithValue("@notes", txtCatatan.Text.Trim())
                            cmdRet.ExecuteNonQuery()
                        End Using

                        If totalPelunasan > 0D Then
                            Dim tipePembayaran As String = If(totalDenda + biayaKerusakan > 0D, "Denda & Tambahan", "Pelunasan")
                            Dim sqlInsertPayment As String = "INSERT INTO payments (rental_id, user_id, payment_type, amount, payment_method, payment_date, notes) " &
                                                             "VALUES (@rentalId, @userId, @paymentType, @amount, @method, CURRENT_TIMESTAMP, @notes);"
                            Using cmdPay As New NpgsqlCommand(sqlInsertPayment, conn, trans)
                                cmdPay.Parameters.AddWithValue("@rentalId", rentalIdTarget)
                                cmdPay.Parameters.AddWithValue("@userId", userIdAktif)
                                cmdPay.Parameters.AddWithValue("@paymentType", tipePembayaran)
                                cmdPay.Parameters.AddWithValue("@amount", totalPelunasan)
                                cmdPay.Parameters.AddWithValue("@method", Convert.ToString(cboMetodeBayar.SelectedItem))
                                cmdPay.Parameters.AddWithValue("@notes", $"Pelunasan pengembalian {lblKodeSewa.Text}")
                                cmdPay.ExecuteNonQuery()
                            End Using
                        End If

                        Dim sqlUpdateRental As String = "UPDATE rentals SET status = 'Completed', remaining_balance = 0 WHERE rental_id = @rentalId;"
                        Using cmdRental As New NpgsqlCommand(sqlUpdateRental, conn, trans)
                            cmdRental.Parameters.AddWithValue("@rentalId", rentalIdTarget)
                            cmdRental.ExecuteNonQuery()
                        End Using

                        Dim sqlUpdateVehicle As String = "UPDATE vehicles SET status = 'Available' WHERE vehicle_id = @vehicleId;"
                        Using cmdVehicle As New NpgsqlCommand(sqlUpdateVehicle, conn, trans)
                            cmdVehicle.Parameters.AddWithValue("@vehicleId", vehicleIdTarget)
                            cmdVehicle.ExecuteNonQuery()
                        End Using

                        If driverIdTarget > 0 Then
                            ModHelper.SinkronkanStatusSopir(conn, trans, driverIdTarget)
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
            MessageBox.Show("Gagal memproses pengembalian kendaraan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidasiInput() As Boolean
        errReturn.Clear()
        Dim valid As Boolean = True

        Dim kerusakanCek As Decimal = 0D
        If Not ModHelper.TryParseNominal(txtBiayaKerusakan.Text, kerusakanCek) OrElse kerusakanCek < 0D Then
            errReturn.SetError(txtBiayaKerusakan, "Biaya kerusakan harus berupa angka 0 atau lebih.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtKondisiKendaraan.Text) Then
            errReturn.SetError(txtKondisiKendaraan, "Kondisi kendaraan wajib diisi.")
            valid = False
        End If

        If cboMetodeBayar.SelectedIndex < 0 Then
            errReturn.SetError(cboMetodeBayar, "Pilih metode pembayaran.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
