
Public Class Form1
    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If cboLayanan.SelectedIndex = -1 Then
            MessageBox.Show("Pilih layanan terlebih dahulu!", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboLayanan.Focus()
            Return
        End If

        Dim jumlah As Integer

        If Not Integer.TryParse(TextBox1.Text, jumlah) OrElse jumlah <= 0 Then
            MessageBox.Show("Masukkan jumlah yang valid!", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBox1.Focus()
            Return
        End If

        Dim layanan As String = cboLayanan.SelectedItem.ToString()
        Dim harga As Decimal = 0
        Dim diskonPersen As Decimal = 0

        Select Case layanan
            Case "Fotokopi"
                harga = 300
            Case "Print Hitam Putih"
                harga = 500
            Case "Print Warna"
                harga = 1500
            Case "Jilid"
                harga = 5000
        End Select

        If jumlah >= 100 Then
            diskonPersen = 0.1D
        ElseIf jumlah >= 50 Then
            diskonPersen = 0.05D
        End If

        Dim totalAwal As Decimal = harga * jumlah
        Dim nilaiDiskon As Decimal = totalAwal * diskonPersen
        Dim subtotal As Decimal = totalAwal - nilaiDiskon

        DataGridView1.Rows.Add(
            layanan,
            jumlah,
            "Rp. " & harga.ToString("N0"),
            "Rp. " & nilaiDiskon.ToString("N0"),
            "Rp. " & subtotal.ToString("N0")
        )

        totalBayar += subtotal
        lblTotal.Text = "Rp. " & totalBayar.ToString("N0")

        TextBox1.Clear()
        cboLayanan.SelectedIndex = -1
        cboLayanan.Focus()
    End Sub

    Private Sub btnTransaksiBaru_Click(sender As Object, e As EventArgs) Handles btnTransaksiBaru.Click
        DataGridView1.Rows.Clear()

        totalBayar = 0
        lblTotal.Text = "Rp. 0"

        cboLayanan.SelectedIndex = -1
        TextBox1.Clear()
        cboLayanan.Focus()
    End Sub

End Class
