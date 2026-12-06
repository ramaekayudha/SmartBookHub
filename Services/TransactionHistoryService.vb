Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports SmartBookHub.Enums
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Repositories

Namespace Services

    ''' <summary>
    ''' Aturan bisnis riwayat transaksi (FR-09). Riwayat bersifat read-only:
    ''' service hanya membaca, menegakkan hak akses, dan menyiapkan nilai
    ''' ringkasan untuk ditampilkan.
    ''' </summary>
    Public Class TransactionHistoryService

        Private Const MaxSearchLength As Integer = 100

        Private ReadOnly _history As TransactionHistoryRepository

        Public Sub New()
            Me.New(New TransactionHistoryRepository())
        End Sub

        Public Sub New(history As TransactionHistoryRepository)
            If history Is Nothing Then
                Throw New ArgumentNullException("history")
            End If
            Me._history = history
        End Sub

        ''' <summary>Daftar transaksi dengan filter kata kunci dan rentang tanggal opsional.</summary>
        Public Function GetHistory(searchTerm As String, dateFrom As DateTime?, dateTo As DateTime?) As List(Of TransactionHistoryModel)
            EnsureHistoryAccess()

            Dim term As String = If(searchTerm, String.Empty).Trim()
            If term.Length > MaxSearchLength Then
                Throw New ArgumentException("Kata kunci pencarian maksimal 100 karakter.", "searchTerm")
            End If
            If dateFrom.HasValue AndAlso dateTo.HasValue AndAlso dateFrom.Value.Date > dateTo.Value.Date Then
                Throw New ArgumentException("Tanggal awal tidak boleh melewati tanggal akhir.", "dateFrom")
            End If

            Return _history.GetHistory(term, dateFrom, dateTo)
        End Function

        ''' <summary>Detail item satu transaksi yang sudah tersimpan.</summary>
        Public Function GetDetails(transactionId As Integer) As List(Of TransactionHistoryDetailModel)
            EnsureHistoryAccess()
            If transactionId <= 0 Then
                Throw New ArgumentException("Transaksi tidak valid.", "transactionId")
            End If
            Return _history.GetDetails(transactionId)
        End Function

        ''' <summary>
        ''' Ringkasan tampilan: subtotal = jumlah subtotal detail; PPN = total
        ''' header dikurangi subtotal (sesuai cara penyimpanan Milestone E).
        ''' </summary>
        Public Function BuildTotals(transaction As TransactionHistoryModel, details As List(Of TransactionHistoryDetailModel)) As CartTotalsModel
            EnsureHistoryAccess()
            If transaction Is Nothing Then
                Throw New ArgumentNullException("transaction")
            End If
            If details Is Nothing Then
                Throw New ArgumentNullException("details")
            End If

            Dim subtotal As Decimal = 0D
            For Each detail As TransactionHistoryDetailModel In details
                subtotal += detail.Subtotal
            Next

            Return New CartTotalsModel() With {
                .Subtotal = subtotal,
                .Tax = transaction.TotalAmount - subtotal,
                .Total = transaction.TotalAmount
            }
        End Function

        Public Shared Function FormatTransactionNumber(transactionId As Integer) As String
            Return "TRX-" & transactionId.ToString("D6")
        End Function

        Private Shared Sub EnsureHistoryAccess()
            If Not SessionContext.HasRole(UserRole.Administrator) AndAlso Not SessionContext.HasRole(UserRole.[Operator]) Then
                Throw New UnauthorizedAccessException("Modul riwayat transaksi hanya dapat diakses Administrator atau Operator.")
            End If
        End Sub

    End Class

End Namespace
