Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO
Imports SmartBookHub.Data

Namespace Storage

    ''' <summary>
    ''' Menyimpan file cover di bawah root data aplikasi per pengguna
    ''' (%LOCALAPPDATA%\SmartBookHub) pada folder logis Images/Covers dan
    ''' mengembalikan path relatif untuk database. Nama file selalu
    ''' BOOK_###.ext, bukan nama asli pengguna.
    ''' </summary>
    Public Class CoverStorageService

        Public Const RelativeCoverFolder As String = "Images/Covers"
        Public Const FileNamePrefix As String = "BOOK_"
        Public Const StorageFolderName As String = "SmartBookHub"
        Public Const StorageRootEnvironmentVariable As String = "SMARTBOOKHUB_STORAGE_ROOT"
        Private Const MaxStorageRootLength As Integer = 240

        Private Shared ReadOnly AllowedExtensions As String() = {".jpg", ".jpeg", ".png"}

        Private ReadOnly _rootPath As String
        Private ReadOnly _coversPath As String

        Public Sub New()
            Me.New(GetDefaultStorageRoot())
        End Sub

        Public Sub New(rootPath As String)
            If String.IsNullOrWhiteSpace(rootPath) Then
                Throw New ArgumentException("Root storage cover tidak valid.", "rootPath")
            End If
            Try
                _rootPath = Path.GetFullPath(rootPath)
                _coversPath = Path.GetFullPath(Path.Combine(_rootPath, "Images", "Covers"))
            Catch ex As Exception When TypeOf ex Is ArgumentException OrElse TypeOf ex Is NotSupportedException
                Throw New ArgumentException("Root storage cover tidak valid.", "rootPath", ex)
            End Try
        End Sub

        ''' <summary>
        ''' Root data aplikasi per pengguna Windows saat ini. Nilai environment
        ''' SMARTBOOKHUB_STORAGE_ROOT (path absolut) dapat memisahkan storage
        ''' demo dari data normal; nilai relatif/tidak valid selalu ditolak.
        ''' Tidak pernah memakai folder executable atau working directory.
        ''' </summary>
        Public Shared Function GetDefaultStorageRoot() As String
            Dim configured As String = Environment.GetEnvironmentVariable(StorageRootEnvironmentVariable)
            If Not String.IsNullOrWhiteSpace(configured) Then
                Dim trimmed As String = configured.Trim()
                If Not Path.IsPathRooted(trimmed) Then
                    Throw New InvalidOperationException(
                        StorageRootEnvironmentVariable & " harus berupa path folder absolut.")
                End If
                If trimmed.Length > MaxStorageRootLength Then
                    Throw New InvalidOperationException(
                        StorageRootEnvironmentVariable & " terlalu panjang (maksimal " &
                        MaxStorageRootLength & " karakter).")
                End If
                Try
                    Return Path.GetFullPath(trimmed)
                Catch ex As Exception When TypeOf ex Is ArgumentException OrElse
                                           TypeOf ex Is NotSupportedException OrElse
                                           TypeOf ex Is PathTooLongException
                    Throw New InvalidOperationException(
                        StorageRootEnvironmentVariable & " bukan path folder yang valid.", ex)
                End Try
            End If

            Dim localAppData As String =
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
            If String.IsNullOrWhiteSpace(localAppData) Then
                Throw New InvalidOperationException(
                    "Folder Local Application Data Windows tidak tersedia.")
            End If
            Return Path.Combine(localAppData, StorageFolderName)
        End Function

        Public ReadOnly Property RootPath As String
            Get
                Return _rootPath
            End Get
        End Property

        ''' <summary>
        ''' Memastikan root data dan folder cover ada serta dapat ditulis.
        ''' Melempar IOException dengan pesan jelas bila penyimpanan tidak tersedia.
        ''' </summary>
        Public Sub EnsureStorageReady()
            Try
                Directory.CreateDirectory(_rootPath)
                Directory.CreateDirectory(_coversPath)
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
                System.Diagnostics.Debug.WriteLine("Probe writability gagal dihapus: " & ex.Message)
            Catch ex As IOException
                System.Diagnostics.Debug.WriteLine("Probe writability gagal dihapus: " & ex.Message)
            End Try
        End Sub

        ''' <summary>
        ''' Memvalidasi file sumber, menyalinnya ke folder cover dengan nama unik,
        ''' lalu mengembalikan path relatif yang disimpan ke database.
        ''' </summary>
        Public Function SaveCover(sourcePath As String) As String
            Dim validated As ValidatedCover = ReadAndValidate(sourcePath)

            EnsureStorageReady()

            For index As Integer = 1 To 99999
                Dim fileName As String = FileNamePrefix & index.ToString("D3") & validated.Extension
                Dim relativePath As String = RelativeCoverFolder & "/" & fileName
                Dim fullPath As String = ResolveCoverPath(relativePath)

                Try
                    Using stream As New FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None)
                        stream.Write(validated.Bytes, 0, validated.Bytes.Length)
                    End Using
                    Return relativePath
                Catch ex As IOException When File.Exists(fullPath)
                    Continue For
                Catch ex As UnauthorizedAccessException
                    Throw New IOException("File cover tidak dapat disimpan karena akses file ditolak.", ex)
                Catch ex As IOException
                    Dim reason As String = ex.Message
                    Try
                        If File.Exists(fullPath) Then
                            File.Delete(fullPath)
                        End If
                    Catch cleanupError As Exception
                        Throw New IOException(
                            "File cover tidak dapat disimpan dan sisa file gagal dibersihkan.",
                            New AggregateException(ex, cleanupError))
                    End Try
                    Throw New IOException("File cover tidak dapat disimpan: " & reason, ex)
                End Try
            Next

            Throw New InvalidOperationException("Tidak tersedia nama file cover yang unik.")
        End Function

        ''' <summary>Membaca dan memvalidasi file sumber tanpa menyimpannya.</summary>
        Public Function ReadValidatedCoverBytes(sourcePath As String) As Byte()
            Return ReadAndValidate(sourcePath).Bytes
        End Function

        ''' <summary>
        ''' Membaca bytes cover yang sudah tersimpan. Mengembalikan Nothing bila
        ''' file tidak ada (path database dibiarkan apa adanya).
        ''' </summary>
        Public Function ReadExistingCoverBytes(relativePath As String) As Byte()
            If String.IsNullOrWhiteSpace(relativePath) Then
                Return Nothing
            End If

            Dim fullPath As String = ResolveCoverPath(relativePath)
            If Not File.Exists(fullPath) Then
                Return Nothing
            End If

            Try
                Using stream As New FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read)
                    Using buffer As New MemoryStream()
                        stream.CopyTo(buffer)
                        Return buffer.ToArray()
                    End Using
                End Using
            Catch ex As UnauthorizedAccessException
                Throw New IOException("File cover tidak dapat dibaca karena akses ditolak.", ex)
            Catch ex As IOException
                Throw New IOException("File cover tidak dapat dibaca: " & ex.Message, ex)
            End Try
        End Function

        ''' <summary>True bila file cover tersimpan ada dan path-nya aman.</summary>
        Public Function CoverFileExists(relativePath As String) As Boolean
            If String.IsNullOrWhiteSpace(relativePath) Then
                Return False
            End If
            Try
                Return File.Exists(ResolveCoverPath(relativePath))
            Catch ex As Exception When TypeOf ex Is ArgumentException OrElse
                                       TypeOf ex Is IOException OrElse
                                       TypeOf ex Is UnauthorizedAccessException
                Return False
            End Try
        End Function

        ''' <summary>Menghapus file cover bila ada. Mengembalikan True bila terhapus.</summary>
        Public Function DeleteCoverIfExists(relativePath As String) As Boolean
            If String.IsNullOrWhiteSpace(relativePath) Then
                Return False
            End If

            Dim fullPath As String = ResolveCoverPath(relativePath)
            If Not File.Exists(fullPath) Then
                Return False
            End If

            Try
                File.Delete(fullPath)
                Return True
            Catch ex As UnauthorizedAccessException
                Throw New IOException("File cover tidak dapat dihapus karena akses ditolak.", ex)
            Catch ex As IOException
                Throw New IOException("File cover tidak dapat dihapus: " & ex.Message, ex)
            End Try
        End Function

        ''' <summary>
        ''' Mengubah path relatif menjadi path absolut dan memastikan hasilnya
        ''' tetap berada di dalam folder Images/Covers pada root data aplikasi.
        ''' Path absolut, UNC, campuran pemisah, dan segmen . / .. ditolak.
        ''' </summary>
        Public Function ResolveCoverPath(relativePath As String) As String
            If String.IsNullOrWhiteSpace(relativePath) Then
                Throw New ArgumentException("Path cover tidak valid.", "relativePath")
            End If

            If relativePath.IndexOf("/"c) >= 0 AndAlso relativePath.IndexOf("\"c) >= 0 Then
                Throw New ArgumentException(
                    "Path cover tidak boleh mencampur pemisah folder.", "relativePath")
            End If

            Dim normalized As String = relativePath.Replace("/"c, "\"c)
            If Path.IsPathRooted(normalized) Then
                Throw New ArgumentException("Path cover tidak boleh absolut.", "relativePath")
            End If

            For Each segment As String In normalized.Split("\"c)
                If segment = "." OrElse segment = ".." Then
                    Throw New ArgumentException(
                        "Path cover tidak boleh memakai segmen . atau ...", "relativePath")
                End If
            Next

            Dim fullPath As String
            Try
                fullPath = Path.GetFullPath(Path.Combine(_rootPath, normalized))
            Catch ex As Exception When TypeOf ex Is ArgumentException OrElse
                                       TypeOf ex Is NotSupportedException OrElse
                                       TypeOf ex Is PathTooLongException
                Throw New ArgumentException("Path cover tidak valid.", "relativePath", ex)
            End Try

            Dim coversPrefix As String = _coversPath.TrimEnd("\"c) & "\"
            If Not fullPath.StartsWith(coversPrefix, StringComparison.OrdinalIgnoreCase) Then
                Throw New ArgumentException("Path cover berada di luar folder cover aplikasi.", "relativePath")
            End If

            Return fullPath
        End Function

        Private Shared Function ReadAndValidate(sourcePath As String) As ValidatedCover
            If String.IsNullOrWhiteSpace(sourcePath) Then
                Throw New ArgumentException("File cover belum dipilih.", "sourcePath")
            End If

            Dim extension As String = Path.GetExtension(sourcePath).ToLowerInvariant()
            If Array.IndexOf(AllowedExtensions, extension) < 0 Then
                Throw New ArgumentException("File cover harus berformat JPG, JPEG, atau PNG.", "sourcePath")
            End If

            Dim info As New FileInfo(sourcePath)
            If Not info.Exists Then
                Throw New ArgumentException("File cover tidak ditemukan.", "sourcePath")
            End If
            If info.Length > AppConfig.MAX_FILE_SIZE Then
                Throw New ArgumentException("Ukuran file cover melebihi batas 10 MB.", "sourcePath")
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
                Throw New IOException("File cover tidak dapat dibaca karena akses ditolak.", ex)
            Catch ex As IOException
                Throw New IOException("File cover tidak dapat dibaca: " & ex.Message, ex)
            End Try

            If bytes.Length = 0 Then
                Throw New ArgumentException("File cover kosong atau rusak.", "sourcePath")
            End If
            If bytes.Length > AppConfig.MAX_FILE_SIZE Then
                Throw New ArgumentException("Ukuran file cover melebihi batas 10 MB.", "sourcePath")
            End If

            Dim actualExtension As String
            Try
                Using imageStream As New MemoryStream(bytes)
                    Using image As Image = Image.FromStream(imageStream, False, True)
                        If image.Width <= 0 OrElse image.Height <= 0 Then
                            Throw New ArgumentException("Gambar cover tidak valid.", "sourcePath")
                        End If
                        actualExtension = ResolveActualExtension(image.RawFormat)
                    End Using
                End Using
            Catch ex As ArgumentException
                Throw New ArgumentException("File cover tidak dapat dibaca sebagai gambar yang valid.", "sourcePath", ex)
            Catch ex As OutOfMemoryException
                Throw New ArgumentException("File cover tidak dapat dibaca sebagai gambar yang valid.", "sourcePath", ex)
            End Try

            Dim isPng As Boolean = extension = ".png"
            Dim actualIsPng As Boolean = actualExtension = ".png"
            If isPng <> actualIsPng Then
                Throw New ArgumentException("Isi file tidak sesuai dengan ekstensinya.", "sourcePath")
            End If

            Return New ValidatedCover(bytes, actualExtension)
        End Function

        Private Shared Function ResolveActualExtension(format As ImageFormat) As String
            If format.Equals(ImageFormat.Jpeg) Then
                Return ".jpg"
            End If
            If format.Equals(ImageFormat.Png) Then
                Return ".png"
            End If
            Throw New ArgumentException("Isi file bukan gambar JPG/PNG yang didukung.", "format")
        End Function

        Private NotInheritable Class ValidatedCover

            Public Sub New(bytes As Byte(), extension As String)
                Me.Bytes = bytes
                Me.Extension = extension
            End Sub

            Public ReadOnly Property Bytes As Byte()
            Public ReadOnly Property Extension As String

        End Class

    End Class

End Namespace