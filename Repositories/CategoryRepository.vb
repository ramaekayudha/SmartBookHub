Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports SmartBookHub.Data
Imports SmartBookHub.Models

Namespace Repositories

    ''' <summary>
    ''' Akses data tabel dbo.Categories. Semua input pengguna diteruskan
    ''' melalui SqlParameter; tidak ada penggabungan string SQL.
    ''' </summary>
    Public Class CategoryRepository

        Public Overridable Function GetAll() As List(Of CategoryModel)
            Const sql As String = _
                "SELECT CategoryID, CategoryName FROM dbo.Categories ORDER BY CategoryName;"
            Return MapRows(Database.ExecuteDataTable(sql))
        End Function

        Public Overridable Function Search(term As String) As List(Of CategoryModel)
            Const sql As String = _
                "SELECT CategoryID, CategoryName FROM dbo.Categories " & _
                "WHERE CategoryName LIKE @Term ESCAPE '\' ORDER BY CategoryName;"
            Dim pattern As String = "%" & EscapeLikeValue(term) & "%"
            Dim parameter As New SqlParameter("@Term", SqlDbType.NVarChar, 220)
            parameter.Value = pattern
            Return MapRows(Database.ExecuteDataTable(sql, parameter))
        End Function

        Public Overridable Function GetByID(categoryId As Integer) As CategoryModel
            Const sql As String = _
                "SELECT CategoryID, CategoryName FROM dbo.Categories WHERE CategoryID = @CategoryID;"
            Dim parameter As New SqlParameter("@CategoryID", SqlDbType.Int)
            parameter.Value = categoryId
            Dim table As DataTable = Database.ExecuteDataTable(sql, parameter)
            If table.Rows.Count = 0 Then
                Return Nothing
            End If
            Return MapRow(table.Rows(0))
        End Function

        Public Overridable Function Create(categoryName As String) As Integer
            Const sql As String = _
                "INSERT INTO dbo.Categories (CategoryName) VALUES (@CategoryName); " & _
                "SELECT CAST(SCOPE_IDENTITY() AS INT);"
            Dim parameter As New SqlParameter("@CategoryName", SqlDbType.NVarChar, 100)
            parameter.Value = categoryName
            Return Database.ExecuteScalarAsInt(sql, parameter)
        End Function

        Public Overridable Sub Update(categoryId As Integer, categoryName As String)
            Const sql As String = _
                "UPDATE dbo.Categories SET CategoryName = @CategoryName WHERE CategoryID = @CategoryID;"
            Dim nameParameter As New SqlParameter("@CategoryName", SqlDbType.NVarChar, 100)
            nameParameter.Value = categoryName
            Dim idParameter As New SqlParameter("@CategoryID", SqlDbType.Int)
            idParameter.Value = categoryId
            Database.ExecuteNonQuery(sql, nameParameter, idParameter)
        End Sub

        Public Overridable Sub Delete(categoryId As Integer)
            Const sql As String = "DELETE FROM dbo.Categories WHERE CategoryID = @CategoryID;"
            Dim parameter As New SqlParameter("@CategoryID", SqlDbType.Int)
            parameter.Value = categoryId
            Database.ExecuteNonQuery(sql, parameter)
        End Sub

        Public Overridable Function CountBooks(categoryId As Integer) As Integer
            Const sql As String = "SELECT COUNT(1) FROM dbo.Books WHERE CategoryID = @CategoryID;"
            Dim parameter As New SqlParameter("@CategoryID", SqlDbType.Int)
            parameter.Value = categoryId
            Return Database.ExecuteScalarAsInt(sql, parameter)
        End Function

        Public Overridable Function CountEbooks(categoryId As Integer) As Integer
            Const sql As String = "SELECT COUNT(1) FROM dbo.Ebooks WHERE CategoryID = @CategoryID;"
            Dim parameter As New SqlParameter("@CategoryID", SqlDbType.Int)
            parameter.Value = categoryId
            Return Database.ExecuteScalarAsInt(sql, parameter)
        End Function

        Private Shared Function MapRows(table As DataTable) As List(Of CategoryModel)
            Dim items As New List(Of CategoryModel)()
            For Each row As DataRow In table.Rows
                items.Add(MapRow(row))
            Next
            Return items
        End Function

        Private Shared Function MapRow(row As DataRow) As CategoryModel
            Dim item As New CategoryModel()
            item.CategoryID = Convert.ToInt32(row("CategoryID"))
            item.CategoryName = Convert.ToString(row("CategoryName"))
            Return item
        End Function

        ''' <summary>Melindungi karakter wildcard LIKE agar dicari secara literal.</summary>
        Friend Shared Function EscapeLikeValue(value As String) As String
            If value Is Nothing Then
                Return String.Empty
            End If
            Return value.Replace("\", "\\").Replace("%", "\%").Replace("_", "\_").Replace("[", "\[")
        End Function

    End Class

End Namespace