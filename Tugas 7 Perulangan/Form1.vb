Public Class Form1
    Private Sub btnTampil_Click(sender As Object, e As EventArgs) Handles btnTampil.Click
        lstAngka.Items.Clear()

        For i As Integer = 2 To 10 Step 2
            lstAngka.Items.Add(i)
        Next
    End Sub

    Private Sub btnDoWhile_Click(sender As Object, e As EventArgs) Handles btnDoWhile.Click
        lstAngka.Items.Clear()

        Dim i As Integer = 1

        Do While i <= 10
            Dim v = lstAngka.Items.Add(i)
            i += 1
        Loop
    End Sub

End Class
