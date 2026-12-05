Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports SmartBookHub.Enums

Namespace Models

    ''' <summary>Representasi satu baris tabel dbo.Users.</summary>
    Public Class UserModel
        Public Property UserID As Integer
        Public Property Username As String
        Public Property PasswordHash As String
        Public Property Role As UserRole
    End Class

End Namespace
