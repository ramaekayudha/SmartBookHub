Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Data.SqlClient
Imports System.IO
Imports SmartBookHub.Enums
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Repositories
Imports SmartBookHub.Storage

Namespace Services

    ''' <summary>
    ''' Aturan bisnis ebook (FR-05) termasuk upload, unduh, dan kompensasi
    ''' file PDF/cover di storage D-23. Administrator-only di service.
    ''' </summary>
    Public Class EbookService

        Public Const MaxEbookCodeLength As Integer = 30
        Public Const MaxTitleLength As Integer = 200
        Public Const MaxAuthorLength As Integer = 150
        Public Const MaxPrice As Decimal = 9999999999999999.99D

        Private ReadOnly _repository As EbookRepository
        Private ReadOnly _coverStorage As CoverStorageService
        Private ReadOnly _pdfStorage As EbookStorageService

        Public Sub New()
            Me.New(New EbookRepository(), New CoverStorageService(), New EbookStorageService())
        End Sub

        Public Sub New(repository As EbookRepository, coverStorage As CoverStorageService, pdfStorage As EbookStorageService)
            If repository Is Nothing Then
                Throw New ArgumentNullException("repository")
            End If
            If coverStorage Is Nothing Then
                Throw New ArgumentNullException("coverStorage")
            End If
            If pdfStorage Is Nothing Then
                Throw New ArgumentNullException("pdfStorage")
            End If
            _repository = repository
            _coverStorage = coverStorage
            _pdfStorage = pdfStorage
        End Sub

        Public Function GetEbooks(searchTerm As String) As List(Of EbookModel)
            EnsureAdministrator()
            Dim term As String = If(searchTerm, String.Empty).Trim()
            If term.Length = 0 Then
                Return _repository.GetAll()
            End If
            Return _repository.Search(term)
        End Function

        Public Function GetEbook(ebookId As Integer) As EbookModel
            EnsureAdministrator()
            If ebookId <= 0 Then
                Return Nothing
            End If
            Return _repository.GetByID(ebookId)
        End Function

        ''' <summary>
        ''' Menyimpan ebook baru. File cover/PDF disalin lebih dulu; kegagalan
        ''' insert atau kegagalan salah satu salinan akan membersihkan file baru.
        ''' </summary>
        Public Function Create(ebook As EbookModel, coverSourcePath As String, pdfSourcePath As String) As EbookModel
            EnsureAdministrator()
            Dim clean As EbookModel = Validate(ebook)

            If String.IsNullOrWhiteSpace(pdfSourcePath) Then
                Throw New ArgumentException("File PDF ebook wajib dipilih.")
            End If
            If _repository.ExistsCode(clean.EbookCode, 0) Then
                Throw New InvalidOperationException("Kode ebook sudah digunakan.")
            End If

            Dim savedCover As String = Nothing
            Dim savedPdf As String = Nothing
            Try
                If Not String.IsNullOrWhiteSpace(coverSourcePath) Then
                    savedCover = _coverStorage.SaveCover(coverSourcePath)
                End If
                savedPdf = _pdfStorage.SavePdf(pdfSourcePath)
            Catch ex As Exception
                CleanupNewFiles(savedCover, savedPdf, ex)
                Throw
            End Try

            clean.CoverPath = savedCover
            clean.PdfPath = savedPdf

            Try
                clean.EbookID = _repository.Create(clean)
            Catch ex As Exception
                CleanupNewFiles(savedCover, savedPdf, ex)
                ThrowDatabaseError(ex, "menyimpan")
                Throw
            End Try

            Return clean
        End Function

        ''' <summary>
        ''' Mengubah ebook. PDF baru opsional (PDF lama dipertahankan bila tidak
        ''' diganti). Mengembalikan pesan peringatan bila cleanup file lama gagal.
        ''' </summary>
        Public Function Update(ebook As EbookModel, coverSourcePath As String, pdfSourcePath As String, _
                               removeCover As Boolean) As String
            EnsureAdministrator()
            If ebook Is Nothing Then
                Throw New ArgumentNullException("ebook")
            End If
            If ebook.EbookID <= 0 Then
                Throw New ArgumentException("Ebook yang akan diubah tidak valid.", "ebook")
            End If

            Dim clean As EbookModel = Validate(ebook)
            clean.EbookID = ebook.EbookID

            Dim existing As EbookModel = _repository.GetByID(clean.EbookID)
            If existing Is Nothing Then
                Throw New InvalidOperationException("Ebook tidak ditemukan atau sudah dihapus.")
            End If

            If _repository.ExistsCode(clean.EbookCode, clean.EbookID) Then
                Throw New InvalidOperationException("Kode ebook sudah digunakan.")
            End If

            Dim oldCover As String = existing.CoverPath
            Dim oldPdf As String = existing.PdfPath
            Dim newCover As String = Nothing
            Dim newPdf As String = Nothing

            Try
                If Not String.IsNullOrWhiteSpace(coverSourcePath) Then
                    newCover = _coverStorage.SaveCover(coverSourcePath)
                End If
                If Not String.IsNullOrWhiteSpace(pdfSourcePath) Then
                    newPdf = _pdfStorage.SavePdf(pdfSourcePath)
                End If
            Catch ex As Exception
                CleanupNewFiles(newCover, newPdf, ex)
                Throw
            End Try

            If newCover IsNot Nothing Then
                clean.CoverPath = newCover
            ElseIf removeCover Then
                clean.CoverPath = Nothing
            Else
                clean.CoverPath = oldCover
            End If

            If newPdf IsNot Nothing Then
                clean.PdfPath = newPdf
            Else
                clean.PdfPath = oldPdf
            End If

            If String.IsNullOrWhiteSpace(clean.PdfPath) Then
                CleanupNewFiles(newCover, newPdf, Nothing)
                Throw New ArgumentException("File PDF ebook wajib tersedia.")
            End If

            Try
                _repository.Update(clean)
            Catch ex As Exception
                CleanupNewFiles(newCover, newPdf, ex)
                ThrowDatabaseError(ex, "mengubah")
                Throw
            End Try

            Dim warnings As New List(Of String)()
            If Not String.IsNullOrWhiteSpace(oldCover) AndAlso Not PathsEqual(oldCover, clean.CoverPath) Then
                If _repository.CountCoverReferences(oldCover, clean.EbookID) = 0 Then
                    Try
                        _coverStorage.DeleteCoverIfExists(oldCover)
                    Catch ex As Exception
                        warnings.Add("file cover lama gagal dibersihkan: " & ex.Message)
                    End Try
                End If
            End If

            If Not String.IsNullOrWhiteSpace(oldPdf) AndAlso Not PathsEqual(oldPdf, clean.PdfPath) Then
                If _repository.CountPdfReferences(oldPdf, clean.EbookID) = 0 Then
                    Try
                        _pdfStorage.DeletePdfIfExists(oldPdf)
                    Catch ex As Exception
                        warnings.Add("file PDF lama gagal dibersihkan: " & ex.Message)
                    End Try
                End If
            End If

            If warnings.Count = 0 Then
                Return Nothing
            End If
            Return "Data ebook tersimpan, tetapi " & String.Join("; ", warnings.ToArray()) & "."
        End Function

        ''' <summary>
        ''' Menghapus ebook: record database lebih dulu, file hanya bila tidak
        ''' dipakai record lain. Ebook yang sudah dipakai transaksi ditolak.
        ''' </summary>
        Public Function Delete(ebookId As Integer) As String
            EnsureAdministrator()
            If ebookId <= 0 Then
                Throw New ArgumentException("Ebook yang akan dihapus tidak valid.", "ebookId")
            End If

            Dim existing As EbookModel = _repository.GetByID(ebookId)
            If existing Is Nothing Then
                Throw New InvalidOperationException("Ebook tidak ditemukan atau sudah dihapus.")
            End If

            Dim transactionCount As Integer = _repository.CountTransactionDetails(ebookId)
            If transactionCount > 0 Then
                Throw New InvalidOperationException(
                    "Ebook tidak dapat dihapus karena sudah digunakan pada " & transactionCount & " detail transaksi.")
            End If

            Try
                _repository.Delete(ebookId)
            Catch ex As SqlException When ex.Number = 547
                Throw New InvalidOperationException(
                    "Ebook tidak dapat dihapus karena masih direferensikan data lain.", ex)
            End Try

            Dim warnings As New List(Of String)()
            Dim cover As String = existing.CoverPath
            If Not String.IsNullOrWhiteSpace(cover) AndAlso _repository.CountCoverReferences(cover, ebookId) = 0 Then
                Try
                    _coverStorage.DeleteCoverIfExists(cover)
                Catch ex As Exception
                    warnings.Add("file cover gagal dibersihkan: " & ex.Message)
                End Try
            End If

            Dim pdf As String = existing.PdfPath
            If Not String.IsNullOrWhiteSpace(pdf) AndAlso _repository.CountPdfReferences(pdf, ebookId) = 0 Then
                Try
                    _pdfStorage.DeletePdfIfExists(pdf)
                Catch ex As Exception
                    warnings.Add("file PDF gagal dibersihkan: " & ex.Message)
                End Try
            End If

            If warnings.Count = 0 Then
                Return Nothing
            End If
            Return "Ebook terhapus, tetapi " & String.Join("; ", warnings.ToArray()) & "."
        End Function

        ''' <summary>
        ''' Menyalin PDF ebook ke lokasi unduhan pilihan pengguna. Path database
        ''' tidak diubah walaupun file sumber hilang.
        ''' </summary>
        Public Sub ExportPdf(ebookId As Integer, destinationPath As String)
            EnsureAdministrator()
            If ebookId <= 0 Then
                Throw New ArgumentException("Ebook yang akan diunduh tidak valid.", "ebookId")
            End If
            Dim existing As EbookModel = _repository.GetByID(ebookId)
            If existing Is Nothing Then
                Throw New InvalidOperationException("Ebook tidak ditemukan atau sudah dihapus.")
            End If
            If String.IsNullOrWhiteSpace(existing.PdfPath) Then
                Throw New InvalidOperationException("Ebook ini tidak memiliki file PDF.")
            End If
            _pdfStorage.CopyPdfTo(existing.PdfPath, destinationPath)
        End Sub

        Private Function Validate(ebook As EbookModel) As EbookModel
            If ebook Is Nothing Then
                Throw New ArgumentNullException("ebook")
            End If

            Dim clean As New EbookModel()
            clean.EbookCode = RequireText(ebook.EbookCode, "Kode ebook", MaxEbookCodeLength)
            clean.Title = RequireText(ebook.Title, "Judul ebook", MaxTitleLength)
            clean.Author = OptionalText(ebook.Author, "Penulis", MaxAuthorLength)

            If ebook.CategoryID.HasValue Then
                If ebook.CategoryID.Value <= 0 Then
                    Throw New ArgumentException("Kategori yang dipilih tidak valid.", "ebook")
                End If
                If Not _repository.CategoryExists(ebook.CategoryID.Value) Then
                    Throw New ArgumentException("Kategori yang dipilih tidak ditemukan.", "ebook")
                End If
                clean.CategoryID = ebook.CategoryID.Value
            End If

            If ebook.Price < 0D Then
                Throw New ArgumentException("Harga tidak boleh negatif.", "ebook")
            End If
            If ebook.Price > MaxPrice Then
                Throw New ArgumentException("Harga melebihi batas nilai yang dapat disimpan.", "ebook")
            End If
            clean.Price = ebook.Price

            Return clean
        End Function

        Private Shared Function RequireText(value As String, fieldName As String, maxLength As Integer) As String
            Dim clean As String = If(value, String.Empty).Trim()
            If clean.Length = 0 Then
                Throw New ArgumentException(fieldName & " wajib diisi.")
            End If
            If clean.Length > maxLength Then
                Throw New ArgumentException(fieldName & " maksimal " & maxLength & " karakter.")
            End If
            Return clean
        End Function

        Private Shared Function OptionalText(value As String, fieldName As String, maxLength As Integer) As String
            Dim clean As String = If(value, String.Empty).Trim()
            If clean.Length = 0 Then
                Return Nothing
            End If
            If clean.Length > maxLength Then
                Throw New ArgumentException(fieldName & " maksimal " & maxLength & " karakter.")
            End If
            Return clean
        End Function

        Private Shared Sub EnsureAdministrator()
            If Not SessionContext.HasRole(UserRole.Administrator) Then
                Throw New UnauthorizedAccessException("Modul ebook hanya dapat diakses Administrator.")
            End If
        End Sub

        Private Sub CleanupNewFiles(newCover As String, newPdf As String, original As Exception)
            Dim cleanupError As Exception = Nothing

            If Not String.IsNullOrWhiteSpace(newPdf) Then
                Try
                    _pdfStorage.DeletePdfIfExists(newPdf)
                Catch ex As Exception
                    cleanupError = ex
                End Try
            End If

            If Not String.IsNullOrWhiteSpace(newCover) Then
                Try
                    _coverStorage.DeleteCoverIfExists(newCover)
                Catch ex As Exception
                    If cleanupError Is Nothing Then
                        cleanupError = ex
                    End If
                End Try
            End If

            If cleanupError Is Nothing Then
                Return
            End If

            If original Is Nothing Then
                Throw New IOException("File baru tidak dapat dibersihkan setelah penyimpanan dibatalkan.", cleanupError)
            End If
            Throw New InvalidOperationException(
                "Penyimpanan data gagal dan file baru tidak dapat dibersihkan.",
                New AggregateException(original, cleanupError))
        End Sub

        Private Shared Sub ThrowDatabaseError(ex As Exception, action As String)
            Dim sqlError As SqlException = TryCast(ex, SqlException)
            If sqlError Is Nothing Then
                Return
            End If
            If sqlError.Number = 2601 OrElse sqlError.Number = 2627 Then
                Throw New InvalidOperationException("Kode ebook sudah digunakan.", ex)
            End If
            If sqlError.Number = 547 Then
                Throw New InvalidOperationException("Kategori yang dipilih tidak valid atau masih digunakan.", ex)
            End If
        End Sub

        Private Shared Function PathsEqual(left As String, right As String) As Boolean
            If String.IsNullOrWhiteSpace(left) OrElse String.IsNullOrWhiteSpace(right) Then
                Return String.IsNullOrWhiteSpace(left) AndAlso String.IsNullOrWhiteSpace(right)
            End If
            Return String.Equals(left.Replace("/", "\"), right.Replace("/", "\"), StringComparison.OrdinalIgnoreCase)
        End Function

    End Class

End Namespace
