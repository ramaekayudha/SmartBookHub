Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.IO
Imports System.Windows.Forms
Imports SmartBookHub.Data
Imports SmartBookHub.Helpers
Imports SmartBookHub.Repositories
Imports SmartBookHub.Storage

''' <summary>
''' Entry point aplikasi. Inisialisasi database dilakukan secara aman (non-destruktif).
''' Jika database gagal disiapkan, aplikasi tetap terbuka dengan status yang jujur.
''' </summary>
Module Program

    <STAThread()> _
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Dim databaseReady As Boolean = True
        Try
            DatabaseInitializer.EnsureDatabase()
            DatabaseInitializer.EnsureSchema()
        Catch ex As Exception
            databaseReady = False
        End Try

        Dim storageWarning As String = Nothing
        If databaseReady Then
            Try
                Dim migration As New StorageMigrationService(
                    New CoverStorageService(), New CoverReferenceRepository())
                Dim migrationResult As StorageMigrationResult = migration.MigrateLegacyCovers()
                If migrationResult.HasIssues Then
                    storageWarning = migrationResult.BuildUserMessage()
                End If
            Catch ex As IOException
                storageWarning =
                    "Penyimpanan file aplikasi tidak tersedia. Upload cover tidak akan " &
                    "berhasil sampai masalah ini diperbaiki." & Environment.NewLine &
                    Environment.NewLine & ex.Message
            Catch ex As InvalidOperationException
                storageWarning =
                    "Penyimpanan file aplikasi tidak dapat disiapkan." & Environment.NewLine &
                    Environment.NewLine & ex.Message
            Catch ex As Exception
                storageWarning =
                    "Penyimpanan file aplikasi gagal disiapkan. Upload cover mungkin tidak " &
                    "tersedia." & Environment.NewLine & Environment.NewLine & ex.Message
            End Try
        End If

        If storageWarning IsNot Nothing Then
            MessageBox.Show(storageWarning, "Penyimpanan File",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

        Do
            SessionContext.Clear()

            Using login As New FrmLogin()
                login.DatabaseReady = databaseReady
                If login.ShowDialog() <> DialogResult.OK Then
                    Exit Do
                End If
            End Using

            If Not SessionContext.IsAuthenticated Then
                Exit Do
            End If

            Try
                Using mainForm As New FrmMain()
                    mainForm.DatabaseReady = databaseReady
                    mainForm.ShowDialog()
                    If Not mainForm.LogoutRequested Then
                        Exit Do
                    End If
                End Using
            Finally
                SessionContext.Clear()
            End Try
        Loop
    End Sub

End Module
