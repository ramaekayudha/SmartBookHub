Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Globalization

Namespace Helpers

    ''' <summary>Formatter format mata uang Rupiah dan tanggal yang konsisten.</summary>
    Public NotInheritable Class Formatter

        Private Sub New()
        End Sub

        Public Shared Function Rupiah(amount As Decimal) As String
            Return "Rp " & amount.ToString("N0", CultureInfo.GetCultureInfo("id-ID"))
        End Function

        Public Shared Function Tanggal(value As DateTime) As String
            Return value.ToString("dd MMM yyyy HH:mm", CultureInfo.GetCultureInfo("id-ID"))
        End Function

        Public Shared Function TanggalSaja(value As DateTime) As String
            Return value.ToString("dd MMM yyyy", CultureInfo.GetCultureInfo("id-ID"))
        End Function

        ''' <summary>Nama pelanggan tampilan; transaksi tanpa pelanggan diberi label umum.</summary>
        Public Shared Function Pelanggan(name As String) As String
            If String.IsNullOrWhiteSpace(name) Then
                Return "Tanpa pelanggan (Umum)"
            End If
            Return name
        End Function

        ''' <summary>Judul produk; produk yang sudah dihapus tetap diberi label jelas.</summary>
        Public Shared Function Produk(title As String, productId As Integer) As String
            If String.IsNullOrWhiteSpace(title) Then
                Return "Produk tidak tersedia (ID " & productId.ToString(CultureInfo.InvariantCulture) & ")"
            End If
            Return title
        End Function

    End Class

End Namespace
