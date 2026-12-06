Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports SmartBookHub.Models
Imports SmartBookHub.Services

Namespace Helpers

    ''' <summary>
    ''' Pesan dan pemisahan langkah setelah checkout berhasil. Commit transaksi
    ''' tidak boleh dilaporkan gagal hanya karena pemuatan ulang daftar produk
    ''' gagal (BUG-01). Kegagalan refresh disimulasikan lewat environment
    ''' variable khusus pengujian, bukan dengan merusak koneksi database.
    ''' </summary>
    Public NotInheritable Class CheckoutCompletion

        Public Const RefreshFailureEnvironmentVariable As String = "SMARTBOOKHUB_TEST_FAIL_CHECKOUT_REFRESH"

        Public Const RefreshFailureMessage As String =
            "Transaksi berhasil disimpan, tetapi daftar produk gagal dimuat ulang. " &
            "Silakan muat ulang data."

        Private Sub New()
        End Sub

        Public Shared Function IsRefreshFailureInjected() As Boolean
            Return String.Equals(
                Environment.GetEnvironmentVariable(RefreshFailureEnvironmentVariable),
                "1",
                StringComparison.Ordinal)
        End Function

        ''' <summary>
        ''' Menjalankan refresh secara terisolasi. True bila refresh selesai;
        ''' False bila refresh gagal tanpa mengubah status commit.
        ''' </summary>
        Public Shared Function TryRefresh(refresh As Action) As Boolean
            If refresh Is Nothing Then
                Throw New ArgumentNullException("refresh")
            End If
            Try
                refresh()
                Return True
            Catch ex As UnauthorizedAccessException
                Return False
            Catch ex As Exception
                Return False
            End Try
        End Function

        Public Shared Function SuccessMessage(saved As TransactionModel) As String
            If saved Is Nothing Then
                Throw New ArgumentNullException("saved")
            End If
            Return "Transaksi berhasil disimpan." & Environment.NewLine &
                   "Nomor transaksi: " & TransactionHistoryService.FormatTransactionNumber(saved.TransactionID) & Environment.NewLine &
                   "Total: " & Formatter.Rupiah(saved.TotalAmount)
        End Function

    End Class

End Namespace
