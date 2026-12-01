Option Strict On
Option Explicit On

Imports System.Data
Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Globalization
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography
Imports System.Text
Imports System.Windows.Forms
Imports Npgsql

Public Module ModHelper
    Public Const MOD_ALT As Integer = &H1
    Public Const MOD_CONTROL As Integer = &H2
    Public Const WM_HOTKEY As Integer = &H312
    Public Const HOTKEY_LOCK_ID As Integer = 100

    Public ReadOnly BudayaId As New CultureInfo("id-ID")
    Private skemaSopirSudahSiap As Boolean = False
    Private skemaPromoSudahSiap As Boolean = False

    <DllImport("user32.dll", SetLastError:=True)>
    Public Function RegisterHotKey(hWnd As IntPtr, id As Integer, fsModifiers As Integer, vk As Integer) As Boolean
    End Function

    <DllImport("user32.dll", SetLastError:=True)>
    Public Function UnregisterHotKey(hWnd As IntPtr, id As Integer) As Boolean
    End Function

    Public Function ComputeSha256Hash(rawText As String) As String
        If String.IsNullOrEmpty(rawText) Then
            Return String.Empty
        End If

        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(rawText)
            Dim hashBytes As Byte() = sha256.ComputeHash(bytes)
            Dim sb As New StringBuilder(64)
            For Each b As Byte In hashBytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    Public Function FormatRupiah(nominal As Decimal) As String
        Return String.Format(BudayaId, "Rp {0:N0}", nominal)
    End Function

    Public Function ToSafeInteger(nilaiDb As Object) As Integer
        If nilaiDb Is Nothing OrElse IsDBNull(nilaiDb) Then
            Return 0
        End If
        Return Convert.ToInt32(nilaiDb)
    End Function

    Public Function ToSafeDecimal(nilaiDb As Object) As Decimal
        If nilaiDb Is Nothing OrElse IsDBNull(nilaiDb) Then
            Return 0D
        End If
        Return Convert.ToDecimal(nilaiDb)
    End Function

    Public Function ToSafeDateTime(nilaiDb As Object) As DateTime
        If nilaiDb Is Nothing OrElse nilaiDb Is DBNull.Value Then
            Return Date.Today
        End If
        If TypeOf nilaiDb Is DateOnly Then
            Return DirectCast(nilaiDb, DateOnly).ToDateTime(TimeOnly.MinValue)
        End If
        If TypeOf nilaiDb Is DateTime Then
            Return DirectCast(nilaiDb, DateTime)
        End If
        Return Convert.ToDateTime(nilaiDb)
    End Function

    Public Function TryParseNominal(teks As String, ByRef hasil As Decimal) As Boolean
        hasil = 0D
        If String.IsNullOrWhiteSpace(teks) Then
            Return False
        End If
        Dim teksBersih As String = teks.Trim().Replace(".", "").Replace(",", "")
        Return Decimal.TryParse(teksBersih, NumberStyles.Any, CultureInfo.InvariantCulture, hasil)
    End Function

    Public Function AmbilBarisTerpilih(dgv As DataGridView) As DataGridViewRow
        If dgv Is Nothing Then
            Return Nothing
        End If
        If dgv.SelectedRows.Count > 0 Then
            Return dgv.SelectedRows(0)
        End If
        Return dgv.CurrentRow
    End Function

    Public Sub BersihkanGambarKontrol(induk As Control)
        If induk Is Nothing Then Return
        For Each ctrl As Control In induk.Controls
            Dim pic As PictureBox = TryCast(ctrl, PictureBox)
            If pic IsNot Nothing AndAlso pic.Image IsNot Nothing Then
                Dim imgLama As Image = pic.Image
                pic.Image = Nothing
                imgLama.Dispose()
            End If
            If ctrl.HasChildren Then
                BersihkanGambarKontrol(ctrl)
            End If
        Next
    End Sub

    Public Function ImageToCompressedBase64(gambarAsli As Image, Optional maxLebar As Integer = 360, Optional maxTinggi As Integer = 270) As String
        If gambarAsli Is Nothing Then
            Return String.Empty
        End If

        Dim lebarAsli As Integer = gambarAsli.Width
        Dim tinggiAsli As Integer = gambarAsli.Height
        Dim lebarBaru As Integer = lebarAsli
        Dim tinggiBaru As Integer = tinggiAsli

        If lebarAsli > maxLebar OrElse tinggiAsli > maxTinggi Then
            Dim rasioLebar As Double = CDbl(maxLebar) / CDbl(lebarAsli)
            Dim rasioTinggi As Double = CDbl(maxTinggi) / CDbl(tinggiAsli)
            Dim rasioSkala As Double = Math.Min(rasioLebar, rasioTinggi)

            lebarBaru = Math.Max(1, CInt(Math.Round(lebarAsli * rasioSkala)))
            tinggiBaru = Math.Max(1, CInt(Math.Round(tinggiAsli * rasioSkala)))
        End If

        Using bmpBaru As New Bitmap(lebarBaru, tinggiBaru)
            Using g As Graphics = Graphics.FromImage(bmpBaru)
                g.Clear(Color.White)
                g.InterpolationMode = InterpolationMode.HighQualityBicubic
                g.SmoothingMode = SmoothingMode.HighQuality
                g.PixelOffsetMode = PixelOffsetMode.HighQuality
                g.DrawImage(gambarAsli, 0, 0, lebarBaru, tinggiBaru)
            End Using

            Using ms As New MemoryStream()
                Dim codecJpeg As ImageCodecInfo = AmbilEncoderJpeg()
                If codecJpeg IsNot Nothing Then
                    Using encParams As New EncoderParameters(1)
                        encParams.Param(0) = New EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 75L)
                        bmpBaru.Save(ms, codecJpeg, encParams)
                    End Using
                Else
                    bmpBaru.Save(ms, ImageFormat.Jpeg)
                End If

                Return Convert.ToBase64String(ms.ToArray())
            End Using
        End Using
    End Function

    Private Function AmbilEncoderJpeg() As ImageCodecInfo
        Dim daftarCodec As ImageCodecInfo() = ImageCodecInfo.GetImageEncoders()
        For Each codec As ImageCodecInfo In daftarCodec
            If codec.FormatID = ImageFormat.Jpeg.Guid Then
                Return codec
            End If
        Next
        Return Nothing
    End Function

    Public Function Base64ToImage(teksBase64 As String) As Image
        If String.IsNullOrWhiteSpace(teksBase64) Then
            Return Nothing
        End If

        Try
            Dim bytes As Byte() = Convert.FromBase64String(teksBase64.Trim())
            Using ms As New MemoryStream(bytes)
                Using imgTemp As Image = Image.FromStream(ms)
                    Return New Bitmap(imgTemp)
                End Using
            End Using
        Catch
            Return Nothing
        End Try
    End Function

    Public Sub TampilkanPratinjauFoto(gambar As Image, judul As String)
        If gambar Is Nothing Then
            Return
        End If

        Using frmPopup As New Form()
            frmPopup.Text = judul
            frmPopup.Size = New Size(720, 540)
            frmPopup.StartPosition = FormStartPosition.CenterParent
            frmPopup.FormBorderStyle = FormBorderStyle.FixedDialog
            frmPopup.MaximizeBox = False
            frmPopup.MinimizeBox = False
            frmPopup.ShowInTaskbar = False
            frmPopup.BackColor = ModTheme.ColorSidebar
            frmPopup.KeyPreview = True

            Dim picZoom As New PictureBox() With {
                .Dock = DockStyle.Fill,
                .SizeMode = PictureBoxSizeMode.Zoom,
                .Image = gambar,
                .Cursor = Cursors.Hand,
                .BackColor = ModTheme.ColorSidebar
            }

            Dim lblPetunjuk As New Label() With {
                .Dock = DockStyle.Bottom,
                .Height = 32,
                .Text = "Klik gambar atau tekan ESC untuk menutup",
                .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .BackColor = ModTheme.ColorSidebarActive,
                .TextAlign = ContentAlignment.MiddleCenter
            }

            AddHandler picZoom.Click, Sub(s As Object, ev As EventArgs) frmPopup.Close()
            AddHandler lblPetunjuk.Click, Sub(s As Object, ev As EventArgs) frmPopup.Close()
            AddHandler frmPopup.KeyDown, Sub(s As Object, ev As KeyEventArgs)
                                             If ev.KeyCode = Keys.Escape Then
                                                 frmPopup.Close()
                                             End If
                                         End Sub

            frmPopup.Controls.Add(picZoom)
            frmPopup.Controls.Add(lblPetunjuk)
            ModTheme.SesuaikanDialogDenganLayar(frmPopup, False)
            frmPopup.ShowDialog()
        End Using
    End Sub

    Public Sub TampilkanPopupRiwayatSewa(
        judul As String,
        subjudul As String,
        headerKolomRelasi As String,
        dtRiwayat As DataTable,
        Optional owner As IWin32Window = Nothing
    )
        Using frmPopup As New Form()
            frmPopup.Text = judul
            frmPopup.Size = New Size(820, 480)
            frmPopup.StartPosition = FormStartPosition.CenterParent
            frmPopup.FormBorderStyle = FormBorderStyle.FixedDialog
            frmPopup.MaximizeBox = False
            frmPopup.MinimizeBox = False
            frmPopup.ShowInTaskbar = False
            frmPopup.BackColor = ModTheme.ColorBackground
            frmPopup.KeyPreview = True

            Dim pnlHeader As New Panel() With {
                .Dock = DockStyle.Top,
                .Height = 64,
                .BackColor = ModTheme.ColorSidebar,
                .Padding = New Padding(18, 10, 18, 10)
            }
            Dim lblJudul As New Label() With {
                .AutoEllipsis = True,
                .Location = New Point(18, 10),
                .Size = New Size(760, 24),
                .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
                .ForeColor = Color.White,
                .Text = judul
            }
            Dim lblSub As New Label() With {
                .AutoEllipsis = True,
                .Location = New Point(18, 36),
                .Size = New Size(760, 18),
                .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
                .ForeColor = ModTheme.ColorGold,
                .Text = subjudul
            }
            pnlHeader.Controls.Add(lblJudul)
            pnlHeader.Controls.Add(lblSub)

            Dim pnlFooter As New Panel() With {
                .Dock = DockStyle.Bottom,
                .Height = 54,
                .BackColor = ModTheme.ColorBackground,
                .Padding = New Padding(16, 6, 16, 14)
            }

            Dim jumlahBaris As Integer = If(dtRiwayat IsNot Nothing, dtRiwayat.Rows.Count, 0)
            Dim totalNilai As Decimal = 0D
            If dtRiwayat IsNot Nothing AndAlso dtRiwayat.Columns.Contains("total_rent_cost") Then
                For Each row As DataRow In dtRiwayat.Rows
                    totalNilai += ToSafeDecimal(row("total_rent_cost"))
                Next
            End If

            Dim lblRingkasan As New Label() With {
                .Dock = DockStyle.Fill,
                .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold),
                .ForeColor = ModTheme.ColorTextSecondary,
                .Text = $"Total {jumlahBaris} transaksi  |  Akumulasi Biaya: {FormatRupiah(totalNilai)}",
                .TextAlign = ContentAlignment.MiddleLeft
            }

            Dim btnTutup As New RoundedButton() With {
                .AutoSize = False,
                .BackColor = ModTheme.ColorAccent,
                .BorderColor = Color.Transparent,
                .BorderThickness = 0,
                .CornerRadius = 8,
                .Cursor = Cursors.Hand,
                .Dock = DockStyle.Right,
                .FlatStyle = FlatStyle.Flat,
                .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold),
                .ForeColor = Color.White,
                .Size = New Size(96, 34),
                .Text = "Tutup",
                .TextAlign = ContentAlignment.MiddleCenter,
                .UseVisualStyleBackColor = False
            }
            btnTutup.FlatAppearance.BorderSize = 0
            btnTutup.FlatAppearance.MouseOverBackColor = ModTheme.ColorAccentHover
            AddHandler btnTutup.Click, Sub(s As Object, ev As EventArgs) frmPopup.Close()

            pnlFooter.Controls.Add(lblRingkasan)
            pnlFooter.Controls.Add(btnTutup)

            Dim pnlBody As New Panel() With {
                .Dock = DockStyle.Fill,
                .Padding = New Padding(16, 14, 16, 8)
            }
            Dim pnlCard As New RoundedPanel() With {
                .Dock = DockStyle.Fill,
                .CornerRadius = 12,
                .BackColor = Color.White,
                .BorderColor = ModTheme.ColorBorder,
                .BorderThickness = 1,
                .Padding = New Padding(12)
            }

            If jumlahBaris = 0 Then
                Dim lblKosong As New Label() With {
                    .Dock = DockStyle.Fill,
                    .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
                    .ForeColor = ModTheme.ColorTextSecondary,
                    .Text = "Belum ada riwayat transaksi sewa untuk data ini.",
                    .TextAlign = ContentAlignment.MiddleCenter
                }
                pnlCard.Controls.Add(lblKosong)
            Else
                Dim dgvRiwayat As New DataGridView() With {
                    .Dock = DockStyle.Fill,
                    .ShowCellToolTips = True
                }
                ModTheme.StyleDataGridView(dgvRiwayat)
                dgvRiwayat.ColumnHeadersHeight = 36
                dgvRiwayat.RowTemplate.Height = 34
                dgvRiwayat.DataSource = dtRiwayat

                AddHandler dgvRiwayat.CellFormatting,
                    Sub(s As Object, ev As DataGridViewCellFormattingEventArgs)
                        If ev.RowIndex < 0 OrElse ev.Value Is Nothing OrElse IsDBNull(ev.Value) Then Return
                        Dim baris As DataGridViewRow = dgvRiwayat.Rows(ev.RowIndex)
                        Dim terlambat As Boolean = False

                        If dgvRiwayat.Columns.Contains("status") AndAlso dgvRiwayat.Columns.Contains("end_date") Then
                            Dim st As String = Convert.ToString(baris.Cells("status").Value)
                            Dim tglAkhir As DateTime = ToSafeDateTime(baris.Cells("end_date").Value).Date
                            If String.Equals(st, "Active", StringComparison.OrdinalIgnoreCase) AndAlso tglAkhir < DateTime.Today Then
                                terlambat = True
                            End If
                        End If

                        Dim colName As String = dgvRiwayat.Columns(ev.ColumnIndex).Name
                        If colName = "periode" AndAlso terlambat AndAlso ev.CellStyle IsNot Nothing Then
                            ev.CellStyle.ForeColor = ModTheme.ColorDanger
                            ev.CellStyle.Font = ModTheme.FontGridBold
                        ElseIf colName = "total_rent_cost" Then
                            ev.Value = FormatRupiah(ToSafeDecimal(ev.Value))
                            ev.FormattingApplied = True
                        ElseIf colName = "remaining_balance" Then
                            Dim sisa As Decimal = ToSafeDecimal(ev.Value)
                            ev.Value = FormatRupiah(sisa)
                            If sisa > 0D AndAlso ev.CellStyle IsNot Nothing Then
                                ev.CellStyle.ForeColor = ModTheme.ColorAccentHover
                                ev.CellStyle.Font = ModTheme.FontGridBold
                            End If
                            ev.FormattingApplied = True
                        ElseIf colName = "status" AndAlso ev.CellStyle IsNot Nothing Then
                            ev.CellStyle.Font = ModTheme.FontGridBold
                            If terlambat Then
                                ev.Value = "Active (Terlambat)"
                                ev.CellStyle.ForeColor = ModTheme.ColorDanger
                                ev.FormattingApplied = True
                            End If
                        End If
                    End Sub

                AddHandler dgvRiwayat.CellPainting,
                    Sub(s As Object, ev As DataGridViewCellPaintingEventArgs)
                        If ev.RowIndex < 0 OrElse ev.ColumnIndex < 0 Then Return
                        If dgvRiwayat.Columns(ev.ColumnIndex).Name = "status" Then
                            ModTheme.GambarPilStatusGrid(dgvRiwayat, ev)
                        End If
                    End Sub

                pnlCard.Controls.Add(dgvRiwayat)

                If dgvRiwayat.Columns.Contains("end_date") Then
                    dgvRiwayat.Columns("end_date").Visible = False
                End If
                If dgvRiwayat.Columns.Contains("rental_code") Then
                    dgvRiwayat.Columns("rental_code").HeaderText = "Kode Sewa"
                    dgvRiwayat.Columns("rental_code").MinimumWidth = 115
                    dgvRiwayat.Columns("rental_code").FillWeight = 16
                    ModTheme.AturRataKiriKolom(dgvRiwayat, "rental_code")
                End If
                If dgvRiwayat.Columns.Contains("info_relasi") Then
                    dgvRiwayat.Columns("info_relasi").HeaderText = headerKolomRelasi
                    dgvRiwayat.Columns("info_relasi").MinimumWidth = 165
                    dgvRiwayat.Columns("info_relasi").FillWeight = 25
                    ModTheme.AturRataKiriKolom(dgvRiwayat, "info_relasi")
                End If
                If dgvRiwayat.Columns.Contains("periode") Then
                    dgvRiwayat.Columns("periode").HeaderText = "Periode Sewa"
                    dgvRiwayat.Columns("periode").MinimumWidth = 120
                    dgvRiwayat.Columns("periode").FillWeight = 18
                    ModTheme.AturRataTengahKolom(dgvRiwayat, "periode")
                End If
                If dgvRiwayat.Columns.Contains("total_rent_cost") Then
                    dgvRiwayat.Columns("total_rent_cost").HeaderText = "Total Biaya"
                    dgvRiwayat.Columns("total_rent_cost").MinimumWidth = 92
                    dgvRiwayat.Columns("total_rent_cost").FillWeight = 13
                    ModTheme.AturRataKananKolom(dgvRiwayat, "total_rent_cost")
                End If
                If dgvRiwayat.Columns.Contains("remaining_balance") Then
                    dgvRiwayat.Columns("remaining_balance").HeaderText = "Sisa Tagihan"
                    dgvRiwayat.Columns("remaining_balance").MinimumWidth = 92
                    dgvRiwayat.Columns("remaining_balance").FillWeight = 13
                    ModTheme.AturRataKananKolom(dgvRiwayat, "remaining_balance")
                End If
                If dgvRiwayat.Columns.Contains("status") Then
                    dgvRiwayat.Columns("status").HeaderText = "Status"
                    dgvRiwayat.Columns("status").MinimumWidth = 115
                    dgvRiwayat.Columns("status").FillWeight = 15
                    ModTheme.AturRataTengahKolom(dgvRiwayat, "status")
                End If
            End If

            pnlBody.Controls.Add(pnlCard)
            frmPopup.CancelButton = btnTutup
            AddHandler frmPopup.KeyDown, Sub(s As Object, ev As KeyEventArgs)
                                             If ev.KeyCode = Keys.Escape Then
                                                 frmPopup.Close()
                                             End If
                                         End Sub

            frmPopup.Controls.Add(pnlBody)
            frmPopup.Controls.Add(pnlFooter)
            frmPopup.Controls.Add(pnlHeader)
            ModTheme.SesuaikanDialogDenganLayar(frmPopup, False)
            If owner IsNot Nothing Then
                frmPopup.ShowDialog(owner)
            Else
                frmPopup.ShowDialog()
            End If
        End Using
    End Sub

    Public Function BuatGambarEmptyState(lebar As Integer, tinggi As Integer, teksKeterangan As String) As Bitmap
        Dim lbr As Integer = Math.Max(100, lebar)
        Dim tgg As Integer = Math.Max(80, tinggi)
        Dim bmp As New Bitmap(lbr, tgg)

        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.Clear(ModTheme.ColorBackground)

            Dim marginDalam As Integer = 12
            Dim rectBingkai As New Rectangle(marginDalam, marginDalam, lbr - (marginDalam * 2), tgg - (marginDalam * 2))

            Using penaPutus As New Pen(ModTheme.ColorInputBorder, 1.5F)
                penaPutus.DashStyle = DashStyle.Dash
                g.DrawRectangle(penaPutus, rectBingkai)
            End Using

            Using fontTeks As New Font("Segoe UI", 9.0F, FontStyle.Bold),
                  kuasTeks As New SolidBrush(ModTheme.ColorTextSecondary),
                  formatTengah As New StringFormat() With {
                      .Alignment = StringAlignment.Center,
                      .LineAlignment = StringAlignment.Center
                  }
                Dim rectTeks As New RectangleF(CSng(marginDalam + 8), CSng(marginDalam + 8), CSng(rectBingkai.Width - 16), CSng(rectBingkai.Height - 16))
                g.DrawString(teksKeterangan, fontTeks, kuasTeks, rectTeks, formatTengah)
            End Using
        End Using

        Return bmp
    End Function

    Public Function NormalisasiNomorWhatsApp(nomorRaw As String) As String
        If String.IsNullOrWhiteSpace(nomorRaw) Then Return String.Empty

        Dim sb As New StringBuilder()
        For Each ch As Char In nomorRaw
            If Char.IsDigit(ch) Then
                sb.Append(ch)
            End If
        Next

        Dim digit As String = sb.ToString()
        If digit.Length < 9 Then Return String.Empty

        If digit.StartsWith("0") Then
            digit = "62" & digit.Substring(1)
        ElseIf digit.StartsWith("8") Then
            digit = "62" & digit
        End If

        Return digit
    End Function

    Public Sub BukaWhatsAppTransaksi(rentalId As Integer, Optional owner As IWin32Window = Nothing)
        If rentalId <= 0 Then Return

        Try
            Dim sql As String = "SELECT r.rental_code, r.start_date, r.end_date, r.total_rent_cost, r.dp_paid, r.remaining_balance, r.status, " &
                                "c.full_name, COALESCE(c.phone_number, '') AS phone_number, " &
                                "v.plate_number, v.brand, v.model " &
                                "FROM rentals r " &
                                "INNER JOIN customers c ON r.customer_id = c.customer_id " &
                                "INNER JOIN vehicles v ON r.vehicle_id = v.vehicle_id " &
                                "WHERE r.rental_id = @id LIMIT 1;"
            Dim dt As DataTable = ModDatabase.ExecuteQuery(sql, New List(Of NpgsqlParameter) From {New NpgsqlParameter("@id", rentalId)})

            If dt.Rows.Count = 0 Then
                MessageBox.Show("Data transaksi tidak ditemukan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim row As DataRow = dt.Rows(0)
            Dim nama As String = Convert.ToString(row("full_name"))
            Dim nomorWa As String = NormalisasiNomorWhatsApp(Convert.ToString(row("phone_number")))
            If String.IsNullOrEmpty(nomorWa) Then
                MessageBox.Show($"Nomor WhatsApp / telepon pelanggan {nama} belum terdaftar atau tidak valid.", "Nomor Telepon Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim kodeSewa As String = Convert.ToString(row("rental_code"))
            Dim unitInfo As String = $"{row("plate_number")} ({row("brand")} {row("model")})"
            Dim tglMulai As DateTime = ToSafeDateTime(row("start_date")).Date
            Dim tglKembali As DateTime = ToSafeDateTime(row("end_date")).Date
            Dim totalBiaya As Decimal = ToSafeDecimal(row("total_rent_cost"))
            Dim sudahBayar As Decimal = ToSafeDecimal(row("dp_paid"))
            Dim sisaTagihan As Decimal = ToSafeDecimal(row("remaining_balance"))
            Dim statusSewa As String = Convert.ToString(row("status"))
            Dim terlambat As Boolean = String.Equals(statusSewa, "Active", StringComparison.OrdinalIgnoreCase) AndAlso tglKembali < DateTime.Today

            Dim sbPesan As New StringBuilder()
            If terlambat Then
                Dim hariTelat As Integer = Math.Max(1, (DateTime.Today - tglKembali).Days)
                sbPesan.AppendLine($"Halo *{nama}*,")
                sbPesan.AppendLine($"Pengingat dari *RentFlow*: masa sewa unit *{unitInfo}* (Kode: *{kodeSewa}*) telah melewati jadwal kembali *{tglKembali:dd/MM/yyyy}* ({hariTelat} hari).")
                sbPesan.AppendLine($"Sisa tagihan sewa saat ini: *{FormatRupiah(sisaTagihan)}* (belum termasuk denda keterlambatan jika ada).")
                sbPesan.Append("Mohon konfirmasi pengembalian atau perpanjangan unit. Terima kasih.")
            ElseIf String.Equals(statusSewa, "Reserved", StringComparison.OrdinalIgnoreCase) Then
                sbPesan.AppendLine($"Halo *{nama}*,")
                sbPesan.AppendLine($"Konfirmasi booking *RentFlow* untuk unit *{unitInfo}* (Kode: *{kodeSewa}*).")
                sbPesan.AppendLine($"Jadwal sewa: {tglMulai:dd/MM/yyyy} s.d. {tglKembali:dd/MM/yyyy}.")
                sbPesan.AppendLine($"Total biaya: {FormatRupiah(totalBiaya)} | Sudah dibayar: {FormatRupiah(sudahBayar)} | Sisa: *{FormatRupiah(sisaTagihan)}*.")
                sbPesan.Append("Silakan tunjukkan kode ini saat pengambilan unit. Terima kasih.")
            ElseIf String.Equals(statusSewa, "Completed", StringComparison.OrdinalIgnoreCase) Then
                sbPesan.AppendLine($"Halo *{nama}*,")
                sbPesan.AppendLine($"Terima kasih telah menggunakan layanan *RentFlow* untuk sewa *{unitInfo}* (Kode: *{kodeSewa}*).")
                sbPesan.Append("Transaksi Anda telah selesai dan lunas. Sampai jumpa di perjalanan berikutnya!")
            Else
                sbPesan.AppendLine($"Halo *{nama}*,")
                sbPesan.AppendLine($"Informasi transaksi sewa *RentFlow* (Kode: *{kodeSewa}*):")
                sbPesan.AppendLine($"Unit: *{unitInfo}*")
                sbPesan.AppendLine($"Jadwal Kembali: *{tglKembali:dd/MM/yyyy}*")
                sbPesan.AppendLine($"Total: {FormatRupiah(totalBiaya)} | Dibayar: {FormatRupiah(sudahBayar)} | Sisa Tagihan: *{FormatRupiah(sisaTagihan)}*")
                sbPesan.Append("Terima kasih.")
            End If

            Dim urlWa As String = $"https://wa.me/{nomorWa}?text={Uri.EscapeDataString(sbPesan.ToString())}"
            Process.Start(New ProcessStartInfo With {
                .FileName = urlWa,
                .UseShellExecute = True
            })
        Catch ex As Exception
            MessageBox.Show("Gagal membuka WhatsApp:" & Environment.NewLine & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub PastikanSkemaSopirSiap()
        If skemaSopirSudahSiap Then Return

        Try
            Using conn As NpgsqlConnection = ModDatabase.GetConnection()
                conn.Open()
                Dim sqlSkema As String =
                    "CREATE TABLE IF NOT EXISTS drivers (" &
                    "driver_id SERIAL PRIMARY KEY, " &
                    "full_name VARCHAR(120) NOT NULL, " &
                    "phone_number VARCHAR(30) NOT NULL, " &
                    "license_number VARCHAR(50) NOT NULL, " &
                    "daily_rate NUMERIC(12,2) NOT NULL DEFAULT 0, " &
                    "status VARCHAR(20) NOT NULL DEFAULT 'Available', " &
                    "notes TEXT, " &
                    "created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP" &
                    "); " &
                    "ALTER TABLE rentals ADD COLUMN IF NOT EXISTS driver_id INT NULL REFERENCES drivers(driver_id) ON DELETE SET NULL; " &
                    "ALTER TABLE rentals ADD COLUMN IF NOT EXISTS driver_fee_per_day NUMERIC(12,2) NOT NULL DEFAULT 0;"

                Using cmdSkema As New NpgsqlCommand(sqlSkema, conn)
                    cmdSkema.ExecuteNonQuery()
                End Using

                Dim jumlahSopir As Integer = 0
                Using cmdCek As New NpgsqlCommand("SELECT COUNT(*) FROM drivers;", conn)
                    jumlahSopir = ToSafeInteger(cmdCek.ExecuteScalar())
                End Using

                If jumlahSopir = 0 Then
                    Dim sqlSeed As String =
                        "INSERT INTO drivers (full_name, phone_number, license_number, daily_rate, status, notes) VALUES " &
                        "('Ahmad Fauzi', '081264102211', 'SIM-A 89012451', 150000, 'Available', 'Rute dalam kota & bandara'), " &
                        "('Dedi Kurniawan', '081377829104', 'SIM-B1 85041198', 200000, 'Available', 'Spesialis MPV/SUV & luar kota'), " &
                        "('Rizky Pratama', '082165903344', 'SIM-A 93110762', 175000, 'Available', 'Menguasai matic & manual');"
                    Using cmdSeed As New NpgsqlCommand(sqlSeed, conn)
                        cmdSeed.ExecuteNonQuery()
                    End Using
                End If
            End Using

            skemaSopirSudahSiap = True
        Catch
        End Try
    End Sub

    Public Sub SinkronkanStatusSopir(conn As NpgsqlConnection, trans As NpgsqlTransaction, driverId As Integer)
        If conn Is Nothing OrElse driverId <= 0 Then Return

        Dim statusSaatIni As String = String.Empty
        Using cmdStatus As New NpgsqlCommand("SELECT status FROM drivers WHERE driver_id = @id LIMIT 1;", conn, trans)
            cmdStatus.Parameters.AddWithValue("@id", driverId)
            statusSaatIni = Convert.ToString(cmdStatus.ExecuteScalar())
        End Using

        If String.Equals(statusSaatIni, "Inactive", StringComparison.OrdinalIgnoreCase) Then
            Return
        End If

        Dim jumlahAktif As Integer = 0
        Using cmdAktif As New NpgsqlCommand("SELECT COUNT(*) FROM rentals WHERE driver_id = @id AND status = 'Active';", conn, trans)
            cmdAktif.Parameters.AddWithValue("@id", driverId)
            jumlahAktif = ToSafeInteger(cmdAktif.ExecuteScalar())
        End Using

        Dim statusTarget As String = If(jumlahAktif > 0, "On Duty", "Available")
        Using cmdUpdate As New NpgsqlCommand("UPDATE drivers SET status = @status WHERE driver_id = @id;", conn, trans)
            cmdUpdate.Parameters.AddWithValue("@status", statusTarget)
            cmdUpdate.Parameters.AddWithValue("@id", driverId)
            cmdUpdate.ExecuteNonQuery()
        End Using
    End Sub

    Public Sub PastikanSkemaPromoSiap()
        If skemaPromoSudahSiap Then Return

        Try
            Using conn As NpgsqlConnection = ModDatabase.GetConnection()
                conn.Open()
                Dim sqlSkema As String =
                    "CREATE TABLE IF NOT EXISTS promos (" &
                    "promo_id SERIAL PRIMARY KEY, " &
                    "promo_code VARCHAR(40) NOT NULL UNIQUE, " &
                    "title VARCHAR(120) NOT NULL, " &
                    "discount_type VARCHAR(20) NOT NULL DEFAULT 'Nominal', " &
                    "discount_value NUMERIC(12,2) NOT NULL DEFAULT 0, " &
                    "min_duration_days INT NOT NULL DEFAULT 1, " &
                    "valid_from DATE NOT NULL, " &
                    "valid_until DATE NOT NULL, " &
                    "is_active BOOLEAN NOT NULL DEFAULT TRUE, " &
                    "notes TEXT, " &
                    "created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP" &
                    "); " &
                    "ALTER TABLE rentals ADD COLUMN IF NOT EXISTS promo_code VARCHAR(40) NULL; " &
                    "ALTER TABLE rentals ADD COLUMN IF NOT EXISTS discount_amount NUMERIC(12,2) NOT NULL DEFAULT 0;"

                Using cmdSkema As New NpgsqlCommand(sqlSkema, conn)
                    cmdSkema.ExecuteNonQuery()
                End Using

                Dim jumlahPromo As Integer = 0
                Using cmdCek As New NpgsqlCommand("SELECT COUNT(*) FROM promos;", conn)
                    jumlahPromo = ToSafeInteger(cmdCek.ExecuteScalar())
                End Using

                If jumlahPromo = 0 Then
                    Dim sqlSeed As String =
                        "INSERT INTO promos (promo_code, title, discount_type, discount_value, min_duration_days, valid_from, valid_until, is_active, notes) VALUES " &
                        "('HEMAT10', 'Diskon 10% Sewa Minimal 2 Hari', 'Persen', 10, 2, CURRENT_DATE - 7, CURRENT_DATE + 90, TRUE, 'Berlaku untuk semua unit minimal 2 hari sewa'), " &
                        "('POTONG50', 'Potongan Langsung Rp 50.000', 'Nominal', 50000, 1, CURRENT_DATE - 7, CURRENT_DATE + 90, TRUE, 'Potongan langsung tanpa minimal durasi');"
                    Using cmdSeed As New NpgsqlCommand(sqlSeed, conn)
                        cmdSeed.ExecuteNonQuery()
                    End Using
                End If
            End Using

            skemaPromoSudahSiap = True
        Catch
        End Try
    End Sub
End Module
