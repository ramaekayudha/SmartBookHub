Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports SmartBookHub.Enums
Imports SmartBookHub.Models

Namespace Helpers

    ''' <summary>
    ''' Matriks akses modul berdasarkan role (SRS Bab IV). Dipakai UI dan
    ''' pengujian; bukan pengganti pemeriksaan role di service.
    ''' </summary>
    Public NotInheritable Class ModuleAccess

        Private Sub New()
        End Sub

        Public Shared Function CanAccess(role As UserRole, moduleKey As String) As Boolean
            If moduleKey Is Nothing Then
                Return False
            End If

            Select Case moduleKey
                Case "dashboard", "buku", "ebook", "kategori", "pelanggan", "laporan",
                     "pengaturan", "manajemen-pengguna"
                    Return role = UserRole.Administrator
                Case "transaksi", "riwayat"
                    Return role = UserRole.Administrator OrElse role = UserRole.[Operator]
                Case Else
                    Return False
            End Select
        End Function

        Public Shared Function CanAccess(user As UserModel, moduleKey As String) As Boolean
            If user Is Nothing Then
                Return False
            End If
            Return CanAccess(user.Role, moduleKey)
        End Function

    End Class

End Namespace
