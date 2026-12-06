Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.IO
Imports System.Threading

Namespace RecoveryTool

    Public NotInheritable Class VerifiedDatabaseBackup

        Private _consumed As Integer

        Friend Sub New(databaseName As String, backupPath As String)
            Me.DatabaseName = databaseName
            Me.BackupPath = backupPath
        End Sub

        Public ReadOnly Property DatabaseName As String
        Public ReadOnly Property BackupPath As String

        Friend Function TryConsume() As Boolean
            Return Interlocked.CompareExchange(_consumed, 1, 0) = 0
        End Function

        Friend Function IsPresent() As Boolean
            Return File.Exists(BackupPath) AndAlso
                   New FileInfo(BackupPath).Length > 0 AndAlso
                   File.Exists(BackupPath & ".metadata.txt")
        End Function

    End Class

End Namespace
