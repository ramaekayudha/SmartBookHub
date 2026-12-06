Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Drawing

Namespace Helpers.Printing

    ''' <summary>
    ''' Model dokumen cetak yang netral terhadap sumber data: judul, baris info,
    ''' tabel (header/baris/lebar/alignment), dan baris ringkasan.
    ''' </summary>
    Public Class PrintDocumentModel
        Public Property Title As String = String.Empty
        Public Property InfoLines As New List(Of String)()
        Public Property TableHeaders As String() = New String() {}
        Public Property ColumnWeights As Single() = New Single() {}
        Public Property ColumnAlignments As StringAlignment() = New StringAlignment() {}
        Public Property Rows As New List(Of String())()
        Public Property SummaryLines As New List(Of String)()
        Public Property EmptyText As String = "Tidak ada data."
    End Class

    ''' <summary>
    ''' Kumpulan font dokumen cetak. Dimiliki oleh satu dokumen dan dibuang
    ''' bersama dokumen tersebut.
    ''' </summary>
    Public Class PrintFontSet
        Implements IDisposable

        Public Property AppName As New Font("Segoe UI", 13.0F, FontStyle.Bold)
        Public Property Subtitle As New Font("Segoe UI", 8.5F, FontStyle.Regular)
        Public Property Title As New Font("Segoe UI", 15.0F, FontStyle.Bold)
        Public Property Body As New Font("Segoe UI", 9.0F, FontStyle.Regular)
        Public Property Table As New Font("Segoe UI", 8.0F, FontStyle.Regular)
        Public Property TableHeader As New Font("Segoe UI", 8.0F, FontStyle.Bold)
        Public Property Summary As New Font("Segoe UI", 9.5F, FontStyle.Bold)
        Public Property Footer As New Font("Segoe UI", 8.0F, FontStyle.Regular)

        Private _disposed As Boolean

        Public Sub Dispose() Implements IDisposable.Dispose
            If _disposed Then
                Return
            End If
            _disposed = True
            AppName.Dispose()
            Subtitle.Dispose()
            Title.Dispose()
            Body.Dispose()
            Table.Dispose()
            TableHeader.Dispose()
            Summary.Dispose()
            Footer.Dispose()
        End Sub
    End Class

    ''' <summary>Rencana satu halaman: rentang baris tabel yang dicetak.</summary>
    Public Class PrintPagePlan
        Public Property PageIndex As Integer
        Public Property RowStart As Integer
        Public Property RowCount As Integer
    End Class

    ''' <summary>Rencana paginasi seluruh dokumen.</summary>
    Public Class PrintPagesPlan
        Public Property Pages As New List(Of PrintPagePlan)()
        Public Property RowsPerPage As Integer
        Public Property RowHeight As Integer

        Public ReadOnly Property PageCount As Integer
            Get
                Return Pages.Count
            End Get
        End Property
    End Class

End Namespace
