Option Strict On
Option Explicit On

Imports System.Data
Imports Npgsql
Imports NpgsqlTypes

Public Class FrmOperationalDialog
    Private sedangMemuatData As Boolean = False

    Private Sub FrmOperationalDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnSimpan
        Me.CancelButton = btnBatal
        btnSimpan.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnBatal.FlatAppearance.MouseOverBackColor = ModTheme.ColorNeutralHover
        errOperational.Clear()
        sedangMemuatData = True

        dtpTanggal.Value = DateTime.Today
        cboKategori.SelectedIndex = 0
        cboStatusServis.SelectedIndex = 0

        If Not ModSession.IsAdmin() Then
            cboKategori.SelectedIndex = 0
            cboKategori.Enabled = False
        Else
            cboKategori.Enabled = True
        End If

        MuatDaftarKendaraan()
        sedangMemuatData = False

        AturModeKategori()
        ModTheme.SesuaikanDialogDenganLayar(Me, True)
    End Sub

    Private Sub MuatDaftarKendaraan()
        Try
            Dim sql As String = "SELECT vehicle_id, (plate_number || ' - ' || brand || ' ' || model || ' [' || status || ']') AS display_name FROM vehicles ORDER BY plate_number ASC;"
            Dim dt As DataTable = ModDatabase.ExecuteQuery(sql)
            cboKendaraan.DisplayMember = "display_name"
            cboKendaraan.ValueMember = "vehicle_id"
            cboKendaraan.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar kendaraan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cboKategori_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboKategori.SelectedIndexChanged
        If sedangMemuatData Then Return
        AturModeKategori()
    End Sub

    Private Sub AturModeKategori()
        Dim kategoriTerpilih As String = Convert.ToString(cboKategori.SelectedItem)
        Dim adalahServis As Boolean = String.Equals(kategoriTerpilih, "Servis Kendaraan", StringComparison.OrdinalIgnoreCase)

        cboKendaraan.Enabled = adalahServis
        If adalahServis Then
            cboStatusServis.Enabled = True
        Else
            cboStatusServis.SelectedItem = "Selesai"
            cboStatusServis.Enabled = False
        End If
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Dim nominalValid As Decimal = 0D
        If Not ValidasiInput(nominalValid) Then
            Return
        End If

        Dim kategoriTerpilih As String = Convert.ToString(cboKategori.SelectedItem)
        Dim adalahServis As Boolean = String.Equals(kategoriTerpilih, "Servis Kendaraan", StringComparison.OrdinalIgnoreCase)
        Dim statusServisTerpilih As String = If(adalahServis, Convert.ToString(cboStatusServis.SelectedItem), "Selesai")
        Dim vehicleIdTerpilih As Integer = 0

        If adalahServis AndAlso cboKendaraan.SelectedValue IsNot Nothing AndAlso TypeOf cboKendaraan.SelectedValue Is Integer Then
            vehicleIdTerpilih = Convert.ToInt32(cboKendaraan.SelectedValue)
        End If

        Try
            If adalahServis AndAlso String.Equals(statusServisTerpilih, "Dalam Proses", StringComparison.OrdinalIgnoreCase) Then
                Dim sqlCekStatus As String = "SELECT status, plate_number FROM vehicles WHERE vehicle_id = @id LIMIT 1;"
                Dim dtStatus As DataTable = ModDatabase.ExecuteQuery(sqlCekStatus, New List(Of NpgsqlParameter) From {
                    New NpgsqlParameter("@id", vehicleIdTerpilih)
                })
                If dtStatus.Rows.Count > 0 Then
                    Dim statusSaatIni As String = Convert.ToString(dtStatus.Rows(0)("status"))
                    Dim platSaatIni As String = Convert.ToString(dtStatus.Rows(0)("plate_number"))
                    If String.Equals(statusSaatIni, "Rented", StringComparison.OrdinalIgnoreCase) Then
                        MessageBox.Show(
                            $"Kendaraan {platSaatIni} saat ini sedang berstatus Rented (disewa pelanggan)." & Environment.NewLine &
                            "Selesaikan pengembalian unit terlebih dahulu atau pilih status servis 'Selesai'.",
                            "Kendaraan Sedang Disewa",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        )
                        Return
                    End If
                End If
            End If

            Dim userIdAktif As Integer = If(ModSession.userId > 0, ModSession.userId, 1)

            Using conn As NpgsqlConnection = ModDatabase.GetConnection()
                conn.Open()
                Using trans As NpgsqlTransaction = conn.BeginTransaction()
                    Try
                        Dim sqlInsert As String = "INSERT INTO operational_expenses (vehicle_id, user_id, expense_category, title, vendor_or_workshop, amount, expense_date, maintenance_status, notes) " &
                                                  "VALUES (@vehicleId, @userId, @category, @title, @vendor, @amount, @expenseDate, @maintenanceStatus, @notes);"
                        Using cmd As New NpgsqlCommand(sqlInsert, conn, trans)
                            If adalahServis AndAlso vehicleIdTerpilih > 0 Then
                                cmd.Parameters.AddWithValue("@vehicleId", vehicleIdTerpilih)
                            Else
                                cmd.Parameters.AddWithValue("@vehicleId", DBNull.Value)
                            End If

                            cmd.Parameters.AddWithValue("@userId", userIdAktif)
                            cmd.Parameters.AddWithValue("@category", kategoriTerpilih)
                            cmd.Parameters.AddWithValue("@title", txtJudul.Text.Trim())
                            cmd.Parameters.AddWithValue("@vendor", txtVendor.Text.Trim())
                            cmd.Parameters.AddWithValue("@amount", nominalValid)
                            cmd.Parameters.Add(New NpgsqlParameter("@expenseDate", NpgsqlDbType.Date) With {.Value = DateOnly.FromDateTime(dtpTanggal.Value.Date)})
                            cmd.Parameters.AddWithValue("@maintenanceStatus", statusServisTerpilih)
                            cmd.Parameters.AddWithValue("@notes", txtCatatan.Text.Trim())
                            cmd.ExecuteNonQuery()
                        End Using

                        If adalahServis AndAlso vehicleIdTerpilih > 0 AndAlso String.Equals(statusServisTerpilih, "Dalam Proses", StringComparison.OrdinalIgnoreCase) Then
                            Dim sqlUpdateVehicle As String = "UPDATE vehicles SET status = 'Maintenance' WHERE vehicle_id = @vehicleId;"
                            Using cmdVehicle As New NpgsqlCommand(sqlUpdateVehicle, conn, trans)
                                cmdVehicle.Parameters.AddWithValue("@vehicleId", vehicleIdTerpilih)
                                cmdVehicle.ExecuteNonQuery()
                            End Using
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
            MessageBox.Show("Gagal menyimpan data operasional:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidasiInput(ByRef nominalOut As Decimal) As Boolean
        errOperational.Clear()
        Dim valid As Boolean = True

        Dim kategoriTerpilih As String = Convert.ToString(cboKategori.SelectedItem)
        Dim adalahServis As Boolean = String.Equals(kategoriTerpilih, "Servis Kendaraan", StringComparison.OrdinalIgnoreCase)

        If adalahServis Then
            If cboKendaraan.SelectedValue Is Nothing OrElse Not (TypeOf cboKendaraan.SelectedValue Is Integer) Then
                errOperational.SetError(cboKendaraan, "Pilih unit kendaraan yang diservis.")
                valid = False
            End If
        End If

        If String.IsNullOrWhiteSpace(txtJudul.Text) Then
            errOperational.SetError(txtJudul, "Judul / keterangan pengeluaran wajib diisi.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtVendor.Text) Then
            errOperational.SetError(txtVendor, "Nama bengkel atau vendor wajib diisi.")
            valid = False
        End If

        If Not ModHelper.TryParseNominal(txtNominal.Text, nominalOut) OrElse nominalOut <= 0D Then
            errOperational.SetError(txtNominal, "Nominal biaya harus berupa angka lebih dari 0.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
