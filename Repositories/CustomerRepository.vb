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
    ''' Akses data tabel dbo.Customers (FR-06). Semua input pengguna
    ''' diteruskan melalui SqlParameter; tidak ada penggabungan string SQL.
    ''' </summary>
    Public Class CustomerRepository

        Private Const SelectColumns As String = _
            "SELECT CustomerID, CustomerName, Phone, Email, Address FROM dbo.Customers "

        Public Overridable Function GetAll() As List(Of CustomerModel)
            Const sql As String = SelectColumns & "ORDER BY CustomerName;"
            Return MapRows(Database.ExecuteDataTable(sql))
        End Function

        Public Overridable Function Search(term As String) As List(Of CustomerModel)
            Const sql As String = SelectColumns & _
                "WHERE CustomerName LIKE @Term ESCAPE '\' " & _
                "   OR ISNULL(Phone, N'') LIKE @Term ESCAPE '\' " & _
                "   OR ISNULL(Email, N'') LIKE @Term ESCAPE '\' " & _
                "   OR ISNULL(Address, N'') LIKE @Term ESCAPE '\' " & _
                "ORDER BY CustomerName;"
            Dim parameter As New SqlParameter("@Term", SqlDbType.NVarChar, 220)
            parameter.Value = "%" & CategoryRepository.EscapeLikeValue(term) & "%"
            Return MapRows(Database.ExecuteDataTable(sql, parameter))
        End Function

        Public Overridable Function GetByID(customerId As Integer) As CustomerModel
            Const sql As String = SelectColumns & "WHERE CustomerID = @CustomerID;"
            Dim parameter As New SqlParameter("@CustomerID", SqlDbType.Int)
            parameter.Value = customerId
            Dim table As DataTable = Database.ExecuteDataTable(sql, parameter)
            If table.Rows.Count = 0 Then
                Return Nothing
            End If
            Return MapRow(table.Rows(0))
        End Function

        Public Overridable Function Create(customer As CustomerModel) As Integer
            Const sql As String = _
                "INSERT INTO dbo.Customers (CustomerName, Phone, Email, Address) " & _
                "VALUES (@CustomerName, @Phone, @Email, @Address); " & _
                "SELECT CAST(SCOPE_IDENTITY() AS INT);"
            Return Database.ExecuteScalarAsInt(sql, CreateParameters(customer).ToArray())
        End Function

        Public Overridable Sub Update(customer As CustomerModel)
            Const sql As String = _
                "UPDATE dbo.Customers SET CustomerName = @CustomerName, Phone = @Phone, " & _
                "Email = @Email, Address = @Address WHERE CustomerID = @CustomerID;"
            Dim parameters As List(Of SqlParameter) = CreateParameters(customer)
            Dim idParameter As New SqlParameter("@CustomerID", SqlDbType.Int)
            idParameter.Value = customer.CustomerID
            parameters.Add(idParameter)
            Database.ExecuteNonQuery(sql, parameters.ToArray())
        End Sub

        Public Overridable Sub Delete(customerId As Integer)
            Const sql As String = "DELETE FROM dbo.Customers WHERE CustomerID = @CustomerID;"
            Dim parameter As New SqlParameter("@CustomerID", SqlDbType.Int)
            parameter.Value = customerId
            Database.ExecuteNonQuery(sql, parameter)
        End Sub

        ''' <summary>Jumlah transaksi yang merujuk pelanggan ini.</summary>
        Public Overridable Function CountTransactions(customerId As Integer) As Integer
            Const sql As String = _
                "SELECT COUNT(1) FROM dbo.Transactions WHERE CustomerID = @CustomerID;"
            Dim parameter As New SqlParameter("@CustomerID", SqlDbType.Int)
            parameter.Value = customerId
            Return Database.ExecuteScalarAsInt(sql, parameter)
        End Function

        Private Shared Function CreateParameters(customer As CustomerModel) As List(Of SqlParameter)
            Dim nameParameter As New SqlParameter("@CustomerName", SqlDbType.NVarChar, 150)
            nameParameter.Value = customer.CustomerName
            Dim phoneParameter As New SqlParameter("@Phone", SqlDbType.NVarChar, 30)
            phoneParameter.Value = If(customer.Phone, CObj(DBNull.Value))
            Dim emailParameter As New SqlParameter("@Email", SqlDbType.NVarChar, 150)
            emailParameter.Value = If(customer.Email, CObj(DBNull.Value))
            Dim addressParameter As New SqlParameter("@Address", SqlDbType.NVarChar, 300)
            addressParameter.Value = If(customer.Address, CObj(DBNull.Value))

            Return New List(Of SqlParameter) From {
                nameParameter, phoneParameter, emailParameter, addressParameter
            }
        End Function

        Private Shared Function MapRows(table As DataTable) As List(Of CustomerModel)
            Dim items As New List(Of CustomerModel)()
            For Each row As DataRow In table.Rows
                items.Add(MapRow(row))
            Next
            Return items
        End Function

        Private Shared Function MapRow(row As DataRow) As CustomerModel
            Dim item As New CustomerModel()
            item.CustomerID = Convert.ToInt32(row("CustomerID"))
            item.CustomerName = Convert.ToString(row("CustomerName"))
            item.Phone = If(row("Phone") Is DBNull.Value, Nothing, Convert.ToString(row("Phone")))
            item.Email = If(row("Email") Is DBNull.Value, Nothing, Convert.ToString(row("Email")))
            item.Address = If(row("Address") Is DBNull.Value, Nothing, Convert.ToString(row("Address")))
            Return item
        End Function

    End Class

End Namespace
