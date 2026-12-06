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
    ''' Pembacaan riwayat transaksi (FR-09). Seluruh query bersifat read-only,
    ''' memakai parameter, dan tidak menyentuh stok maupun baris transaksi.
    ''' </summary>
    Public Class TransactionHistoryRepository

        ''' <summary>
        ''' Daftar transaksi terbaru lebih dulu. Filter opsional: kata kunci
        ''' (nomor transaksi, nama pelanggan, atau judul produk) dan rentang
        ''' tanggal inklusif; batas atas memakai hari berikutnya (eksklusif).
        ''' </summary>
        Public Overridable Function GetHistory(searchTerm As String, dateFrom As DateTime?, dateTo As DateTime?) As List(Of TransactionHistoryModel)
            Const sql As String = _
                "SELECT t.TransactionID, t.TransactionDate, c.CustomerName, t.PaymentMethod, t.TotalAmount, " &
                "       (SELECT COUNT(1) FROM dbo.TransactionDetails d WHERE d.TransactionID = t.TransactionID) AS ItemCount " &
                "FROM dbo.Transactions t " &
                "LEFT JOIN dbo.Customers c ON c.CustomerID = t.CustomerID " &
                "WHERE (@HasFrom = 0 OR t.TransactionDate >= @FromDate) " &
                "  AND (@HasTo = 0 OR t.TransactionDate < @ToExclusive) " &
                "  AND (@HasSearch = 0 " &
                "       OR c.CustomerName LIKE @Term ESCAPE '\' " &
                "       OR CONVERT(NVARCHAR(20), t.TransactionID) LIKE @Term ESCAPE '\' " &
                "       OR (N'TRX-' + RIGHT(N'000000' + CONVERT(NVARCHAR(10), t.TransactionID), 6)) LIKE @Term ESCAPE '\' " &
                "       OR EXISTS (SELECT 1 FROM dbo.TransactionDetails d2 " &
                "                  LEFT JOIN dbo.Books b ON d2.ProductType = N'Buku' AND b.BookID = d2.ProductID " &
                "                  LEFT JOIN dbo.Ebooks e ON d2.ProductType = N'Ebook' AND e.EbookID = d2.ProductID " &
                "                  WHERE d2.TransactionID = t.TransactionID " &
                "                    AND (b.Title LIKE @Term ESCAPE '\' OR e.Title LIKE @Term ESCAPE '\'))) " &
                "ORDER BY t.TransactionDate DESC, t.TransactionID DESC;"

            Dim term As String = If(searchTerm, String.Empty).Trim()
            Dim parameters As SqlParameter() = New SqlParameter() {
                New SqlParameter("@HasFrom", SqlDbType.Bit) With {.Value = If(dateFrom.HasValue, 1, 0)},
                New SqlParameter("@FromDate", SqlDbType.DateTime2) With {.Value = If(dateFrom.HasValue, dateFrom.Value.Date, Date.MinValue)},
                New SqlParameter("@HasTo", SqlDbType.Bit) With {.Value = If(dateTo.HasValue, 1, 0)},
                New SqlParameter("@ToExclusive", SqlDbType.DateTime2) With {.Value = If(dateTo.HasValue, dateTo.Value.Date.AddDays(1), Date.MinValue)},
                New SqlParameter("@HasSearch", SqlDbType.Bit) With {.Value = If(term.Length > 0, 1, 0)},
                New SqlParameter("@Term", SqlDbType.NVarChar, 220) With {.Value = "%" & CategoryRepository.EscapeLikeValue(term) & "%"}
            }

            Return MapHistory(Database.ExecuteDataTable(sql, parameters))
        End Function

        ''' <summary>Detail item satu transaksi; judul produk berasal dari data produk saat ini.</summary>
        Public Overridable Function GetDetails(transactionId As Integer) As List(Of TransactionHistoryDetailModel)
            Const sql As String = _
                "SELECT d.DetailID, d.ProductType, d.ProductID, " &
                "       CASE WHEN d.ProductType = N'Buku' THEN b.Title " &
                "            WHEN d.ProductType = N'Ebook' THEN e.Title END AS ProductTitle, " &
                "       d.Price, d.Quantity, d.Subtotal " &
                "FROM dbo.TransactionDetails d " &
                "LEFT JOIN dbo.Books b ON d.ProductType = N'Buku' AND b.BookID = d.ProductID " &
                "LEFT JOIN dbo.Ebooks e ON d.ProductType = N'Ebook' AND e.EbookID = d.ProductID " &
                "WHERE d.TransactionID = @TransactionID " &
                "ORDER BY d.DetailID;"

            Dim parameter As New SqlParameter("@TransactionID", SqlDbType.Int)
            parameter.Value = transactionId
            Return MapDetails(Database.ExecuteDataTable(sql, parameter))
        End Function

        Private Shared Function MapHistory(table As DataTable) As List(Of TransactionHistoryModel)
            Dim items As New List(Of TransactionHistoryModel)()
            For Each row As DataRow In table.Rows
                items.Add(New TransactionHistoryModel() With {
                    .TransactionID = Convert.ToInt32(row("TransactionID"), Globalization.CultureInfo.InvariantCulture),
                    .TransactionDate = Convert.ToDateTime(row("TransactionDate"), Globalization.CultureInfo.InvariantCulture),
                    .CustomerName = If(IsDBNull(row("CustomerName")), Nothing, Convert.ToString(row("CustomerName"))),
                    .PaymentMethod = EnumMap.PaymentFromDb(Convert.ToString(row("PaymentMethod"))),
                    .TotalAmount = Convert.ToDecimal(row("TotalAmount"), Globalization.CultureInfo.InvariantCulture),
                    .ItemCount = Convert.ToInt32(row("ItemCount"), Globalization.CultureInfo.InvariantCulture)
                })
            Next
            Return items
        End Function

        Private Shared Function MapDetails(table As DataTable) As List(Of TransactionHistoryDetailModel)
            Dim items As New List(Of TransactionHistoryDetailModel)()
            For Each row As DataRow In table.Rows
                items.Add(New TransactionHistoryDetailModel() With {
                    .DetailID = Convert.ToInt32(row("DetailID"), Globalization.CultureInfo.InvariantCulture),
                    .ProductType = EnumMap.ProductTypeFromDb(Convert.ToString(row("ProductType"))),
                    .ProductID = Convert.ToInt32(row("ProductID"), Globalization.CultureInfo.InvariantCulture),
                    .ProductTitle = If(IsDBNull(row("ProductTitle")), Nothing, Convert.ToString(row("ProductTitle"))),
                    .Price = Convert.ToDecimal(row("Price"), Globalization.CultureInfo.InvariantCulture),
                    .Quantity = Convert.ToInt32(row("Quantity"), Globalization.CultureInfo.InvariantCulture),
                    .Subtotal = Convert.ToDecimal(row("Subtotal"), Globalization.CultureInfo.InvariantCulture)
                })
            Next
            Return items
        End Function

    End Class

End Namespace
