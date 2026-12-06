Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Security.Cryptography
Imports SmartBookHub.Repositories

Namespace Storage

    ''' <summary>
    ''' Hasil migrasi cover lama ke root data aplikasi per pengguna.
    ''' Tidak mengubah database dan tidak menghapus file sumber.
    ''' </summary>
    Public Class StorageMigrationResult

        Private ReadOnly _issueDetails As New List(Of String)()

        Public Property CopiedCount As Integer
        Public Property AlreadyPresentCount As Integer
        Public Property ConflictCount As Integer
        Public Property MissingCount As Integer
        Public Property FailedCount As Integer

        Public ReadOnly Property IssueDetails As List(Of String)
            Get
                Return _issueDetails
            End Get
        End Property

        Public ReadOnly Property HasIssues As Boolean
            Get
                Return ConflictCount > 0 OrElse MissingCount > 0 OrElse FailedCount > 0
            End Get
        End Property

        Public Function BuildUserMessage() As String
            Dim lines As New List(Of String)()
            lines.Add("Beberapa file cover tidak dapat disiapkan pada penyimpanan data aplikasi.")
            lines.Add("Tersalin: " & CopiedCount & "; sudah ada: " & AlreadyPresentCount &
                      "; konflik: " & ConflictCount & "; hilang: " & MissingCount &
                      "; gagal: " & FailedCount & ".")

            If _issueDetails.Count > 0 Then
                lines.Add(String.Empty)
                lines.Add("Data yang perlu diperiksa:")
                For Each detail As String In _issueDetails
                    lines.Add("- " & detail)
                Next
            End If

            lines.Add(String.Empty)
            lines.Add("Path cover di database tidak diubah dan file lama tidak dihapus; " &
                      "item terkait akan menampilkan placeholder sampai file tersedia.")
            Return String.Join(Environment.NewLine, lines)
        End Function

    End Class

    ''' <summary>
    ''' Menyalin cover yang masih dirujuk dari lokasi lama (folder executable)
    ''' ke root data aplikasi per pengguna. Idempotent, tidak menimpa file
    ''' berbeda, tidak menghapus sumber, dan tidak mengubah database.
    ''' </summary>
    Public Class StorageMigrationService

        Private ReadOnly _storage As CoverStorageService
        Private ReadOnly _repository As CoverReferenceRepository
        Private ReadOnly _legacyRoots As New List(Of String)()

        Public Sub New(storage As CoverStorageService, repository As CoverReferenceRepository)
            Me.New(storage, repository, New String() {AppDomain.CurrentDomain.BaseDirectory})
        End Sub

        Public Sub New(storage As CoverStorageService,
                       repository As CoverReferenceRepository,
                       legacyRoots As IEnumerable(Of String))
            If storage Is Nothing Then
                Throw New ArgumentNullException("storage")
            End If
            If repository Is Nothing Then
                Throw New ArgumentNullException("repository")
            End If

            _storage = storage
            _repository = repository

            If legacyRoots IsNot Nothing Then
                For Each root As String In legacyRoots
                    If String.IsNullOrWhiteSpace(root) Then
                        Continue For
                    End If
                    Dim fullRoot As String
                    Try
                        fullRoot = Path.GetFullPath(root)
                    Catch ex As Exception When TypeOf ex Is ArgumentException OrElse
                                               TypeOf ex Is NotSupportedException OrElse
                                               TypeOf ex Is PathTooLongException
                        Continue For
                    End Try
                    If Not IsSamePath(fullRoot, _storage.RootPath) AndAlso
                       Not ContainsPath(fullRoot) Then
                        _legacyRoots.Add(fullRoot)
                    End If
                Next
            End If
        End Sub

        Public Function MigrateLegacyCovers() As StorageMigrationResult
            _storage.EnsureStorageReady()

            Dim result As New StorageMigrationResult()
            For Each item As CoverReferenceInfo In _repository.GetReferencedCoverPaths()
                MigrateOne(item, result)
            Next
            Return result
        End Function

        Private Sub MigrateOne(item As CoverReferenceInfo, result As StorageMigrationResult)
            Dim target As String
            Try
                target = _storage.ResolveCoverPath(item.CoverPath)
            Catch ex As ArgumentException
                result.FailedCount += 1
                result.IssueDetails.Add(item.RecordType & " ID " & item.RecordID &
                                        ": path cover di database tidak valid.")
                Return
            End Try

            If File.Exists(target) Then
                Dim existingLegacy As String = FindLegacyFile(item.CoverPath)
                If existingLegacy IsNot Nothing AndAlso Not FilesEqual(existingLegacy, target) Then
                    result.ConflictCount += 1
                    result.IssueDetails.Add(item.RecordType & " ID " & item.RecordID &
                                            ": file tujuan sudah ada dengan isi berbeda; tidak ditimpa.")
                Else
                    result.AlreadyPresentCount += 1
                End If
                Return
            End If

            Dim source As String = FindLegacyFile(item.CoverPath)
            If source Is Nothing Then
                result.MissingCount += 1
                result.IssueDetails.Add(item.RecordType & " ID " & item.RecordID &
                                        ": file cover tidak ditemukan di lokasi lama maupun baru.")
                Return
            End If

            Dim tempPath As String =
                target & ".migrating-" & Guid.NewGuid().ToString("N") & ".tmp"
            Try
                File.Copy(source, tempPath, False)
                If Not FilesEqual(source, tempPath) Then
                    Throw New IOException("Salinan cover tidak identik dengan file sumber.")
                End If

                If File.Exists(target) Then
                    If FilesEqual(target, tempPath) Then
                        result.AlreadyPresentCount += 1
                    Else
                        result.ConflictCount += 1
                        result.IssueDetails.Add(item.RecordType & " ID " & item.RecordID &
                                                ": file tujuan sudah ada dengan isi berbeda; tidak ditimpa.")
                    End If
                Else
                    File.Move(tempPath, target)
                    result.CopiedCount += 1
                End If
            Catch ex As Exception When TypeOf ex Is IOException OrElse
                                       TypeOf ex Is UnauthorizedAccessException OrElse
                                       TypeOf ex Is NotSupportedException
                result.FailedCount += 1
                result.IssueDetails.Add(item.RecordType & " ID " & item.RecordID &
                                        ": migrasi gagal (" & ex.Message & ").")
            Finally
                TryDeleteFile(tempPath)
            End Try
        End Sub

        ''' <summary>
        ''' Mencari file lama hanya di bawah root legacy yang dikenal
        ''' (root\Images\Covers). Path absolut/traversal tidak pernah dipakai
        ''' untuk membaca file sembarang.
        ''' </summary>
        Private Function FindLegacyFile(relativePath As String) As String
            Dim normalized As String = relativePath.Replace("/"c, "\"c)
            For Each root As String In _legacyRoots
                Dim coversFolder As String = Path.Combine(root, "Images", "Covers")
                Dim candidate As String
                Try
                    candidate = Path.GetFullPath(Path.Combine(root, normalized))
                Catch ex As Exception When TypeOf ex Is ArgumentException OrElse
                                           TypeOf ex Is NotSupportedException OrElse
                                           TypeOf ex Is PathTooLongException
                    Continue For
                End Try
                If Not IsUnderFolder(candidate, coversFolder) Then
                    Continue For
                End If
                If File.Exists(candidate) Then
                    Return candidate
                End If
            Next
            Return Nothing
        End Function

        Private Shared Function FilesEqual(leftPath As String, rightPath As String) As Boolean
            Dim leftInfo As New FileInfo(leftPath)
            Dim rightInfo As New FileInfo(rightPath)
            If Not leftInfo.Exists OrElse Not rightInfo.Exists Then
                Return False
            End If
            If leftInfo.Length <> rightInfo.Length Then
                Return False
            End If
            Return String.Equals(ComputeSha256(leftPath), ComputeSha256(rightPath),
                                  StringComparison.OrdinalIgnoreCase)
        End Function

        Private Shared Function ComputeSha256(path As String) As String
            Using algorithm As SHA256 = SHA256.Create()
                Using stream As New FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)
                    Return BitConverter.ToString(algorithm.ComputeHash(stream)).Replace("-", String.Empty)
                End Using
            End Using
        End Function

        Private Shared Function IsUnderFolder(fullPath As String, folderPath As String) As Boolean
            Dim prefix As String = folderPath.TrimEnd("\"c) & "\"
            Return fullPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
        End Function

        Private Shared Function IsSamePath(left As String, right As String) As Boolean
            Return String.Equals(left.TrimEnd("\"c), right.TrimEnd("\"c),
                                 StringComparison.OrdinalIgnoreCase)
        End Function

        Private Function ContainsPath(candidate As String) As Boolean
            For Each existing As String In _legacyRoots
                If IsSamePath(existing, candidate) Then
                    Return True
                End If
            Next
            Return False
        End Function

        Private Shared Sub TryDeleteFile(path As String)
            Try
                If File.Exists(path) Then
                    File.Delete(path)
                End If
            Catch ex As UnauthorizedAccessException
                System.Diagnostics.Debug.WriteLine("File migrasi sementara gagal dihapus: " & ex.Message)
            Catch ex As IOException
                System.Diagnostics.Debug.WriteLine("File migrasi sementara gagal dihapus: " & ex.Message)
            End Try
        End Sub

    End Class

End Namespace
