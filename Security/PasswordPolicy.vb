Option Strict On
Option Explicit On
Option Infer On

Imports System

Namespace Security

    Public NotInheritable Class PasswordPolicy

        Public Const MinimumLength As Integer = 6

        Private Sub New()
        End Sub

        Public Shared Sub Validate(password As String)
            If String.IsNullOrEmpty(password) OrElse password.Length < MinimumLength Then
                Throw New ArgumentException(
                    "Password minimal " & MinimumLength & " karakter.", "password")
            End If
        End Sub

        Public Shared Sub ValidateConfirmation(password As String, confirmation As String)
            Validate(password)
            If Not String.Equals(password, confirmation, StringComparison.Ordinal) Then
                Throw New ArgumentException("Konfirmasi password tidak cocok.", "confirmation")
            End If
        End Sub

    End Class

End Namespace
