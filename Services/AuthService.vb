Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports SmartBookHub.Enums
Imports SmartBookHub.Models
Imports SmartBookHub.Repositories
Imports SmartBookHub.Security

Namespace Services

    ''' <summary>Aturan bisnis autentikasi dan pembuatan akun administrator awal.</summary>
    Public Class AuthService

        Private ReadOnly _userRepository As UserRepository

        Public Sub New()
            _userRepository = New UserRepository()
        End Sub

        Public Function HasAnyUser() As Boolean
            Return _userRepository.CountUsers() > 0
        End Function

        ''' <summary>
        ''' Mengembalikan UserModel jika kredensial valid, atau Nothing jika gagal.
        ''' Pesan UI tetap generik agar tidak membocorkan apakah username terdaftar.
        ''' </summary>
        Public Function Login(username As String, password As String) As UserModel
            If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
                Return Nothing
            End If
            Dim user As UserModel = _userRepository.GetByUsername(username.Trim())
            If user Is Nothing Then
                Return Nothing
            End If
            If PasswordHasher.VerifyPassword(password, user.PasswordHash) Then
                Return user
            End If
            Return Nothing
        End Function

        ''' <summary>
        ''' Membuat akun Administrator pertama. Hanya boleh dipakai ketika belum ada user;
        ''' bukan kredensial default yang ditanam di kode.
        ''' </summary>
        Public Function CreateInitialAdministrator(username As String, password As String) As UserModel
            If String.IsNullOrEmpty(username) OrElse username.Trim().Length = 0 Then
                Throw New ArgumentException("Username wajib diisi.", "username")
            End If
            If String.IsNullOrEmpty(password) OrElse password.Length < 6 Then
                Throw New ArgumentException("Password minimal 6 karakter.", "password")
            End If
            If _userRepository.CountUsers() > 0 Then
                Throw New InvalidOperationException("Akun administrator sudah tersedia.")
            End If

            Dim hash As String = PasswordHasher.HashPassword(password)
            Dim newId As Integer = _userRepository.CreateUser(username.Trim(), hash, UserRole.Administrator)

            Dim user As New UserModel()
            user.UserID = newId
            user.Username = username.Trim()
            user.Role = UserRole.Administrator
            Return user
        End Function

    End Class

End Namespace
