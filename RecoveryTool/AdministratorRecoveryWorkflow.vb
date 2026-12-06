Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Diagnostics
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports SmartBookHub.Data
Imports SmartBookHub.Security

Namespace RecoveryTool

    Public NotInheritable Class AdministratorRecoveryWorkflow

        Private Const MainProcessName As String = "SmartBookHub"
        Private Const BackupFolderName As String = "SmartBookHub\Backups"

        Private Sub New()
        End Sub

        Public Shared Sub EnsureMainApplicationClosed()
            Dim runningProcesses() As Process = Process.GetProcessesByName(MainProcessName)
            Try
                If runningProcesses.Length > 0 Then
                    Throw New InvalidOperationException(
                        "Tutup SMARTBOOK HUB terlebih dahulu. Recovery dibatalkan.")
                End If
            Finally
                For Each process As Process In runningProcesses
                    process.Dispose()
                Next
            End Try
        End Sub

        Public Shared Function ValidateAdministratorTarget(databaseName As String,
                                                           username As String) As Integer
            If Not DatabaseNamePolicy.IsValid(databaseName) Then
                Throw New ArgumentException("Nama database target tidak valid.", "databaseName")
            End If
            If String.IsNullOrWhiteSpace(username) OrElse username.Trim().Length > 50 Then
                Throw New ArgumentException("Username Administrator target tidak valid.", "username")
            End If

            Using connection As SqlConnection = OpenTargetConnection(databaseName)
                Const sql As String =
                    "SELECT UserID, Role FROM dbo.Users WHERE Username = @Username"
                Using command As New SqlCommand(sql, connection)
                    command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username.Trim()
                    Using reader As SqlDataReader = command.ExecuteReader()
                        If Not reader.Read() Then
                            Throw New InvalidOperationException(
                                "Username tidak ditemukan pada database target.")
                        End If
                        If Not String.Equals(Convert.ToString(reader("Role")),
                                             "Administrator",
                                             StringComparison.OrdinalIgnoreCase) Then
                            Throw New InvalidOperationException(
                                "Recovery hanya berlaku untuk akun Administrator yang sudah ada.")
                        End If
                        Return Convert.ToInt32(reader("UserID"))
                    End Using
                End Using
            End Using
        End Function

        Public Shared Function CreateAndVerifyBackup(
            databaseName As String) As VerifiedDatabaseBackup
            If Not DatabaseNamePolicy.IsValid(databaseName) Then
                Throw New ArgumentException("Nama database target tidak valid.", "databaseName")
            End If
            EnsureMainApplicationClosed()

            Dim localAppData As String =
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
            If String.IsNullOrWhiteSpace(localAppData) Then
                Throw New IOException("Folder backup lokal Windows tidak tersedia.")
            End If

            Dim backupDirectory As String = Path.Combine(localAppData, BackupFolderName)
            Directory.CreateDirectory(backupDirectory)
            Dim timestamp As String = DateTime.Now.ToString(
                "yyyyMMdd_HHmmss", CultureInfo.InvariantCulture)
            Dim backupPath As String = Path.Combine(
                backupDirectory, databaseName & "_" & timestamp & ".bak")
            Dim metadataPath As String = backupPath & ".metadata.txt"

            Using connection As SqlConnection = OpenTargetConnection(databaseName)
                Dim quotedDatabase As String = "[" & databaseName.Replace("]", "]]") & "]"
                Using command As New SqlCommand(
                    "BACKUP DATABASE " & quotedDatabase &
                    " TO DISK = @BackupPath WITH COPY_ONLY, CHECKSUM, INIT",
                    connection)
                    command.CommandTimeout = 0
                    command.Parameters.Add("@BackupPath", SqlDbType.NVarChar, 4000).Value = backupPath
                    command.ExecuteNonQuery()
                End Using

                Using verifyCommand As New SqlCommand(
                    "RESTORE VERIFYONLY FROM DISK = @BackupPath WITH CHECKSUM",
                    connection)
                    verifyCommand.CommandTimeout = 0
                    verifyCommand.Parameters.Add("@BackupPath", SqlDbType.NVarChar, 4000).Value = backupPath
                    verifyCommand.ExecuteNonQuery()
                End Using
            End Using

            If Not File.Exists(backupPath) OrElse New FileInfo(backupPath).Length <= 0 Then
                Throw New IOException("SQL Server tidak menghasilkan file backup yang valid.")
            End If

            Dim metadata As String =
                "Database=" & databaseName & Environment.NewLine &
                "CreatedAtLocal=" & DateTime.Now.ToString("O", CultureInfo.InvariantCulture) &
                Environment.NewLine
            File.WriteAllText(metadataPath, metadata, New UTF8Encoding(False))
            Return New VerifiedDatabaseBackup(databaseName, backupPath)
        End Function

        Public Shared Sub ResetAdministratorPassword(databaseName As String,
                                                     username As String,
                                                     password As String,
                                                     backup As VerifiedDatabaseBackup)
            If Not DatabaseNamePolicy.IsValid(databaseName) Then
                Throw New ArgumentException("Nama database target tidak valid.", "databaseName")
            End If
            If String.IsNullOrWhiteSpace(username) OrElse username.Trim().Length > 50 Then
                Throw New ArgumentException("Username Administrator target tidak valid.", "username")
            End If
            PasswordPolicy.Validate(password)
            EnsureMainApplicationClosed()
            If backup Is Nothing OrElse
               Not String.Equals(backup.DatabaseName, databaseName,
                                 StringComparison.OrdinalIgnoreCase) OrElse
               Not backup.IsPresent() Then
                Throw New InvalidOperationException(
                    "Backup database yang sudah diverifikasi wajib tersedia sebelum reset.")
            End If
            If Not backup.TryConsume() Then
                Throw New InvalidOperationException(
                    "Backup ini sudah digunakan. Buat backup baru sebelum reset berikutnya.")
            End If

            Using connection As SqlConnection = OpenTargetConnection(databaseName)
                Using transaction As SqlTransaction =
                    connection.BeginTransaction(IsolationLevel.Serializable)
                    Try
                        Dim userId As Integer
                        Const selectSql As String =
                            "SELECT UserID FROM dbo.Users WITH (UPDLOCK, HOLDLOCK) " &
                            "WHERE Username = @Username AND Role = N'Administrator'"
                        Using selectCommand As New SqlCommand(selectSql, connection, transaction)
                            selectCommand.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value =
                                username.Trim()
                            Dim result As Object = selectCommand.ExecuteScalar()
                            If result Is Nothing OrElse result Is DBNull.Value Then
                                Throw New InvalidOperationException(
                                    "Akun target tidak lagi terdaftar sebagai Administrator.")
                            End If
                            userId = Convert.ToInt32(result)
                        End Using

                        Dim passwordHash As String = PasswordHasher.HashPassword(password)
                        Const updateSql As String =
                            "UPDATE dbo.Users SET Password = @Password " &
                            "WHERE UserID = @UserID AND Role = N'Administrator'"
                        Using updateCommand As New SqlCommand(updateSql, connection, transaction)
                            updateCommand.Parameters.Add("@Password", SqlDbType.NVarChar, 400).Value =
                                passwordHash
                            updateCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = userId
                            If updateCommand.ExecuteNonQuery() <> 1 Then
                                Throw New InvalidOperationException(
                                    "Akun target berubah. Password tidak diubah.")
                            End If
                        End Using

                        Const verifySql As String =
                            "SELECT Password FROM dbo.Users WHERE UserID = @UserID " &
                            "AND Role = N'Administrator'"
                        Using verifyCommand As New SqlCommand(verifySql, connection, transaction)
                            verifyCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = userId
                            Dim storedHash As String = Convert.ToString(verifyCommand.ExecuteScalar())
                            If Not PasswordHasher.VerifyPassword(password, storedHash) Then
                                Throw New InvalidOperationException(
                                    "Verifikasi kredensial gagal. Perubahan dibatalkan.")
                            End If
                        End Using

                        transaction.Commit()
                    Catch
                        If transaction.Connection IsNot Nothing Then
                            transaction.Rollback()
                        End If
                        Throw
                    End Try
                End Using
            End Using
        End Sub

        Private Shared Function OpenTargetConnection(databaseName As String) As SqlConnection
            Dim builder As New SqlConnectionStringBuilder() With {
                .DataSource = AppConfig.LocalDbInstance,
                .InitialCatalog = databaseName,
                .IntegratedSecurity = True,
                .ConnectTimeout = 15,
                .ApplicationName = "SmartBookHub.RecoveryTool"
            }
            Dim connection As New SqlConnection(builder.ConnectionString)
            Try
                connection.Open()
                Using command As New SqlCommand("SELECT DB_NAME()", connection)
                    Dim activeName As String = Convert.ToString(command.ExecuteScalar())
                    If Not String.Equals(activeName, databaseName,
                                         StringComparison.OrdinalIgnoreCase) Then
                        Throw New InvalidOperationException(
                            "Koneksi tidak menuju database target yang diminta.")
                    End If
                End Using
                Return connection
            Catch
                connection.Dispose()
                Throw
            End Try
        End Function

    End Class

End Namespace
