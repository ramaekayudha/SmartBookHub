Option Strict On
Option Explicit On
Option Infer On

Imports System

Namespace Models

    ''' <summary>
    ''' Hasil perhitungan keranjang: subtotal sebelum pajak, PPN dibulatkan ke
    ''' rupiah penuh, dan total yang disimpan sebagai Transactions.TotalAmount.
    ''' </summary>
    Public Class CartTotalsModel
        Public Property Subtotal As Decimal
        Public Property Tax As Decimal
        Public Property Total As Decimal
    End Class

End Namespace
