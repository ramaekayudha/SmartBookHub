Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports SmartBookHub.Enums

Namespace Models

    ''' <summary>
    ''' Satu baris keranjang belanja (FR-07). Tidak disimpan langsung; nilai
    ''' harga dan stok divalidasi ulang terhadap database saat checkout.
    ''' </summary>
    Public Class CartItemModel
        Public Property ProductType As ProductType
        Public Property ProductID As Integer
        Public Property ProductCode As String
        Public Property Title As String
        Public Property UnitPrice As Decimal
        Public Property Quantity As Integer
        ''' <summary>Stok buku saat dimuat; Nothing untuk ebook (tanpa stok).</summary>
        Public Property AvailableStock As Integer?
    End Class

End Namespace
