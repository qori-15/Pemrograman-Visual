Option Strict On
Option Explicit On

Imports System.Data
Imports Npgsql

Public Class FrmUserDialog
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property userId As Integer = 0

    Private Sub FrmUserDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnSimpan
        Me.CancelButton = btnBatal
        btnSimpan.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
        btnBatal.FlatAppearance.MouseOverBackColor = ModTheme.ColorNeutralHover
        errUser.Clear()

        If userId = 0 Then
            Me.Text = "Tambah Akun Pengguna"
            lblJudulDialog.Text = "Tambah Akun Pengguna"
            lblPassword.Text = "Password *"
            lblInfoPassword.Visible = False
            cboRole.SelectedItem = "Petugas"
            chkAktif.Checked = True
        Else
            Me.Text = "Edit Akun Pengguna"
            lblJudulDialog.Text = "Edit Akun Pengguna"
            lblPassword.Text = "Password Baru (Opsional)"
            lblInfoPassword.Visible = True
            MuatDetailUser()
        End If
        ModTheme.SesuaikanDialogDenganLayar(Me, True)
    End Sub

    Private Sub MuatDetailUser()
        Try
            Dim sql As String = "SELECT username, full_name, role, is_active FROM users WHERE user_id = @id LIMIT 1;"
            Dim dt As DataTable = ModDatabase.ExecuteQuery(sql, New List(Of NpgsqlParameter) From {
                New NpgsqlParameter("@id", userId)
            })

            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data pengguna tidak ditemukan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
                Return
            End If

            Dim row As DataRow = dt.Rows(0)
            txtUsername.Text = Convert.ToString(row("username"))
            txtNamaLengkap.Text = Convert.ToString(row("full_name"))
            txtPassword.Clear()

            Dim roleTeks As String = Convert.ToString(row("role"))
            If Not cboRole.Items.Contains(roleTeks) AndAlso Not String.IsNullOrEmpty(roleTeks) Then
                cboRole.Items.Add(roleTeks)
            End If
            cboRole.SelectedItem = roleTeks

            chkAktif.Checked = Convert.ToBoolean(row("is_active"))
            If userId = ModSession.userId Then
                chkAktif.Enabled = False
            Else
                chkAktif.Enabled = True
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pengguna:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If Not ValidasiInput() Then
            Return
        End If

        If userId > 0 AndAlso userId = ModSession.userId AndAlso Not chkAktif.Checked Then
            MessageBox.Show("Anda tidak dapat menonaktifkan akun yang sedang digunakan saat ini.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            chkAktif.Checked = True
            Return
        End If

        Try
            Dim sqlCek As String = "SELECT COUNT(*) FROM users WHERE LOWER(username) = LOWER(@username) AND user_id <> @id;"
            Dim jumlahDuplikat As Integer = ModHelper.ToSafeInteger(ModDatabase.ExecuteScalar(sqlCek, New List(Of NpgsqlParameter) From {
                New NpgsqlParameter("@username", txtUsername.Text.Trim()),
                New NpgsqlParameter("@id", userId)
            }))

            If jumlahDuplikat > 0 Then
                errUser.SetError(txtUsername, "Username sudah digunakan oleh akun lain.")
                MessageBox.Show("Username tersebut sudah terdaftar. Silakan gunakan username lain.", "Duplikasi Username", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtUsername.Focus()
                Return
            End If

            Dim sqlSimpan As String
            Dim params As New List(Of NpgsqlParameter) From {
                New NpgsqlParameter("@username", txtUsername.Text.Trim()),
                New NpgsqlParameter("@fullName", txtNamaLengkap.Text.Trim()),
                New NpgsqlParameter("@role", Convert.ToString(cboRole.SelectedItem)),
                New NpgsqlParameter("@isActive", chkAktif.Checked)
            }

            If userId = 0 Then
                Dim hashBaru As String = ModHelper.ComputeSha256Hash(txtPassword.Text)
                sqlSimpan = "INSERT INTO users (username, password_hash, full_name, role, is_active) " &
                            "VALUES (@username, @passwordHash, @fullName, @role, @isActive);"
                params.Add(New NpgsqlParameter("@passwordHash", hashBaru))
            Else
                If String.IsNullOrWhiteSpace(txtPassword.Text) Then
                    sqlSimpan = "UPDATE users SET username = @username, full_name = @fullName, role = @role, is_active = @isActive WHERE user_id = @id;"
                Else
                    Dim hashBaru As String = ModHelper.ComputeSha256Hash(txtPassword.Text)
                    sqlSimpan = "UPDATE users SET username = @username, password_hash = @passwordHash, full_name = @fullName, role = @role, is_active = @isActive WHERE user_id = @id;"
                    params.Add(New NpgsqlParameter("@passwordHash", hashBaru))
                End If
                params.Add(New NpgsqlParameter("@id", userId))
            End If

            ModDatabase.ExecuteNonQuery(sqlSimpan, params)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data pengguna:" & Environment.NewLine & ex.Message, "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidasiInput() As Boolean
        errUser.Clear()
        Dim valid As Boolean = True

        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            errUser.SetError(txtUsername, "Username wajib diisi.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtNamaLengkap.Text) Then
            errUser.SetError(txtNamaLengkap, "Nama lengkap wajib diisi.")
            valid = False
        End If

        If userId = 0 AndAlso String.IsNullOrWhiteSpace(txtPassword.Text) Then
            errUser.SetError(txtPassword, "Password wajib diisi untuk akun baru.")
            valid = False
        End If

        If cboRole.SelectedIndex < 0 Then
            errUser.SetError(cboRole, "Pilih role akun pengguna.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
