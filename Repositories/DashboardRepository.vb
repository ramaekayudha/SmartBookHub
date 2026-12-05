Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Data
Imports SmartBookHub.Data
Imports SmartBookHub.Models

Namespace Repositories

    ''' <summary>
    ''' Query ringkasan dashboard. Semua angka dihitung dari data persisten,
    ''' bukan dari counter sementara atau angka statis.
    ''' </summary>
    Public Class DashboardRepository

        Public Function GetStats() As DashboardStats
            Const sql As String = _
                "SELECT " & _
                " (SELECT COUNT(1) FROM dbo.Books) AS TotalBooks, " & _
                " (SELECT COUNT(1) FROM dbo.Ebooks) AS TotalEbooks, " & _
                " (SELECT COUNT(1) FROM dbo.Categories) AS TotalCategories, " & _
                " (SELECT COUNT(1) FROM dbo.Customers) AS TotalCustomers, " & _
                " (SELECT COUNT(1) FROM dbo.Transactions) AS TotalTransactions, " & _
                " (SELECT ISNULL(SUM(TotalAmount), 0) FROM dbo.Transactions " & _
                "    WHERE TransactionDate >= DATEFROMPARTS(YEAR(SYSDATETIME()), MONTH(SYSDATETIME()), 1) " & _
                "      AND TransactionDate < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(SYSDATETIME()), MONTH(SYSDATETIME()), 1))) AS MonthlyRevenue"

            Dim table As DataTable = Database.ExecuteDataTable(sql)
            Dim stats As New DashboardStats()
            If table.Rows.Count > 0 Then
                Dim row As DataRow = table.Rows(0)
                stats.TotalBooks = Convert.ToInt32(row("TotalBooks"))
                stats.TotalEbooks = Convert.ToInt32(row("TotalEbooks"))
                stats.TotalCategories = Convert.ToInt32(row("TotalCategories"))
                stats.TotalCustomers = Convert.ToInt32(row("TotalCustomers"))
                stats.TotalTransactions = Convert.ToInt32(row("TotalTransactions"))
                stats.MonthlyRevenue = Convert.ToDecimal(row("MonthlyRevenue"))
            End If
            Return stats
        End Function

    End Class

End Namespace
