Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports SmartBookHub.Enums

Namespace Models

    ''' <summary>Jenis laporan penjualan sesuai FR-10.</summary>
    Public Enum ReportKind
        Harian = 1
        Bulanan = 2
        Tahunan = 3
    End Enum

    ''' <summary>
    ''' Periode laporan: batas awal inklusif dan batas akhir eksklusif. Batas
    ''' akhir memakai awal periode berikutnya agar seluruh hari terakhir ikut.
    ''' </summary>
    Public Class ReportPeriod
        Public Property Kind As ReportKind
        Public Property StartDate As DateTime
        ''' <summary>Batas eksklusif (awal hari/bulan/tahun berikutnya).</summary>
        Public Property EndDateExclusive As DateTime
        ''' <summary>Label siap tampil, contoh "Harian — 15 Mar 2026".</summary>
        Public Property Label As String
    End Class

    ''' <summary>
    ''' Satu transaksi dalam laporan. Subtotal tidak termasuk PPN, pajak
    ''' diturunkan (TotalAmount - subtotal detail), total sudah termasuk PPN.
    ''' </summary>
    Public Class ReportTransactionRow
        Public Property TransactionID As Integer
        Public Property TransactionDate As DateTime
        Public Property CustomerName As String
        Public Property PaymentMethod As PaymentMethod
        Public Property ItemCount As Integer
        Public Property Subtotal As Decimal
        Public Property Tax As Decimal
        Public Property TotalAmount As Decimal
    End Class

    ''' <summary>Hasil laporan satu periode beserta agregat untuk tampilan dan cetak.</summary>
    Public Class ReportSummary
        Public Property Period As ReportPeriod
        Public Property Rows As List(Of ReportTransactionRow) = New List(Of ReportTransactionRow)()
        Public Property TransactionCount As Integer
        Public Property TotalSubtotal As Decimal
        Public Property TotalTax As Decimal
        Public Property GrandTotal As Decimal
    End Class

End Namespace
