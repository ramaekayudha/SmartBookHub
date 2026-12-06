Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Data.SqlClient
Imports SmartBookHub.Enums
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Repositories
Imports SmartBookHub.Storage

Namespace Services

    ''' <summary>
    ''' Aturan bisnis buku fisik (FR-04) termasuk orkestrasi file cover.
    ''' Batas panjang mengikuti definisi schema yang dipakai aplikasi ini
    ''' (lihat docs/DECISIONS.md D-26) dan tidak menambah unique index baru.
    ''' </summary>
    Public Class BookService

        Public Const MaxBookCodeLength As Integer = 30
        Public Const MaxTitleLength As Integer = 200
        Public Const MaxAuthorLength As Integer = 150
        Public Const MaxIsbnLength As Integer = 30
        Public Const MaxPrice As Decimal = 9999999999999999.99D

        Private ReadOnly _repository As BookRepository
        Private ReadOnly _storage As CoverStorageService

        Public Sub New()
            Me.New(New BookRepository(), New CoverStorageService())
        End Sub

        Public Sub New(repository As BookRepository, storage As CoverStorageService)
            If repository Is Nothing Then
                Throw New ArgumentNullException("repository")
            End If
            If storage Is Nothing Then
                Throw New ArgumentNullException("storage")
            End If
            _repository = repository
            _storage = storage
        End Sub

        Public Function GetBooks(searchTerm As String) As List(Of BookModel)
            EnsureAdministrator()
            Dim term As String = If(searchTerm, String.Empty).Trim()
            If term.Length = 0 Then
                Return _repository.GetAll()
            End If
            Return _repository.Search(term)
        End Function

        Public Function GetBook(bookId As Integer) As BookModel
            EnsureAdministrator()
            If bookId <= 0 Then
                Return Nothing
            End If
            Return _repository.GetByID(bookId)
        End Function

        ''' <summary>
        ''' Menyimpan buku baru. Bila cover dipilih, file disalin lebih dulu;
        ''' kegagalan insert database akan menghapus file baru tersebut.
        ''' </summary>
        Public Function Create(book As BookModel, coverSourcePath As String) As BookModel
            EnsureAdministrator()
            Dim clean As BookModel = Validate(book)

            If _repository.ExistsCode(clean.BookCode, 0) Then
                Throw New InvalidOperationException("Kode buku sudah digunakan.")
            End If

            Dim savedCover As String = Nothing
            If Not String.IsNullOrWhiteSpace(coverSourcePath) Then
                savedCover = _storage.SaveCover(coverSourcePath)
            End If
            clean.CoverPath = savedCover

            Try
                clean.BookID = _repository.Create(clean)
            Catch ex As Exception
                CleanupNewCover(savedCover, ex)
                ThrowDatabaseError(ex, "menyimpan")
                Throw
            End Try

            Return clean
        End Function

        ''' <summary>
        ''' Mengubah buku. Mengembalikan pesan peringatan cleanup (atau Nothing)
        ''' bila record tersimpan tetapi file cover lama gagal dihapus.
        ''' </summary>
        Public Function Update(book As BookModel, coverSourcePath As String, removeCover As Boolean) As String
            EnsureAdministrator()
            If book Is Nothing Then
                Throw New ArgumentNullException("book")
            End If
            If book.BookID <= 0 Then
                Throw New ArgumentException("Buku yang akan diubah tidak valid.", "book")
            End If

            Dim clean As BookModel = Validate(book)
            clean.BookID = book.BookID

            Dim existing As BookModel = _repository.GetByID(clean.BookID)
            If existing Is Nothing Then
                Throw New InvalidOperationException("Buku tidak ditemukan atau sudah dihapus.")
            End If

            If _repository.ExistsCode(clean.BookCode, clean.BookID) Then
                Throw New InvalidOperationException("Kode buku sudah digunakan.")
            End If

            Dim oldCover As String = existing.CoverPath
            Dim newCover As String = Nothing
            If Not String.IsNullOrWhiteSpace(coverSourcePath) Then
                newCover = _storage.SaveCover(coverSourcePath)
            End If

            If newCover IsNot Nothing Then
                clean.CoverPath = newCover
            ElseIf removeCover Then
                clean.CoverPath = Nothing
            Else
                clean.CoverPath = oldCover
            End If

            Try
                _repository.Update(clean)
            Catch ex As Exception
                CleanupNewCover(newCover, ex)
                ThrowDatabaseError(ex, "mengubah")
                Throw
            End Try

            If Not String.IsNullOrWhiteSpace(oldCover) AndAlso Not PathsEqual(oldCover, clean.CoverPath) Then
                If _repository.CountCoverReferences(oldCover, clean.BookID) = 0 Then
                    Try
                        _storage.DeleteCoverIfExists(oldCover)
                    Catch ex As Exception
                        Return "Data buku tersimpan, tetapi file cover lama gagal dibersihkan: " & ex.Message
                    End Try
                End If
            End If

            Return Nothing
        End Function

        ''' <summary>
        ''' Menghapus buku: record database lebih dulu, file cover hanya bila
        ''' tidak dipakai record lain. Mengembalikan pesan peringatan cleanup.
        ''' </summary>
        Public Function Delete(bookId As Integer) As String
            EnsureAdministrator()
            If bookId <= 0 Then
                Throw New ArgumentException("Buku yang akan dihapus tidak valid.", "bookId")
            End If

            Dim existing As BookModel = _repository.GetByID(bookId)
            If existing Is Nothing Then
                Throw New InvalidOperationException("Buku tidak ditemukan atau sudah dihapus.")
            End If

            Dim transactionCount As Integer = _repository.CountTransactionDetails(bookId)
            If transactionCount > 0 Then
                Throw New InvalidOperationException(
                    "Buku tidak dapat dihapus karena sudah digunakan pada " & transactionCount & " detail transaksi.")
            End If

            Try
                _repository.Delete(bookId)
            Catch ex As SqlException When ex.Number = 547
                Throw New InvalidOperationException(
                    "Buku tidak dapat dihapus karena masih direferensikan data lain.", ex)
            End Try

            Dim cover As String = existing.CoverPath
            If Not String.IsNullOrWhiteSpace(cover) AndAlso _repository.CountCoverReferences(cover, bookId) = 0 Then
                Try
                    _storage.DeleteCoverIfExists(cover)
                Catch ex As Exception
                    Return "Buku terhapus, tetapi file cover gagal dibersihkan: " & ex.Message
                End Try
            End If

            Return Nothing
        End Function

        Private Function Validate(book As BookModel) As BookModel
            If book Is Nothing Then
                Throw New ArgumentNullException("book")
            End If

            Dim clean As New BookModel()
            clean.BookCode = RequireText(book.BookCode, "Kode buku", MaxBookCodeLength)
            clean.Title = RequireText(book.Title, "Judul buku", MaxTitleLength)
            clean.Author = OptionalText(book.Author, "Penulis", MaxAuthorLength)
            clean.ISBN = OptionalText(book.ISBN, "ISBN", MaxIsbnLength)

            If book.CategoryID.HasValue Then
                If book.CategoryID.Value <= 0 Then
                    Throw New ArgumentException("Kategori yang dipilih tidak valid.", "book")
                End If
                If Not _repository.CategoryExists(book.CategoryID.Value) Then
                    Throw New ArgumentException("Kategori yang dipilih tidak ditemukan.", "book")
                End If
                clean.CategoryID = book.CategoryID.Value
            End If

            If book.Price < 0D Then
                Throw New ArgumentException("Harga tidak boleh negatif.", "book")
            End If
            If book.Price > MaxPrice Then
                Throw New ArgumentException("Harga melebihi batas nilai yang dapat disimpan.", "book")
            End If
            clean.Price = book.Price

            If book.Stock < 0 Then
                Throw New ArgumentException("Stok tidak boleh negatif.", "book")
            End If
            clean.Stock = book.Stock

            clean.ProductType = ProductType.Buku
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
                Throw New UnauthorizedAccessException("Modul buku hanya dapat diakses Administrator.")
            End If
        End Sub

        Private Sub CleanupNewCover(relativePath As String, original As Exception)
            If String.IsNullOrWhiteSpace(relativePath) Then
                Return
            End If

            Try
                _storage.DeleteCoverIfExists(relativePath)
            Catch cleanupError As Exception
                Throw New InvalidOperationException(
                    "Penyimpanan data gagal dan file cover baru tidak dapat dibersihkan.",
                    New AggregateException(original, cleanupError))
            End Try
        End Sub

        Private Shared Sub ThrowDatabaseError(ex As Exception, action As String)
            Dim sqlError As SqlException = TryCast(ex, SqlException)
            If sqlError Is Nothing Then
                Return
            End If
            If sqlError.Number = 2601 OrElse sqlError.Number = 2627 Then
                Throw New InvalidOperationException("Kode buku sudah digunakan.", ex)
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