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
    ''' Akses data tabel dbo.Ebooks. Path cover dan PDF disimpan relatif
    ''' terhadap root storage aplikasi (D-23).
    ''' </summary>
    Public Class EbookRepository

        Private Const SelectColumns As String = _
            "SELECT e.EbookID, e.EbookCode, e.Title, e.Author, e.CategoryID, " & _
            "       c.CategoryName, e.Price, e.CoverPath, e.PdfPath " & _
            "FROM dbo.Ebooks e LEFT JOIN dbo.Categories c ON c.CategoryID = e.CategoryID "

        Public Overridable Function GetAll() As List(Of EbookModel)
            Const sql As String = SelectColumns & "ORDER BY e.Title;"
            Return MapRows(Database.ExecuteDataTable(sql))
        End Function

        Public Overridable Function Search(term As String) As List(Of EbookModel)
            Const sql As String = SelectColumns & _
                "WHERE e.EbookCode LIKE @Term ESCAPE '\' " & _
                "   OR e.Title LIKE @Term ESCAPE '\' " & _
                "   OR ISNULL(e.Author, N'') LIKE @Term ESCAPE '\' " & _
                "   OR ISNULL(c.CategoryName, N'') LIKE @Term ESCAPE '\' " & _
                "ORDER BY e.Title;"
            Dim parameter As New SqlParameter("@Term", SqlDbType.NVarChar, 220)
            parameter.Value = "%" & CategoryRepository.EscapeLikeValue(term) & "%"
            Return MapRows(Database.ExecuteDataTable(sql, parameter))
        End Function

        Public Overridable Function GetByID(ebookId As Integer) As EbookModel
            Const sql As String = SelectColumns & "WHERE e.EbookID = @EbookID;"
            Dim parameter As New SqlParameter("@EbookID", SqlDbType.Int)
            parameter.Value = ebookId
            Dim table As DataTable = Database.ExecuteDataTable(sql, parameter)
            If table.Rows.Count = 0 Then
                Return Nothing
            End If
            Return MapRow(table.Rows(0))
        End Function

        Public Overridable Function ExistsCode(ebookCode As String, excludeEbookId As Integer) As Boolean
            Const sql As String = _
                "SELECT COUNT(1) FROM dbo.Ebooks WHERE EbookCode = @EbookCode AND EbookID <> @EbookID;"
            Dim codeParameter As New SqlParameter("@EbookCode", SqlDbType.NVarChar, 30)
            codeParameter.Value = ebookCode
            Dim idParameter As New SqlParameter("@EbookID", SqlDbType.Int)
            idParameter.Value = excludeEbookId
            Return Database.ExecuteScalarAsInt(sql, codeParameter, idParameter) > 0
        End Function

        Public Overridable Function CategoryExists(categoryId As Integer) As Boolean
            Const sql As String = "SELECT COUNT(1) FROM dbo.Categories WHERE CategoryID = @CategoryID;"
            Dim parameter As New SqlParameter("@CategoryID", SqlDbType.Int)
            parameter.Value = categoryId
            Return Database.ExecuteScalarAsInt(sql, parameter) > 0
        End Function

        Public Overridable Function Create(ebook As EbookModel) As Integer
            Const sql As String = _
                "INSERT INTO dbo.Ebooks (EbookCode, Title, Author, CategoryID, Price, CoverPath, PdfPath) " & _
                "VALUES (@EbookCode, @Title, @Author, @CategoryID, @Price, @CoverPath, @PdfPath); " & _
                "SELECT CAST(SCOPE_IDENTITY() AS INT);"
            Return Database.ExecuteScalarAsInt(sql, CreateParameters(ebook).ToArray())
        End Function

        Public Overridable Sub Update(ebook As EbookModel)
            Const sql As String = _
                "UPDATE dbo.Ebooks SET EbookCode = @EbookCode, Title = @Title, Author = @Author, " & _
                "CategoryID = @CategoryID, Price = @Price, CoverPath = @CoverPath, PdfPath = @PdfPath " & _
                "WHERE EbookID = @EbookID;"
            Dim parameters As List(Of SqlParameter) = CreateParameters(ebook)
            Dim idParameter As New SqlParameter("@EbookID", SqlDbType.Int)
            idParameter.Value = ebook.EbookID
            parameters.Add(idParameter)
            Database.ExecuteNonQuery(sql, parameters.ToArray())
        End Sub

        Public Overridable Sub Delete(ebookId As Integer)
            Const sql As String = "DELETE FROM dbo.Ebooks WHERE EbookID = @EbookID;"
            Dim parameter As New SqlParameter("@EbookID", SqlDbType.Int)
            parameter.Value = ebookId
            Database.ExecuteNonQuery(sql, parameter)
        End Sub

        ''' <summary>Jumlah baris detail transaksi yang merujuk ebook ini.</summary>
        Public Overridable Function CountTransactionDetails(ebookId As Integer) As Integer
            Const sql As String = _
                "SELECT COUNT(1) FROM dbo.TransactionDetails " & _
                "WHERE ProductType = @ProductType AND ProductID = @ProductID;"
            Dim typeParameter As New SqlParameter("@ProductType", SqlDbType.NVarChar, 20)
            typeParameter.Value = EnumMap.ProductTypeToDb(ProductType.Ebook)
            Dim idParameter As New SqlParameter("@ProductID", SqlDbType.Int)
            idParameter.Value = ebookId
            Return Database.ExecuteScalarAsInt(sql, typeParameter, idParameter)
        End Function

        ''' <summary>
        ''' Jumlah record lain (buku/ebook) yang masih memakai path cover yang sama.
        ''' </summary>
        Public Overridable Function CountCoverReferences(coverPath As String, excludeEbookId As Integer) As Integer
            Const sql As String = _
                "SELECT (SELECT COUNT(1) FROM dbo.Ebooks WHERE CoverPath = @CoverPath AND EbookID <> @EbookID) + " & _
                "       (SELECT COUNT(1) FROM dbo.Books WHERE CoverPath = @CoverPath);"
            Dim pathParameter As New SqlParameter("@CoverPath", SqlDbType.NVarChar, 520)
            pathParameter.Value = coverPath
            Dim idParameter As New SqlParameter("@EbookID", SqlDbType.Int)
            idParameter.Value = excludeEbookId
            Return Database.ExecuteScalarAsInt(sql, pathParameter, idParameter)
        End Function

        ''' <summary>Jumlah ebook lain yang masih memakai path PDF yang sama.</summary>
        Public Overridable Function CountPdfReferences(pdfPath As String, excludeEbookId As Integer) As Integer
            Const sql As String = _
                "SELECT COUNT(1) FROM dbo.Ebooks WHERE PdfPath = @PdfPath AND EbookID <> @EbookID;"
            Dim pathParameter As New SqlParameter("@PdfPath", SqlDbType.NVarChar, 520)
            pathParameter.Value = pdfPath
            Dim idParameter As New SqlParameter("@EbookID", SqlDbType.Int)
            idParameter.Value = excludeEbookId
            Return Database.ExecuteScalarAsInt(sql, pathParameter, idParameter)
        End Function

        Private Shared Function CreateParameters(ebook As EbookModel) As List(Of SqlParameter)
            Dim codeParameter As New SqlParameter("@EbookCode", SqlDbType.NVarChar, 30)
            codeParameter.Value = ebook.EbookCode
            Dim titleParameter As New SqlParameter("@Title", SqlDbType.NVarChar, 200)
            titleParameter.Value = ebook.Title
            Dim authorParameter As New SqlParameter("@Author", SqlDbType.NVarChar, 150)
            authorParameter.Value = If(ebook.Author, CObj(DBNull.Value))
            Dim categoryParameter As New SqlParameter("@CategoryID", SqlDbType.Int)
            categoryParameter.Value = If(ebook.CategoryID.HasValue, CObj(ebook.CategoryID.Value), CObj(DBNull.Value))
            Dim priceParameter As New SqlParameter("@Price", SqlDbType.Decimal)
            priceParameter.Precision = 18
            priceParameter.Scale = 2
            priceParameter.Value = ebook.Price
            Dim coverParameter As New SqlParameter("@CoverPath", SqlDbType.NVarChar, 260)
            coverParameter.Value = If(ebook.CoverPath, CObj(DBNull.Value))
            Dim pdfParameter As New SqlParameter("@PdfPath", SqlDbType.NVarChar, 260)
            pdfParameter.Value = If(ebook.PdfPath, CObj(DBNull.Value))

            Return New List(Of SqlParameter) From {
                codeParameter, titleParameter, authorParameter, categoryParameter,
                priceParameter, coverParameter, pdfParameter
            }
        End Function

        Private Shared Function MapRows(table As DataTable) As List(Of EbookModel)
            Dim items As New List(Of EbookModel)()
            For Each row As DataRow In table.Rows
                items.Add(MapRow(row))
            Next
            Return items
        End Function

        Private Shared Function MapRow(row As DataRow) As EbookModel
            Dim item As New EbookModel()
            item.EbookID = Convert.ToInt32(row("EbookID"))
            item.EbookCode = Convert.ToString(row("EbookCode"))
            item.Title = Convert.ToString(row("Title"))
            item.Author = If(row("Author") Is DBNull.Value, Nothing, Convert.ToString(row("Author")))
            item.CategoryID = If(row("CategoryID") Is DBNull.Value, Nothing, CType(Convert.ToInt32(row("CategoryID")), Integer?))
            item.CategoryName = If(row("CategoryName") Is DBNull.Value, Nothing, Convert.ToString(row("CategoryName")))
            item.Price = Convert.ToDecimal(row("Price"))
            item.CoverPath = If(row("CoverPath") Is DBNull.Value, Nothing, Convert.ToString(row("CoverPath")))
            item.PdfPath = If(row("PdfPath") Is DBNull.Value, Nothing, Convert.ToString(row("PdfPath")))
            Return item
        End Function

    End Class

End Namespace
