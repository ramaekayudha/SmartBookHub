Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports SmartBookHub.Data
Imports SmartBookHub.Enums
Imports SmartBookHub.Models

Namespace Repositories

    ''' <summary>
    ''' Akses data tabel dbo.Books (buku fisik). Path cover disimpan relatif
    ''' terhadap root storage aplikasi.
    ''' </summary>
    Public Class BookRepository

        Private Const SelectColumns As String = _
            "SELECT b.BookID, b.BookCode, b.Title, b.Author, b.ISBN, b.CategoryID, " & _
            "       c.CategoryName, b.Price, b.Stock, b.CoverPath, b.ProductType " & _
            "FROM dbo.Books b LEFT JOIN dbo.Categories c ON c.CategoryID = b.CategoryID "

        Public Overridable Function GetAll() As List(Of BookModel)
            Const sql As String = SelectColumns & "ORDER BY b.Title;"
            Return MapRows(Database.ExecuteDataTable(sql))
        End Function

        Public Overridable Function Search(term As String) As List(Of BookModel)
            Const sql As String = SelectColumns & _
                "WHERE b.BookCode LIKE @Term ESCAPE '\' " & _
                "   OR b.Title LIKE @Term ESCAPE '\' " & _
                "   OR ISNULL(b.Author, N'') LIKE @Term ESCAPE '\' " & _
                "   OR ISNULL(b.ISBN, N'') LIKE @Term ESCAPE '\' " & _
                "   OR ISNULL(c.CategoryName, N'') LIKE @Term ESCAPE '\' " & _
                "ORDER BY b.Title;"
            Dim parameter As New SqlParameter("@Term", SqlDbType.NVarChar, 220)
            parameter.Value = "%" & CategoryRepository.EscapeLikeValue(term) & "%"
            Return MapRows(Database.ExecuteDataTable(sql, parameter))
        End Function

        Public Overridable Function GetByID(bookId As Integer) As BookModel
            Const sql As String = SelectColumns & "WHERE b.BookID = @BookID;"
            Dim parameter As New SqlParameter("@BookID", SqlDbType.Int)
            parameter.Value = bookId
            Dim table As DataTable = Database.ExecuteDataTable(sql, parameter)
            If table.Rows.Count = 0 Then
                Return Nothing
            End If
            Return MapRow(table.Rows(0))
        End Function

        Public Overridable Function ExistsCode(bookCode As String, excludeBookId As Integer) As Boolean
            Const sql As String = _
                "SELECT COUNT(1) FROM dbo.Books WHERE BookCode = @BookCode AND BookID <> @BookID;"
            Dim codeParameter As New SqlParameter("@BookCode", SqlDbType.NVarChar, 30)
            codeParameter.Value = bookCode
            Dim idParameter As New SqlParameter("@BookID", SqlDbType.Int)
            idParameter.Value = excludeBookId
            Return Database.ExecuteScalarAsInt(sql, codeParameter, idParameter) > 0
        End Function

        Public Overridable Function CategoryExists(categoryId As Integer) As Boolean
            Const sql As String = "SELECT COUNT(1) FROM dbo.Categories WHERE CategoryID = @CategoryID;"
            Dim parameter As New SqlParameter("@CategoryID", SqlDbType.Int)
            parameter.Value = categoryId
            Return Database.ExecuteScalarAsInt(sql, parameter) > 0
        End Function

        Public Overridable Function Create(book As BookModel) As Integer
            Const sql As String = _
                "INSERT INTO dbo.Books (BookCode, Title, Author, ISBN, CategoryID, Price, Stock, CoverPath, ProductType) " & _
                "VALUES (@BookCode, @Title, @Author, @ISBN, @CategoryID, @Price, @Stock, @CoverPath, @ProductType); " & _
                "SELECT CAST(SCOPE_IDENTITY() AS INT);"
            Return Database.ExecuteScalarAsInt(sql, CreateParameters(book).ToArray())
        End Function

        Public Overridable Sub Update(book As BookModel)
            Const sql As String = _
                "UPDATE dbo.Books SET BookCode = @BookCode, Title = @Title, Author = @Author, " & _
                "ISBN = @ISBN, CategoryID = @CategoryID, Price = @Price, Stock = @Stock, " & _
                "CoverPath = @CoverPath, ProductType = @ProductType WHERE BookID = @BookID;"
            Dim parameters As List(Of SqlParameter) = CreateParameters(book)
            Dim idParameter As New SqlParameter("@BookID", SqlDbType.Int)
            idParameter.Value = book.BookID
            parameters.Add(idParameter)
            Database.ExecuteNonQuery(sql, parameters.ToArray())
        End Sub

        Public Overridable Sub Delete(bookId As Integer)
            Const sql As String = "DELETE FROM dbo.Books WHERE BookID = @BookID;"
            Dim parameter As New SqlParameter("@BookID", SqlDbType.Int)
            parameter.Value = bookId
            Database.ExecuteNonQuery(sql, parameter)
        End Sub

        ''' <summary>Jumlah baris detail transaksi yang merujuk buku ini.</summary>
        Public Overridable Function CountTransactionDetails(bookId As Integer) As Integer
            Const sql As String = _
                "SELECT COUNT(1) FROM dbo.TransactionDetails " & _
                "WHERE ProductType = @ProductType AND ProductID = @ProductID;"
            Dim typeParameter As New SqlParameter("@ProductType", SqlDbType.NVarChar, 20)
            typeParameter.Value = EnumMap.ProductTypeToDb(ProductType.Buku)
            Dim idParameter As New SqlParameter("@ProductID", SqlDbType.Int)
            idParameter.Value = bookId
            Return Database.ExecuteScalarAsInt(sql, typeParameter, idParameter)
        End Function

        ''' <summary>
        ''' Jumlah record lain (buku/ebook) yang masih memakai path cover yang sama.
        ''' </summary>
        Public Overridable Function CountCoverReferences(coverPath As String, excludeBookId As Integer) As Integer
            Const sql As String = _
                "SELECT (SELECT COUNT(1) FROM dbo.Books WHERE CoverPath = @CoverPath AND BookID <> @BookID) + " & _
                "       (SELECT COUNT(1) FROM dbo.Ebooks WHERE CoverPath = @CoverPath);"
            Dim pathParameter As New SqlParameter("@CoverPath", SqlDbType.NVarChar, 520)
            pathParameter.Value = coverPath
            Dim idParameter As New SqlParameter("@BookID", SqlDbType.Int)
            idParameter.Value = excludeBookId
            Return Database.ExecuteScalarAsInt(sql, pathParameter, idParameter)
        End Function

        Private Shared Function CreateParameters(book As BookModel) As List(Of SqlParameter)
            Dim codeParameter As New SqlParameter("@BookCode", SqlDbType.NVarChar, 30)
            codeParameter.Value = book.BookCode
            Dim titleParameter As New SqlParameter("@Title", SqlDbType.NVarChar, 200)
            titleParameter.Value = book.Title
            Dim authorParameter As New SqlParameter("@Author", SqlDbType.NVarChar, 150)
            authorParameter.Value = If(book.Author, CObj(DBNull.Value))
            Dim isbnParameter As New SqlParameter("@ISBN", SqlDbType.NVarChar, 30)
            isbnParameter.Value = If(book.ISBN, CObj(DBNull.Value))
            Dim categoryParameter As New SqlParameter("@CategoryID", SqlDbType.Int)
            categoryParameter.Value = If(book.CategoryID.HasValue, CObj(book.CategoryID.Value), CObj(DBNull.Value))
            Dim priceParameter As New SqlParameter("@Price", SqlDbType.Decimal)
            priceParameter.Precision = 18
            priceParameter.Scale = 2
            priceParameter.Value = book.Price
            Dim stockParameter As New SqlParameter("@Stock", SqlDbType.Int)
            stockParameter.Value = book.Stock
            Dim coverParameter As New SqlParameter("@CoverPath", SqlDbType.NVarChar, 260)
            coverParameter.Value = If(book.CoverPath, CObj(DBNull.Value))
            Dim typeParameter As New SqlParameter("@ProductType", SqlDbType.NVarChar, 20)
            typeParameter.Value = EnumMap.ProductTypeToDb(book.ProductType)

            Return New List(Of SqlParameter) From {
                codeParameter, titleParameter, authorParameter, isbnParameter, categoryParameter,
                priceParameter, stockParameter, coverParameter, typeParameter
            }
        End Function

        Private Shared Function MapRows(table As DataTable) As List(Of BookModel)
            Dim items As New List(Of BookModel)()
            For Each row As DataRow In table.Rows
                items.Add(MapRow(row))
            Next
            Return items
        End Function

        Private Shared Function MapRow(row As DataRow) As BookModel
            Dim item As New BookModel()
            item.BookID = Convert.ToInt32(row("BookID"))
            item.BookCode = Convert.ToString(row("BookCode"))
            item.Title = Convert.ToString(row("Title"))
            item.Author = If(row("Author") Is DBNull.Value, Nothing, Convert.ToString(row("Author")))
            item.ISBN = If(row("ISBN") Is DBNull.Value, Nothing, Convert.ToString(row("ISBN")))
            item.CategoryID = If(row("CategoryID") Is DBNull.Value, Nothing, CType(Convert.ToInt32(row("CategoryID")), Integer?))
            item.CategoryName = If(row("CategoryName") Is DBNull.Value, Nothing, Convert.ToString(row("CategoryName")))
            item.Price = Convert.ToDecimal(row("Price"))
            item.Stock = Convert.ToInt32(row("Stock"))
            item.CoverPath = If(row("CoverPath") Is DBNull.Value, Nothing, Convert.ToString(row("CoverPath")))
            item.ProductType = EnumMap.ProductTypeFromDb(Convert.ToString(row("ProductType")))
            Return item
        End Function

    End Class

End Namespace