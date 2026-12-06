Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Data.SqlClient
Imports System.IO
Imports System.Text
Imports SmartBookHub.Data
Imports SmartBookHub.Security

Namespace RecoveryTool

    Public Module Program

        Public Sub Main()
            Try
                AdministratorRecoveryWorkflow.EnsureMainApplicationClosed()

                Dim databaseName As String = PromptDatabaseName()
                If Not DatabaseNamePolicy.IsValid(databaseName) Then
                    Throw New RecoveryToolException(
                        "Nama database tidak valid. Gunakan huruf, angka, atau garis bawah (maksimal 60 karakter).")
                End If

                Dim targetUsername As String = PromptAdministratorUsername(databaseName)

                Console.WriteLine()
                Console.WriteLine("Database target : " & databaseName)
                Console.WriteLine("Administrator   : " & targetUsername)
                Console.WriteLine("Sebelum password diubah, utility akan membuat dan memverifikasi backup database.")
                If Not Confirm("Lanjutkan recovery untuk target tersebut? (y/N): ") Then
                    Console.WriteLine("Recovery dibatalkan.")
                    Return
                End If

                Dim backup As VerifiedDatabaseBackup =
                    AdministratorRecoveryWorkflow.CreateAndVerifyBackup(databaseName)
                Console.WriteLine("Backup terverifikasi: " & backup.BackupPath)

                Dim password As String = ReadSecret("Password baru (input tersembunyi): ")
                Dim confirmation As String = ReadSecret("Konfirmasi password baru: ")
                PasswordPolicy.ValidateConfirmation(password, confirmation)

                AdministratorRecoveryWorkflow.ResetAdministratorPassword(
                    databaseName, targetUsername, password, backup)
                password = String.Empty
                confirmation = String.Empty

                Console.WriteLine("Password Administrator berhasil direset dan verifikasi PBKDF2 lulus.")
                Console.WriteLine("Backup database tetap tersedia untuk pemulihan manual.")
            Catch ex As RecoveryToolException
                Console.Error.WriteLine(ex.Message)
                Environment.ExitCode = 1
            Catch ex As ArgumentException
                Console.Error.WriteLine(ex.Message)
                Environment.ExitCode = 1
            Catch ex As InvalidOperationException
                Console.Error.WriteLine(ex.Message)
                Environment.ExitCode = 1
            Catch ex As SqlException
                Console.Error.WriteLine(
                    "Operasi LocalDB gagal. Recovery dibatalkan; password dan hash tidak dicatat.")
                Environment.ExitCode = 1
            Catch ex As IOException
                Console.Error.WriteLine(
                    "Backup atau metadata backup gagal dibuat. Recovery dibatalkan.")
                Environment.ExitCode = 1
            Catch ex As Exception
                Console.Error.WriteLine(
                    "Recovery gagal dan tidak dilanjutkan. Password dan hash tidak dicatat.")
                Environment.ExitCode = 1
            End Try
        End Sub

        Private Function PromptDatabaseName() As String
            Console.Write("Nama database target (wajib eksplisit): ")
            Return If(Console.ReadLine(), String.Empty).Trim()
        End Function

        Private Function PromptAdministratorUsername(databaseName As String) As String
            Console.Write("Username Administrator yang akan dipulihkan: ")
            Dim username As String = If(Console.ReadLine(), String.Empty).Trim()
            If username.Length = 0 Then
                Throw New RecoveryToolException("Username Administrator wajib diisi.")
            End If
            AdministratorRecoveryWorkflow.ValidateAdministratorTarget(databaseName, username)

            Return username
        End Function

        Private Function Confirm(prompt As String) As Boolean
            Console.Write(prompt)
            Dim answer As String = If(Console.ReadLine(), String.Empty).Trim()
            Return String.Equals(answer, "y", StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(answer, "yes", StringComparison.OrdinalIgnoreCase)
        End Function

        Private Function ReadSecret(prompt As String) As String
            Console.Write(prompt)
            Dim value As New StringBuilder()
            Do
                Dim key As ConsoleKeyInfo = Console.ReadKey(True)
                If key.Key = ConsoleKey.Enter Then
                    Console.WriteLine()
                    Return value.ToString()
                End If
                If key.Key = ConsoleKey.Backspace Then
                    If value.Length > 0 Then
                        value.Length -= 1
                    End If
                ElseIf Not Char.IsControl(key.KeyChar) Then
                    value.Append(key.KeyChar)
                End If
            Loop
        End Function

    End Module

    Friend NotInheritable Class RecoveryToolException
        Inherits Exception

        Public Sub New(message As String)
            MyBase.New(message)
        End Sub
    End Class

End Namespace
