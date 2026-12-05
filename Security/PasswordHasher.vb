Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Globalization
Imports System.Security.Cryptography

Namespace Security

    ''' <summary>
    ''' Hash password memakai PBKDF2 (Rfc2898DeriveBytes, SHA-256) beserta salt acak.
    ''' Format penyimpanan: PBKDF2$iterasi$saltBase64$hashBase64 pada kolom dbo.Users.Password.
    ''' Tidak pernah menyimpan atau membandingkan password sebagai teks biasa.
    ''' </summary>
    Public NotInheritable Class PasswordHasher

        Private Const Iterations As Integer = 100000
        Private Const SaltSize As Integer = 16
        Private Const KeySize As Integer = 32
        Private Const Prefix As String = "PBKDF2"

        Private Sub New()
        End Sub

        Public Shared Function HashPassword(password As String) As String
            Dim salt(SaltSize - 1) As Byte
            Using rng As RandomNumberGenerator = RandomNumberGenerator.Create()
                rng.GetBytes(salt)
            End Using
            Dim key As Byte() = DeriveKey(password, salt, Iterations, KeySize)
            Return Prefix & "$" & Iterations.ToString(CultureInfo.InvariantCulture) & "$" & _
                   Convert.ToBase64String(salt) & "$" & Convert.ToBase64String(key)
        End Function

        Public Shared Function VerifyPassword(password As String, storedValue As String) As Boolean
            If String.IsNullOrEmpty(storedValue) Then
                Return False
            End If
            Dim parts As String() = storedValue.Split("$"c)
            If parts.Length <> 4 OrElse Not String.Equals(parts(0), Prefix, StringComparison.Ordinal) Then
                Return False
            End If

            Dim iterations As Integer
            If Not Integer.TryParse(parts(1), NumberStyles.Integer, CultureInfo.InvariantCulture, iterations) OrElse iterations <= 0 Then
                Return False
            End If

            Dim salt As Byte()
            Dim expected As Byte()
            Try
                salt = Convert.FromBase64String(parts(2))
                expected = Convert.FromBase64String(parts(3))
            Catch ex As FormatException
                Return False
            End Try

            Dim actual As Byte() = DeriveKey(password, salt, iterations, expected.Length)
            Return FixedTimeEquals(actual, expected)
        End Function

        Private Shared Function DeriveKey(password As String, salt As Byte(), iterations As Integer, size As Integer) As Byte()
            Using kdf As New Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256)
                Return kdf.GetBytes(size)
            End Using
        End Function

        Private Shared Function FixedTimeEquals(left As Byte(), right As Byte()) As Boolean
            If left Is Nothing OrElse right Is Nothing OrElse left.Length <> right.Length Then
                Return False
            End If
            Dim difference As Integer = 0
            For i As Integer = 0 To left.Length - 1
                difference = difference Or (left(i) Xor right(i))
            Next
            Return difference = 0
        End Function

    End Class

End Namespace
