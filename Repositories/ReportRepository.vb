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
    ''' Pembacaan transaksi untuk laporan (FR-10). Read-only, parameterized, dan
    ''' memakai nilai tersimpan; tidak menghitung ulang dari harga produk saat ini.
    ''' </summary>
    Public Class ReportRepository

        ''' <summary>
        ''' Transaksi dalam rentang [startDate, endDateExclusive), urut kronologis.
        ''' Subtotal diambil dari jumlah detail tersimpan; pajak diturunkan dari
        ''' total header (D-40/D-43) sehingga konsisten dengan riwayat transaksi.
        ''' </summary>
        Public Overridable Function GetRows(startDate As DateTime, endDateExclusive As DateTime) As List(Of ReportTransactionRow)
            Const sql As String = _
                "SELECT t.TransactionID, t.TransactionDate, c.CustomerName, t.PaymentMethod, t.TotalAmount, " &
                "       (SELECT COUNT(1) FROM dbo.TransactionDetails d WHERE d.TransactionID = t.TransactionID) AS ItemCount, " &
                "       ISNULL((SELECT SUM(d.Subtotal) FROM dbo.TransactionDetails d " &
                "               WHERE d.TransactionID = t.TransactionID), 0) AS DetailSubtotal " &
                "FROM dbo.Transactions t " &
                "LEFT JOIN dbo.Customers c ON c.CustomerID = t.CustomerID " &
                "WHERE t.TransactionDate >= @StartDate AND t.TransactionDate < @EndExclusive " &
                "ORDER BY t.TransactionDate ASC, t.TransactionID ASC;"

            Dim parameters As SqlParameter() = New SqlParameter() {
                New SqlParameter("@StartDate", SqlDbType.DateTime2) With {.Value = startDate},
                New SqlParameter("@EndExclusive", SqlDbType.DateTime2) With {.Value = endDateExclusive}
            }

            Return MapRows(Database.ExecuteDataTable(sql, parameters))
        End Function

        Private Shared Function MapRows(table As DataTable) As List(Of ReportTransactionRow)
            Dim items As New List(Of ReportTransactionRow)()
            For Each row As DataRow In table.Rows
                Dim total As Decimal = Convert.ToDecimal(row("TotalAmount"), Globalization.CultureInfo.InvariantCulture)
                Dim subtotal As Decimal = Convert.ToDecimal(row("DetailSubtotal"), Globalization.CultureInfo.InvariantCulture)
                items.Add(New ReportTransactionRow() With {
                    .TransactionID = Convert.ToInt32(row("TransactionID"), Globalization.CultureInfo.InvariantCulture),
                    .TransactionDate = Convert.ToDateTime(row("TransactionDate"), Globalization.CultureInfo.InvariantCulture),
                    .CustomerName = If(IsDBNull(row("CustomerName")), Nothing, Convert.ToString(row("CustomerName"))),
                    .PaymentMethod = EnumMap.PaymentFromDb(Convert.ToString(row("PaymentMethod"))),
                    .ItemCount = Convert.ToInt32(row("ItemCount"), Globalization.CultureInfo.InvariantCulture),
                    .Subtotal = subtotal,
                    .Tax = total - subtotal,
                    .TotalAmount = total
                })
            Next
            Return items
        End Function

    End Class

End Namespace
