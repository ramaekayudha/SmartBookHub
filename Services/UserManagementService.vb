Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Data.SqlClient
Imports SmartBookHub.Enums
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Repositories
Imports SmartBookHub.Security

Namespace Services

    Public Class UserManagementService

        Private Const MaxUsernameLength As Integer = 50

        Private ReadOnly _userRepository As UserRepository

        Public Sub New()
            _userRepository = New UserRepository()
        End Sub

        Public Function GetUsers() As List(Of UserSummaryModel)
            EnsureAdministrator()
            Return _userRepository.GetUsers()
        End Function

        Public Function CreateOperator(username As String, password As String,
                                       confirmation As String) As Integer
            EnsureAdministrator()
            Dim normalizedUsername As String = ValidateUsername(username)
            ValidatePasswordAndConfirmation(password, confirmation)

            Dim passwordHash As String = PasswordHasher.HashPassword(password)
            Try
                Return _userRepository.CreateOperator(normalizedUsername, passwordHash)
            Catch ex As SqlException
                If ex.Number = 2601 OrElse ex.Number = 2627 Then
                    Throw New InvalidOperationException("Username sudah digunakan.", ex)
                End If
                Throw
            End Try
        End Function

        Public Sub ResetOperatorPassword(userId As Integer, password As String,
                                         confirmation As String)
            EnsureAdministrator()
            If userId <= 0 Then
                Throw New ArgumentOutOfRangeException("userId", "Akun Operator tidak valid.")
            End If
            ValidatePasswordAndConfirmation(password, confirmation)

            Dim existing As UserSummaryModel = _userRepository.GetSummaryById(userId)
            If existing Is Nothing OrElse existing.Role <> UserRole.[Operator] Then
                Throw New InvalidOperationException("Password hanya dapat direset untuk akun Operator.")
            End If

            Dim passwordHash As String = PasswordHasher.HashPassword(password)
            If Not _userRepository.ResetOperatorPassword(userId, passwordHash) Then
                Throw New InvalidOperationException(
                    "Akun tidak lagi tersedia sebagai Operator. Muat ulang daftar pengguna.")
            End If
        End Sub

        Private Shared Function ValidateUsername(username As String) As String
            If String.IsNullOrWhiteSpace(username) Then
                Throw New ArgumentException("Username wajib diisi.", "username")
            End If

            Dim normalized As String = username.Trim()
            If normalized.Length > MaxUsernameLength Then
                Throw New ArgumentException(
                    "Username maksimal " & MaxUsernameLength & " karakter.", "username")
            End If

            Return normalized
        End Function

        Private Shared Sub ValidatePasswordAndConfirmation(password As String,
                                                            confirmation As String)
            PasswordPolicy.ValidateConfirmation(password, confirmation)
        End Sub

        Private Shared Sub EnsureAdministrator()
            If Not SessionContext.HasRole(UserRole.Administrator) Then
                Throw New UnauthorizedAccessException(
                    "Manajemen pengguna hanya dapat diakses oleh Administrator.")
            End If
        End Sub

    End Class

End Namespace
