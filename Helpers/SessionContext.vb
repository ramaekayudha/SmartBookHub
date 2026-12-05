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
    ''' Sesi hanya menyimpan identitas: UserID, Username, dan Role.
    ''' </summary>
    Public NotInheritable Class SessionContext

        Private Shared _currentUser As UserModel

        Private Sub New()
        End Sub

        Public Shared ReadOnly Property CurrentUser As UserModel
            Get
                Return _currentUser
            End Get
        End Property

        Public Shared ReadOnly Property IsAuthenticated As Boolean
            Get
                Return _currentUser IsNot Nothing
            End Get
        End Property

        ''' <summary>
        ''' Satu-satunya cara mengisi sesi. Data disalin dan hash password tidak
        ''' pernah disimpan di konteks sesi.
        ''' </summary>
        Public Shared Sub SetUser(user As UserModel)
            If user Is Nothing Then
                Throw New ArgumentNullException("user")
            End If
            If user.UserID <= 0 Then
                Throw New ArgumentException("UserID sesi tidak valid.", "user")
            End If
            If String.IsNullOrWhiteSpace(user.Username) Then
                Throw New ArgumentException("Username sesi tidak valid.", "user")
            End If

            Dim snapshot As New UserModel()
            snapshot.UserID = user.UserID
            snapshot.Username = user.Username
            snapshot.Role = user.Role
            _currentUser = snapshot
        End Sub

        Public Shared Sub Clear()
            _currentUser = Nothing
        End Sub

        Public Shared Function HasRole(role As UserRole) As Boolean
            Return _currentUser IsNot Nothing AndAlso _currentUser.Role = role
        End Function

    End Class

End Namespace
