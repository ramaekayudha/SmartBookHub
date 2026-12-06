Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports SmartBookHub.Enums

Namespace Models

    ''' <summary>
    ''' Satu baris daftar riwayat transaksi (header + nama pelanggan opsional).
    ''' Read-only: dipakai halaman FR-09 tanpa mengubah data tersimpan.
    ''' </summary>
    Public Class TransactionHistoryModel
        Public Property TransactionID As Integer
        Public Property TransactionDate As DateTime
        ''' <summary>Nama pelanggan; Nothing berarti transaksi umum tanpa pelanggan.</summary>
        Public Property CustomerName As String
        Public Property PaymentMethod As PaymentMethod
        Public Property TotalAmount As Decimal
        Public Property ItemCount As Integer
    End Class

    ''' <summary>
    ''' Satu baris detail transaksi beserta judul produk saat ini. Judul dapat
    ''' Nothing bila produknya sudah dihapus; data transaksi tetap ditampilkan.
    ''' </summary>
    Public Class TransactionHistoryDetailModel
        Public Property DetailID As Integer
        Public Property ProductType As ProductType
        Public Property ProductID As Integer
        Public Property ProductTitle As String
        Public Property Price As Decimal
        Public Property Quantity As Integer
        Public Property Subtotal As Decimal
    End Class

End Namespace
