Option Strict On
Option Explicit On

Public Module ModSession
    Public userId As Integer = 0
    Public username As String = String.Empty
    Public fullName As String = String.Empty
    Public role As String = String.Empty

    Public Function IsAdmin() As Boolean
        Return String.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase)
    End Function

    Public Sub ClearSession()
        userId = 0
        username = String.Empty
        fullName = String.Empty
        role = String.Empty
    End Sub
End Module

