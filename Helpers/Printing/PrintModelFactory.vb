Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports SmartBookHub.Enums
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models

Namespace Helpers.Printing

    ''' <summary>
    ''' Menyusun model cetak dari data yang sama dengan yang tampil di layar,
    ''' sehingga pratinjau dan kertas tidak pernah berbeda dari tabel UI.
    ''' </summary>
    Public NotInheritable Class PrintModelFactory

        Private Sub New()
        End Sub

        Public Shared Function CreateReport(summary As ReportSummary, printedAt As DateTime) As PrintDocumentModel
            If summary Is Nothing Then
                Throw New ArgumentNullException("summary")
            End If

            Dim model As New PrintDocumentModel()
            model.Title = ReportTitle(summary.Period.Kind)
            model.InfoLines.Add("Periode: " & summary.Period.Label)
            model.InfoLines.Add("Dicetak: " & Formatter.Tanggal(printedAt))
            model.TableHeaders = New String() {"No", "Tanggal", "No. Transaksi", "Pelanggan", "Metode", "Item", "Subtotal", "PPN", "Total"}
            model.ColumnWeights = New Single() {4.0F, 15.0F, 12.0F, 17.0F, 9.0F, 5.0F, 13.0F, 11.0F, 14.0F}
            model.ColumnAlignments = New StringAlignment() {
                StringAlignment.Near, StringAlignment.Near, StringAlignment.Near,
                StringAlignment.Near, StringAlignment.Near, StringAlignment.Far,
                StringAlignment.Far, StringAlignment.Far, StringAlignment.Far}
            model.EmptyText = "Tidak ada transaksi pada periode ini."

            Dim number As Integer = 0
            For Each row As ReportTransactionRow In summary.Rows
                number += 1
                model.Rows.Add(New String() {
                    number.ToString(),
                    Formatter.Tanggal(row.TransactionDate),
                    FormatTransactionNumber(row.TransactionID),
                    Formatter.Pelanggan(row.CustomerName),
                    EnumMap.PaymentToDb(row.PaymentMethod),
                    row.ItemCount.ToString(),
                    Formatter.Rupiah(row.Subtotal),
                    Formatter.Rupiah(row.Tax),
                    Formatter.Rupiah(row.TotalAmount)})
            Next

            model.SummaryLines.Add("Jumlah transaksi: " & summary.TransactionCount.ToString())
            model.SummaryLines.Add("Total subtotal: " & Formatter.Rupiah(summary.TotalSubtotal))
            model.SummaryLines.Add("Total PPN: " & Formatter.Rupiah(summary.TotalTax))
            model.SummaryLines.Add("Grand total: " & Formatter.Rupiah(summary.GrandTotal))
            Return model
        End Function

        Public Shared Function CreateHistoryList(rows As List(Of TransactionHistoryModel), filterDescription As String, printedAt As DateTime) As PrintDocumentModel
            If rows Is Nothing Then
                Throw New ArgumentNullException("rows")
            End If

            Dim model As New PrintDocumentModel()
            model.Title = "Riwayat Transaksi"
            model.InfoLines.Add("Filter: " & If(String.IsNullOrWhiteSpace(filterDescription), "Semua transaksi tersimpan", filterDescription))
            model.InfoLines.Add("Dicetak: " & Formatter.Tanggal(printedAt))
            model.TableHeaders = New String() {"No", "Tanggal", "No. Transaksi", "Pelanggan", "Metode", "Item", "Total"}
            model.ColumnWeights = New Single() {4.0F, 16.0F, 14.0F, 22.0F, 12.0F, 6.0F, 16.0F}
            model.ColumnAlignments = New StringAlignment() {
                StringAlignment.Near, StringAlignment.Near, StringAlignment.Near,
                StringAlignment.Near, StringAlignment.Near, StringAlignment.Far, StringAlignment.Far}
            model.EmptyText = "Tidak ada transaksi yang cocok dengan filter."

            Dim number As Integer = 0
            Dim total As Decimal = 0D
            For Each row As TransactionHistoryModel In rows
                number += 1
                total += row.TotalAmount
                model.Rows.Add(New String() {
                    number.ToString(),
                    Formatter.Tanggal(row.TransactionDate),
                    FormatTransactionNumber(row.TransactionID),
                    Formatter.Pelanggan(row.CustomerName),
                    EnumMap.PaymentToDb(row.PaymentMethod),
                    row.ItemCount.ToString(),
                    Formatter.Rupiah(row.TotalAmount)})
            Next

            model.SummaryLines.Add("Jumlah transaksi: " & rows.Count.ToString())
            model.SummaryLines.Add("Total: " & Formatter.Rupiah(total))
            Return model
        End Function

        Public Shared Function CreateTransactionDetail(transaction As TransactionHistoryModel,
                                                       details As List(Of TransactionHistoryDetailModel),
                                                       totals As CartTotalsModel,
                                                       printedAt As DateTime) As PrintDocumentModel
            If transaction Is Nothing Then
                Throw New ArgumentNullException("transaction")
            End If
            If details Is Nothing Then
                Throw New ArgumentNullException("details")
            End If
            If totals Is Nothing Then
                Throw New ArgumentNullException("totals")
            End If

            Dim model As New PrintDocumentModel()
            model.Title = "Detail Transaksi"
            model.InfoLines.Add("No. Transaksi: " & FormatTransactionNumber(transaction.TransactionID))
            model.InfoLines.Add("Tanggal: " & Formatter.Tanggal(transaction.TransactionDate))
            model.InfoLines.Add("Pelanggan: " & Formatter.Pelanggan(transaction.CustomerName))
            model.InfoLines.Add("Metode: " & EnumMap.PaymentToDb(transaction.PaymentMethod))
            model.InfoLines.Add("Dicetak: " & Formatter.Tanggal(printedAt))
            model.TableHeaders = New String() {"No", "Tipe", "Produk", "Harga", "Qty", "Subtotal"}
            model.ColumnWeights = New Single() {4.0F, 8.0F, 40.0F, 15.0F, 6.0F, 17.0F}
            model.ColumnAlignments = New StringAlignment() {
                StringAlignment.Near, StringAlignment.Near, StringAlignment.Near,
                StringAlignment.Far, StringAlignment.Far, StringAlignment.Far}
            model.EmptyText = "Tidak ada item pada transaksi ini."

            Dim number As Integer = 0
            For Each detail As TransactionHistoryDetailModel In details
                number += 1
                model.Rows.Add(New String() {
                    number.ToString(),
                    EnumMap.ProductTypeToDb(detail.ProductType),
                    Formatter.Produk(detail.ProductTitle, detail.ProductID),
                    Formatter.Rupiah(detail.Price),
                    detail.Quantity.ToString(),
                    Formatter.Rupiah(detail.Subtotal)})
            Next

            model.SummaryLines.Add("Subtotal: " & Formatter.Rupiah(totals.Subtotal))
            model.SummaryLines.Add("PPN: " & Formatter.Rupiah(totals.Tax))
            model.SummaryLines.Add("Total: " & Formatter.Rupiah(totals.Total))
            Return model
        End Function

        Public Shared Function FormatTransactionNumber(transactionId As Integer) As String
            Return "TRX-" & transactionId.ToString("D6")
        End Function

        Private Shared Function ReportTitle(kind As ReportKind) As String
            Select Case kind
                Case ReportKind.Harian
                    Return "Laporan Penjualan Harian"
                Case ReportKind.Bulanan
                    Return "Laporan Penjualan Bulanan"
                Case ReportKind.Tahunan
                    Return "Laporan Penjualan Tahunan"
                Case Else
                    Return "Laporan Penjualan"
            End Select
        End Function

    End Class

End Namespace
