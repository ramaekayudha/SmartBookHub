Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports SmartBookHub.Enums

Namespace Models

    ''' <summary>Header transaksi penjualan (dbo.Transactions).</summary>
    Public Class TransactionModel
        Public Property TransactionID As Integer
        Public Property TransactionDate As DateTime
        Public Property CustomerID As Integer?
        Public Property PaymentMethod As PaymentMethod
        Public Property TotalAmount As Decimal
    End Class

    ''' <summary>Detail item transaksi (dbo.TransactionDetails).</summary>
    Public Class TransactionDetailModel
        Public Property DetailID As Integer
        Public Property TransactionID As Integer
        Public Property ProductType As ProductType
        Public Property ProductID As Integer
        Public Property Quantity As Integer
        Public Property Price As Decimal
        Public Property Subtotal As Decimal
    End Class

End Namespace
