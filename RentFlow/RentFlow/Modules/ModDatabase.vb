Option Strict On
Option Explicit On

Imports System.Data
Imports Npgsql

Public Module ModDatabase
    ' Konfigurasi koneksi Supabase PostgreSQL (Session Pooler)
    ' Ganti ISI_PROJECT_REF dan ISI_PASSWORD_DB sesuai kredensial Supabase Anda
    Public Const Host As String = "aws-1-ap-northeast-2.pooler.supabase.com"
    Public Const Port As String = "5432"
    Public Const Database As String = "postgres"
    Public Const Username As String = "postgres.qqgrydftaioypdfmbcys"
    Public Const Password As String = "RentFlow2026"
    Public Const SslMode As String = "Require"

    Public Function GetConnection() As NpgsqlConnection
        Dim connectionString As String = $"Host={Host};Port={Port};Database={Database};Username={Username};Password={Password};SSL Mode={SslMode};Trust Server Certificate=true;Pooling=true;Timeout=10;Command Timeout=30;"
        Return New NpgsqlConnection(connectionString)
    End Function

    Public Function TestConnection() As Boolean
        Try
            If Username.Contains("ISI_PROJECT_REF") OrElse Password.Contains("ISI_PASSWORD_DB") Then
                Return False
            End If

            Using conn As NpgsqlConnection = GetConnection()
                conn.Open()
                Return conn.State = ConnectionState.Open
            End Using
        Catch
            Return False
        End Try
    End Function

    Public Function ExecuteQuery(sql As String, Optional params As List(Of NpgsqlParameter) = Nothing) As DataTable
        Dim dt As New DataTable()
        Using conn As NpgsqlConnection = GetConnection()
            conn.Open()
            Using cmd As New NpgsqlCommand(sql, conn)
                If params IsNot Nothing Then
                    For Each p As NpgsqlParameter In params
                        cmd.Parameters.Add(p)
                    Next
                End If
                Using adapter As New NpgsqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    Public Function ExecuteNonQuery(sql As String, Optional params As List(Of NpgsqlParameter) = Nothing) As Integer
        Using conn As NpgsqlConnection = GetConnection()
            conn.Open()
            Using cmd As New NpgsqlCommand(sql, conn)
                If params IsNot Nothing Then
                    For Each p As NpgsqlParameter In params
                        cmd.Parameters.Add(p)
                    Next
                End If
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Function ExecuteScalar(sql As String, Optional params As List(Of NpgsqlParameter) = Nothing) As Object
        Using conn As NpgsqlConnection = GetConnection()
            conn.Open()
            Using cmd As New NpgsqlCommand(sql, conn)
                If params IsNot Nothing Then
                    For Each p As NpgsqlParameter In params
                        cmd.Parameters.Add(p)
                    Next
                End If
                Dim hasil As Object = cmd.ExecuteScalar()
                Return If(hasil, DBNull.Value)
            End Using
        End Using
    End Function
End Module

