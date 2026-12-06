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

Namespace Services

    ''' <summary>
    ''' Aturan bisnis kategori. Otorisasi diperiksa di service, bukan hanya UI.
    ''' Nama kategori tidak unik karena schema tidak menetapkan unique index.
    ''' </summary>
    Public Class CategoryService

        Public Const MaxNameLength As Integer = 100

        Private ReadOnly _repository As CategoryRepository

        Public Sub New()
            Me.New(New CategoryRepository())
        End Sub

        Public Sub New(repository As CategoryRepository)
            If repository Is Nothing Then
                Throw New ArgumentNullException("repository")
            End If
            _repository = repository
        End Sub

        Public Function GetCategories(searchTerm As String) As List(Of CategoryModel)
            EnsureAdministrator()
            Dim term As String = If(searchTerm, String.Empty).Trim()
            If term.Length = 0 Then
                Return _repository.GetAll()
            End If
            Return _repository.Search(term)
        End Function

        Public Function GetCategory(categoryId As Integer) As CategoryModel
            EnsureAdministrator()
            If categoryId <= 0 Then
                Return Nothing
            End If
            Return _repository.GetByID(categoryId)
        End Function

        Public Function Create(categoryName As String) As CategoryModel
            EnsureAdministrator()
            Dim cleanName As String = ValidateName(categoryName)
            Dim newId As Integer = _repository.Create(cleanName)
            Return New CategoryModel() With {.CategoryID = newId, .CategoryName = cleanName}
        End Function

        Public Sub Update(categoryId As Integer, categoryName As String)
            EnsureAdministrator()
            If categoryId <= 0 Then
                Throw New ArgumentException("Kategori yang akan diubah tidak valid.", "categoryId")
            End If
            Dim cleanName As String = ValidateName(categoryName)
            _repository.Update(categoryId, cleanName)
        End Sub

        Public Sub Delete(categoryId As Integer)
            EnsureAdministrator()
            If categoryId <= 0 Then
                Throw New ArgumentException("Kategori yang akan dihapus tidak valid.", "categoryId")
            End If

            Dim bookCount As Integer = _repository.CountBooks(categoryId)
            If bookCount > 0 Then
                Throw New InvalidOperationException(
                    "Kategori tidak dapat dihapus karena masih digunakan oleh " & bookCount & " buku.")
            End If

            Dim ebookCount As Integer = _repository.CountEbooks(categoryId)
            If ebookCount > 0 Then
                Throw New InvalidOperationException(
                    "Kategori tidak dapat dihapus karena masih digunakan oleh " & ebookCount & " ebook.")
            End If

            Try
                _repository.Delete(categoryId)
            Catch ex As SqlException When ex.Number = 547
                Throw New InvalidOperationException(
                    "Kategori tidak dapat dihapus karena masih direferensikan data lain.", ex)
            End Try
        End Sub

        Private Shared Sub EnsureAdministrator()
            If Not SessionContext.HasRole(UserRole.Administrator) Then
                Throw New UnauthorizedAccessException("Modul kategori hanya dapat diakses Administrator.")
            End If
        End Sub

        Private Shared Function ValidateName(categoryName As String) As String
            Dim clean As String = If(categoryName, String.Empty).Trim()
            If clean.Length = 0 Then
                Throw New ArgumentException("Nama kategori wajib diisi.")
            End If
            If clean.Length > MaxNameLength Then
                Throw New ArgumentException("Nama kategori maksimal " & MaxNameLength & " karakter.")
            End If
            Return clean
        End Function

    End Class

End Namespace