Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Data.SqlClient
Imports SmartBookHub.Enums
Imports SmartBookHub.Models
Imports SmartBookHub.Repositories
Imports SmartBookHub.Security

Namespace Services

    ''' <summary>Aturan bisnis autentikasi dan pembuatan akun administrator awal.</summary>
    Public Class AuthService

        Private Const MaxUsernameLength As Integer = 50
        Private Const MinPasswordLength As Integer = 6

        ' Hash dummy valid agar waktu respons untuk username tidak dikenal
        ' kurang lebih setara dengan username yang ada.
        Private Shared ReadOnly DummyHash As String = PasswordHasher.HashPassword("timing-equalizer")

        Private ReadOnly _userRepository As UserRepository

        Public Sub New()
            _userRepository = New UserRepository()
        End Sub

        Public Function HasAnyUser() As Boolean
            Return _userRepository.CountUsers() > 0
        End Function

        ''' <summary>
        ''' Mengembalikan UserModel bersih (tanpa hash) jika kredensial valid,
        ''' atau Nothing jika gagal. Pesan UI tetap generik.
        ''' </summary>
        Public Function Login(username As String, password As String) As UserModel
            If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrEmpty(password) Then
                Return Nothing
            End If

            Dim user As UserModel = _userRepository.GetByUsername(username.Trim())
            If user Is Nothing Then
                PasswordHasher.VerifyPassword(password, DummyHash)
                Return Nothing
            End If

            If Not PasswordHasher.VerifyPassword(password, user.PasswordHash) Then
                Return Nothing
            End If
            Return CreateSessionUser(user)
        End Function

        ''' <summary>
        ''' Membuat akun Administrator pertama secara atomik. Hanya berhasil bila
        ''' tabel Users benar-benar masih kosong (dilindungi transaksi + lock +
        ''' unique index Username). Bukan kredensial default yang ditanam di kode.
        ''' </summary>
        Public Function CreateInitialAdministrator(username As String, password As String) As UserModel
            If String.IsNullOrWhiteSpace(username) Then
                Throw New ArgumentException("Username wajib diisi.", "username")
            End If
            Dim trimmedUsername As String = username.Trim()
            If trimmedUsername.Length > MaxUsernameLength Then
                Throw New ArgumentException("Username maksimal " & MaxUsernameLength & " karakter.", "username")
            End If
            If String.IsNullOrEmpty(password) OrElse password.Length < MinPasswordLength Then
                Throw New ArgumentException("Password minimal " & MinPasswordLength & " karakter.", "password")
            End If

            Dim hash As String = PasswordHasher.HashPassword(password)
            Dim newId As Integer
            Try
                newId = _userRepository.CreateInitialAdministratorIfNone(trimmedUsername, hash, UserRole.Administrator)
            Catch ex As SqlException
                If ex.Number = 2601 OrElse ex.Number = 2627 Then
                    Throw New InvalidOperationException("Username sudah digunakan.", ex)
                End If
                Throw
            End Try

            If newId <= 0 Then
                Throw New InvalidOperationException("Akun administrator sudah tersedia.")
            End If

            Dim user As New UserModel()
            user.UserID = newId
            user.Username = trimmedUsername
            user.Role = UserRole.Administrator
            Return user
        End Function

        ''' <summary>Menyalin hanya identitas; hash password tidak pernah keluar dari service.</summary>
        Private Shared Function CreateSessionUser(source As UserModel) As UserModel
            Dim user As New UserModel()
            user.UserID = source.UserID
            user.Username = source.Username
            user.Role = source.Role
            Return user
        End Function

    End Class

End Namespace
