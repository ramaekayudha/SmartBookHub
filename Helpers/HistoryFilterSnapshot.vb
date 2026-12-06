Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic

Namespace Helpers

    ''' <summary>
    ''' Snapshot filter riwayat yang benar-benar diterapkan pada data yang
    ''' sedang tampil. Metadata cetak memakai snapshot ini, bukan nilai kontrol
    ''' yang mungkin sudah diubah pengguna (BUG-02).
    ''' </summary>
    Public NotInheritable Class HistoryFilterSnapshot

        Public Sub New(keyword As String, fromDate As DateTime?, toDate As DateTime?)
            Me.Keyword = If(keyword, String.Empty).Trim()
            Me.FromDate = Normalize(fromDate)
            Me.ToDate = Normalize(toDate)
        End Sub

        Public ReadOnly Property Keyword As String
        Public ReadOnly Property FromDate As DateTime?
        Public ReadOnly Property ToDate As DateTime?

        Public ReadOnly Property IsFiltered As Boolean
            Get
                Return Keyword.Length > 0 OrElse FromDate.HasValue OrElse ToDate.HasValue
            End Get
        End Property

        Public Function Describe() As String
            Dim parts As New List(Of String)()
            If Keyword.Length > 0 Then
                parts.Add("Kata kunci: " & Keyword)
            End If
            If FromDate.HasValue Then
                parts.Add("Dari: " & Formatter.TanggalSaja(FromDate.Value))
            End If
            If ToDate.HasValue Then
                parts.Add("Sampai: " & Formatter.TanggalSaja(ToDate.Value))
            End If
            If parts.Count = 0 Then
                Return "Semua transaksi tersimpan"
            End If
            Return String.Join("  |  ", parts)
        End Function

        Private Shared Function Normalize(value As DateTime?) As DateTime?
            If value.HasValue Then
                Return value.Value.Date
            End If
            Return Nothing
        End Function

    End Class

End Namespace
