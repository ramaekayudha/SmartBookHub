Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Windows.Forms
Imports SmartBookHub.Data
Imports SmartBookHub.Helpers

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
