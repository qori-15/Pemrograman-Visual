Option Strict On
Option Explicit On

Imports System.Data
Imports System.Drawing
Imports Npgsql

Public Class FrmCustomerDialog
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property customerId As Integer = 0

    Private base64Identitas As String = String.Empty

    Private Sub FrmCustomerDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnSimpan
        Me.CancelButton = btnBatal
        btnPilihFoto.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnHapusFoto.FlatAppearance.MouseOverBackColor = ModTheme.ColorDangerHoverSoft
        btnSimpan.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnBatal.FlatAppearance.MouseOverBackColor = ModTheme.ColorNeutralHover
        errCustomer.Clear()

        If customerId = 0 Then
            Me.Text = "Tambah Data Pelanggan"
            lblJudulDialog.Text = "Tambah Data Pelanggan"
            base64Identitas = String.Empty
            picFotoIdentitas.BorderStyle = BorderStyle.None
            picFotoIdentitas.Image = ModHelper.BuatGambarEmptyState(236, 174, "Belum Ada Foto KTP/SIM")
        Else
            Me.Text = "Edit Data Pelanggan"
            lblJudulDialog.Text = "Edit Data Pelanggan"
            picFotoIdentitas.BorderStyle = BorderStyle.None
            MuatDetailPelanggan()
        End If
        ModTheme.SesuaikanDialogDenganLayar(Me, True)
    End Sub

    Private Sub MuatDetailPelanggan()
        Try
            Dim sql As String = "SELECT identity_number, full_name, phone_number, COALESCE(email, '') AS email, COALESCE(address, '') AS address, COALESCE(id_card_base64, '') AS id_card_base64 FROM customers WHERE customer_id = @id LIMIT 1;"
            Dim params As New List(Of NpgsqlParameter) From {
                New NpgsqlParameter("@id", customerId)
            }

            Dim dt As DataTable = ModDatabase.ExecuteQuery(sql, params)
            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data pelanggan tidak ditemukan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
                Return
            End If

            Dim row As DataRow = dt.Rows(0)
            txtNoIdentitas.Text = Convert.ToString(row("identity_number"))
            txtNamaLengkap.Text = Convert.ToString(row("full_name"))
            txtNoTelepon.Text = Convert.ToString(row("phone_number"))
            txtEmail.Text = Convert.ToString(row("email"))
            txtAlamat.Text = Convert.ToString(row("address"))

            base64Identitas = Convert.ToString(row("id_card_base64"))
            If picFotoIdentitas.Image IsNot Nothing Then
                picFotoIdentitas.Image.Dispose()
            End If
            Dim imgId As Image = ModHelper.Base64ToImage(base64Identitas)
            picFotoIdentitas.Image = If(imgId, ModHelper.BuatGambarEmptyState(236, 174, "Belum Ada Foto KTP/SIM"))
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pelanggan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnPilihFoto_Click(sender As Object, e As EventArgs) Handles btnPilihFoto.Click
        If ofdGambar.ShowDialog(Me) = DialogResult.OK Then
            Try
                Using gambarDariFile As Image = Image.FromFile(ofdGambar.FileName)
                    base64Identitas = ModHelper.ImageToCompressedBase64(gambarDariFile)
                End Using

                If picFotoIdentitas.Image IsNot Nothing Then
                    picFotoIdentitas.Image.Dispose()
                End If
                picFotoIdentitas.Image = ModHelper.Base64ToImage(base64Identitas)
            Catch ex As Exception
                MessageBox.Show("Gagal memuat file gambar:" & Environment.NewLine & ex.Message, "Kesalahan Gambar", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnHapusFoto_Click(sender As Object, e As EventArgs) Handles btnHapusFoto.Click
        If picFotoIdentitas.Image IsNot Nothing Then
            picFotoIdentitas.Image.Dispose()
        End If
        picFotoIdentitas.Image = ModHelper.BuatGambarEmptyState(236, 174, "Belum Ada Foto KTP/SIM")
        base64Identitas = String.Empty
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If Not ValidasiInput() Then
            Return
        End If

        Try
            Dim sqlCek As String = "SELECT COUNT(*) FROM customers WHERE identity_number = @nik AND customer_id <> @id;"
            Dim paramsCek As New List(Of NpgsqlParameter) From {
                New NpgsqlParameter("@nik", txtNoIdentitas.Text.Trim()),
                New NpgsqlParameter("@id", customerId)
            }
            Dim jumlahDuplikat As Integer = ModHelper.ToSafeInteger(ModDatabase.ExecuteScalar(sqlCek, paramsCek))

            If jumlahDuplikat > 0 Then
                errCustomer.SetError(txtNoIdentitas, "Nomor identitas sudah terdaftar pada pelanggan lain.")
                MessageBox.Show("Nomor identitas (NIK / SIM) tersebut sudah terdaftar di sistem.", "Duplikasi Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtNoIdentitas.Focus()
                Return
            End If

            Dim sqlSimpan As String
            If customerId = 0 Then
                sqlSimpan = "INSERT INTO customers (identity_number, full_name, phone_number, email, address, id_card_base64) " &
                            "VALUES (@nik, @nama, @telepon, @email, @alamat, @foto);"
            Else
                sqlSimpan = "UPDATE customers SET identity_number = @nik, full_name = @nama, phone_number = @telepon, " &
                            "email = @email, address = @alamat, id_card_base64 = @foto WHERE customer_id = @id;"
            End If

            Dim nilaiFotoDb As Object = If(String.IsNullOrWhiteSpace(base64Identitas), CType(DBNull.Value, Object), CType(base64Identitas, Object))

            Dim paramsSimpan As New List(Of NpgsqlParameter) From {
                New NpgsqlParameter("@nik", txtNoIdentitas.Text.Trim()),
                New NpgsqlParameter("@nama", txtNamaLengkap.Text.Trim()),
                New NpgsqlParameter("@telepon", txtNoTelepon.Text.Trim()),
                New NpgsqlParameter("@email", txtEmail.Text.Trim()),
                New NpgsqlParameter("@alamat", txtAlamat.Text.Trim()),
                New NpgsqlParameter("@foto", nilaiFotoDb)
            }

            If customerId > 0 Then
                paramsSimpan.Add(New NpgsqlParameter("@id", customerId))
            End If

            ModDatabase.ExecuteNonQuery(sqlSimpan, paramsSimpan)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data pelanggan:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidasiInput() As Boolean
        errCustomer.Clear()
        Dim valid As Boolean = True

        If String.IsNullOrWhiteSpace(txtNoIdentitas.Text) Then
            errCustomer.SetError(txtNoIdentitas, "Nomor identitas (NIK / SIM) wajib diisi.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtNamaLengkap.Text) Then
            errCustomer.SetError(txtNamaLengkap, "Nama lengkap pelanggan wajib diisi.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtNoTelepon.Text) Then
            errCustomer.SetError(txtNoTelepon, "Nomor telepon pelanggan wajib diisi.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub FrmCustomerDialog_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        ModHelper.BersihkanGambarKontrol(Me)
    End Sub
End Class
