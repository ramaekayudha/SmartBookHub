Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Data
Imports System.Data.SqlClient

Namespace Data

    ''' <summary>
    ''' Helper akses data terpusat. Semua query yang menerima input pengguna WAJIB
    ''' memakai SqlParameter (tidak ada penggabungan string SQL dari input).
    ''' </summary>
    Public NotInheritable Class Database

        Private Sub New()
        End Sub

        Public Shared Function OpenConnection() As SqlConnection
            Dim connection As New SqlConnection(AppConfig.ApplicationConnectionString)
            connection.Open()
            Return connection
        End Function

        Public Shared Function OpenMasterConnection() As SqlConnection
            Dim connection As New SqlConnection(AppConfig.MasterConnectionString)
            connection.Open()
            Return connection
        End Function

        Public Shared Function ExecuteNonQuery(sql As String, ParamArray parameters As SqlParameter()) As Integer
            Using connection As SqlConnection = OpenConnection()
                Using command As New SqlCommand(sql, connection)
                    AddParameters(command, parameters)
                    Return command.ExecuteNonQuery()
                End Using
            End Using
        End Function

        Public Shared Function ExecuteScalarAsInt(sql As String, ParamArray parameters As SqlParameter()) As Integer
            Using connection As SqlConnection = OpenConnection()
                Using command As New SqlCommand(sql, connection)
                    AddParameters(command, parameters)
                    Dim result As Object = command.ExecuteScalar()
                    If result Is Nothing OrElse result Is DBNull.Value Then
                        Return 0
                    End If
                    Return Convert.ToInt32(result)
                End Using
            End Using
        End Function

        Public Shared Function ExecuteDataTable(sql As String, ParamArray parameters As SqlParameter()) As DataTable
            Using connection As SqlConnection = OpenConnection()
                Using adapter As New SqlDataAdapter(sql, connection)
                    AddParameters(adapter.SelectCommand, parameters)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    Return table
                End Using
            End Using
        End Function

        Private Shared Sub AddParameters(command As SqlCommand, parameters As SqlParameter())
            If parameters Is Nothing Then
                Return
            End If
            For Each parameter As SqlParameter In parameters
                command.Parameters.Add(parameter)
            Next
        End Sub

    End Class

End Namespace
