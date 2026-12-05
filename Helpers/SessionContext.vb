Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports SmartBookHub.Enums
Imports SmartBookHub.Models

Namespace Helpers

    ''' <summary>
    ''' Konteks sesi login yang tervalidasi. Dipakai untuk otorisasi role
    ''' di UI maupun di service (bukan sekadar menyembunyikan tombol).
    ''' </summary>
    Public NotInheritable Class SessionContext

        Private Sub New()
        End Sub

        Public Shared Property CurrentUser As UserModel

        Public Shared ReadOnly Property IsAuthenticated As Boolean
            Get
                Return CurrentUser IsNot Nothing
            End Get
        End Property

        Public Shared Sub Clear()
            CurrentUser = Nothing
        End Sub

        Public Shared Function HasRole(role As UserRole) As Boolean
            Return CurrentUser IsNot Nothing AndAlso CurrentUser.Role = role
        End Function

    End Class

End Namespace
