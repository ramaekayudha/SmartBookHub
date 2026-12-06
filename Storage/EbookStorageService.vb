Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.IO
Imports System.Text
Imports SmartBookHub.Data

Namespace Storage

    ''' <summary>
    ''' Menyimpan file PDF ebook di bawah root data aplikasi D-23
    ''' (%LOCALAPPDATA%\SmartBookHub) pada folder logis Documents/Ebooks.
    ''' Nama file selalu EBOOK_###.pdf dan path database selalu relatif.
    ''' </summary>
    Public Class EbookStorageService

        Public Const RelativePdfFolder As String = "Documents/Ebooks"
        Public Const FileNamePrefix As String = "EBOOK_"
        Public Const FileExtension As String = ".pdf"
        Public Const StorageFolderName As String = "SmartBookHub"

        Private ReadOnly _rootPath As String
        Private ReadOnly _pdfFolderPath As String

        Public Sub New()
            Me.New(CoverStorageService.GetDefaultStorageRoot())
        End Sub

        Public Sub New(rootPath As String)
            If String.IsNullOrWhiteSpace(rootPath) Then
                Throw New ArgumentException("Root storage ebook tidak valid.", "rootPath")
            End If
            Try
                _rootPath = Path.GetFullPath(rootPath)
                _pdfFolderPath = Path.GetFullPath(Path.Combine(_rootPath, "Documents", "Ebooks"))
            Catch ex As Exception When TypeOf ex Is ArgumentException OrElse TypeOf ex Is NotSupportedException
                Throw New ArgumentException("Root storage ebook tidak valid.", "rootPath", ex)
            End Try
        End Sub

        Public ReadOnly Property RootPath As String
            Get
                Return _rootPath
            End Get
        End Property

        Public ReadOnly Property PdfFolderPath As String
            Get
                Return _pdfFolderPath
            End Get
        End Property

        ''' <summary>
        ''' Memastikan root data dan folder PDF ada serta dapat ditulis.
        ''' Melempar IOException dengan pesan jelas bila tidak tersedia.
        ''' </summary>
        Public Sub EnsureStorageReady()
            Try
                Directory.CreateDirectory(_rootPath)
                Directory.CreateDirectory(_pdfFolderPath)
            Catch ex As UnauthorizedAccessException
                Throw New IOException(
                    "Folder penyimpanan data aplikasi tidak dapat dibuat atau ditulis: " & _rootPath, ex)
            Catch ex As IOException
                Throw New IOException(
                    "Folder penyimpanan data aplikasi tidak dapat dibuat: " & ex.Message, ex)
            End Try

            Dim probePath As String =
                Path.Combine(_rootPath, ".write_probe_" & Guid.NewGuid().ToString("N") & ".tmp")
            Try
                Using stream As New FileStream(probePath, FileMode.CreateNew, FileAccess.Write, FileShare.None)
                    stream.WriteByte(0)
                End Using
            Catch ex As UnauthorizedAccessException
                Throw New IOException(
                    "Folder penyimpanan data aplikasi tidak dapat ditulis: " & _rootPath, ex)
            Catch ex As IOException
                Throw New IOException(
                    "Folder penyimpanan data aplikasi tidak dapat ditulis: " & ex.Message, ex)
            Finally
                TryDeleteProbe(probePath)
            End Try
        End Sub

        Private Shared Sub TryDeleteProbe(probePath As String)
            Try
                If File.Exists(probePath) Then
                    File.Delete(probePath)
                End If
            Catch ex As UnauthorizedAccessException
                System.Diagnostics.Debug.WriteLine("Probe writability ebook gagal dihapus: " & ex.Message)
            Catch ex As IOException
                System.Diagnostics.Debug.WriteLine("Probe writability ebook gagal dihapus: " & ex.Message)
            End Try
        End Sub

        ''' <summary>
        ''' Memvalidasi file PDF sumber, menyalinnya dengan nama unik, lalu
        ''' mengembalikan path relatif untuk database.
        ''' </summary>
        Public Function SavePdf(sourcePath As String) As String
            Dim validated As ValidatedPdf = ReadAndValidate(sourcePath)

            EnsureStorageReady()

            For index As Integer = 1 To 99999
                Dim fileName As String = FileNamePrefix & index.ToString("D3") & FileExtension
                Dim relativePath As String = RelativePdfFolder & "/" & fileName
                Dim fullPath As String = ResolvePdfPath(relativePath)

                Try
                    Using stream As New FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None)
                        stream.Write(validated.Bytes, 0, validated.Bytes.Length)
                    End Using
                    Return relativePath
                Catch ex As IOException When File.Exists(fullPath)
                    Continue For
                Catch ex As UnauthorizedAccessException
                    Throw New IOException("File PDF tidak dapat disimpan karena akses file ditolak.", ex)
                Catch ex As IOException
                    Dim reason As String = ex.Message
                    Try
                        If File.Exists(fullPath) Then
                            File.Delete(fullPath)
                        End If
                    Catch cleanupError As Exception
                        Throw New IOException(
                            "File PDF tidak dapat disimpan dan sisa file gagal dibersihkan.",
                            New AggregateException(ex, cleanupError))
                    End Try
                    Throw New IOException("File PDF tidak dapat disimpan: " & reason, ex)
                End Try
            Next

            Throw New InvalidOperationException("Tidak tersedia nama file PDF yang unik.")
        End Function

        ''' <summary>Memvalidasi file PDF tanpa menyimpannya.</summary>
        Public Function InspectPdf(sourcePath As String) As PdfFileInfo
            Dim validated As ValidatedPdf = ReadAndValidate(sourcePath)
            Return New PdfFileInfo(validated.Bytes.Length, Path.GetFileName(sourcePath))
        End Function

        ''' <summary>
        ''' Menyalin file PDF tersimpan ke lokasi unduhan pilihan pengguna.
        ''' Path database tidak diubah, termasuk saat file sumber hilang.
        ''' </summary>
        Public Sub CopyPdfTo(relativePath As String, destinationPath As String)
            If String.IsNullOrWhiteSpace(destinationPath) Then
                Throw New ArgumentException("Lokasi unduhan PDF belum dipilih.", "destinationPath")
            End If

            Dim sourcePath As String = ResolvePdfPath(relativePath)
            If Not File.Exists(sourcePath) Then
                Throw New InvalidOperationException(
                    "File PDF tidak ditemukan di penyimpanan aplikasi. Path database tetap dipertahankan.")
            End If

            Try
                Using source As New FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read)
                    Using target As New FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None)
                        source.CopyTo(target)
                    End Using
                End Using
            Catch ex As UnauthorizedAccessException
                Throw New IOException("File PDF tidak dapat diunduh karena akses ditolak.", ex)
            Catch ex As IOException
                Throw New IOException("File PDF tidak dapat diunduh: " & ex.Message, ex)
            End Try
        End Sub

        ''' <summary>Ukuran file PDF tersimpan, atau Nothing bila file tidak ada.</summary>
        Public Function GetStoredPdfLength(relativePath As String) As Long?
            If String.IsNullOrWhiteSpace(relativePath) Then
                Return Nothing
            End If
            Try
                Dim fullPath As String = ResolvePdfPath(relativePath)
                If Not File.Exists(fullPath) Then
                    Return Nothing
                End If
                Return New FileInfo(fullPath).Length
            Catch ex As Exception When TypeOf ex Is ArgumentException OrElse
                                       TypeOf ex Is IOException OrElse
                                       TypeOf ex Is UnauthorizedAccessException
                Return Nothing
            End Try
        End Function

        Public Function PdfFileExists(relativePath As String) As Boolean
            Return GetStoredPdfLength(relativePath).HasValue
        End Function

        ''' <summary>Menghapus file PDF bila ada. Mengembalikan True bila terhapus.</summary>
        Public Function DeletePdfIfExists(relativePath As String) As Boolean
            If String.IsNullOrWhiteSpace(relativePath) Then
                Return False
            End If

            Dim fullPath As String = ResolvePdfPath(relativePath)
            If Not File.Exists(fullPath) Then
                Return False
            End If

            Try
                File.Delete(fullPath)
                Return True
            Catch ex As UnauthorizedAccessException
                Throw New IOException("File PDF tidak dapat dihapus karena akses ditolak.", ex)
            Catch ex As IOException
                Throw New IOException("File PDF tidak dapat dihapus: " & ex.Message, ex)
            End Try
        End Function

        ''' <summary>
        ''' Mengubah path relatif PDF menjadi path absolut dengan aturan
        ''' keamanan yang sama seperti cover (D-23).
        ''' </summary>
        Public Function ResolvePdfPath(relativePath As String) As String
            Return StoragePathGuard.ResolveUnder(_rootPath, _pdfFolderPath, relativePath, "PDF ebook")
        End Function

        Private Shared Function ReadAndValidate(sourcePath As String) As ValidatedPdf
            If String.IsNullOrWhiteSpace(sourcePath) Then
                Throw New ArgumentException("File PDF belum dipilih.", "sourcePath")
            End If

            Dim extension As String = Path.GetExtension(sourcePath).ToLowerInvariant()
            If extension <> FileExtension Then
                Throw New ArgumentException("File ebook harus berformat PDF.", "sourcePath")
            End If

            Dim info As New FileInfo(sourcePath)
            If Not info.Exists Then
                Throw New ArgumentException("File PDF tidak ditemukan.", "sourcePath")
            End If
            If info.Length = 0 Then
                Throw New ArgumentException("File PDF kosong atau rusak.", "sourcePath")
            End If
            If info.Length > AppConfig.MAX_FILE_SIZE Then
                Throw New ArgumentException("Ukuran file PDF melebihi batas 10 MB.", "sourcePath")
            End If

            Dim bytes As Byte()
            Try
                Using stream As New FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read)
                    Using buffer As New MemoryStream()
                        stream.CopyTo(buffer)
                        bytes = buffer.ToArray()
                    End Using
                End Using
            Catch ex As UnauthorizedAccessException
                Throw New IOException("File PDF tidak dapat dibaca karena akses ditolak.", ex)
            Catch ex As IOException
                Throw New IOException("File PDF tidak dapat dibaca: " & ex.Message, ex)
            End Try

            If bytes.Length = 0 Then
                Throw New ArgumentException("File PDF kosong atau rusak.", "sourcePath")
            End If
            If bytes.Length > AppConfig.MAX_FILE_SIZE Then
                Throw New ArgumentException("Ukuran file PDF melebihi batas 10 MB.", "sourcePath")
            End If

            If Not HasPdfHeader(bytes) Then
                Throw New ArgumentException("File bukan PDF yang valid (header %PDF- tidak ditemukan).", "sourcePath")
            End If
            If Not HasPdfEndMarker(bytes) Then
                Throw New ArgumentException("Struktur PDF tidak lengkap (penanda akhir %%EOF tidak ditemukan).", "sourcePath")
            End If

            Return New ValidatedPdf(bytes)
        End Function

        Private Shared Function HasPdfHeader(bytes As Byte()) As Boolean
            Dim header As Byte() = Encoding.ASCII.GetBytes("%PDF-")
            If bytes.Length < header.Length Then
                Return False
            End If
            For i As Integer = 0 To header.Length - 1
                If bytes(i) <> header(i) Then
                    Return False
                End If
            Next
            Return True
        End Function

        Private Shared Function HasPdfEndMarker(bytes As Byte()) As Boolean
            Dim marker As Byte() = Encoding.ASCII.GetBytes("%%EOF")
            Dim start As Integer = Math.Max(0, bytes.Length - 1024)
            For i As Integer = start To bytes.Length - marker.Length
                Dim match As Boolean = True
                For j As Integer = 0 To marker.Length - 1
                    If bytes(i + j) <> marker(j) Then
                        match = False
                        Exit For
                    End If
                Next
                If match Then
                    Return True
                End If
            Next
            Return False
        End Function

        Private NotInheritable Class ValidatedPdf

            Public Sub New(bytes As Byte())
                Me.Bytes = bytes
            End Sub

            Public ReadOnly Property Bytes As Byte()

        End Class

    End Class

    ''' <summary>Informasi ringkas file PDF yang lolos validasi.</summary>
    Public NotInheritable Class PdfFileInfo

        Public Sub New(sizeBytes As Long, fileName As String)
            Me.SizeBytes = sizeBytes
            Me.FileName = fileName
        End Sub

        Public ReadOnly Property SizeBytes As Long
        Public ReadOnly Property FileName As String

    End Class

End Namespace
