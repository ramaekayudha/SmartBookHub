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

        Private ReadOnly _appName As Font
        Private ReadOnly _subtitle As Font
        Private ReadOnly _title As Font
        Private ReadOnly _body As Font
        Private ReadOnly _table As Font
        Private ReadOnly _tableHeader As Font
        Private ReadOnly _summary As Font
        Private ReadOnly _footer As Font

        Private _disposed As Boolean

        Public Sub New()
            _appName = FontService.CreateOwnedFont(13.0F, FontStyle.Bold)
            _subtitle = FontService.CreateOwnedFont(8.5F, FontStyle.Regular)
            _title = FontService.CreateOwnedFont(15.0F, FontStyle.Bold)
            _body = FontService.CreateOwnedFont(9.0F, FontStyle.Regular)
            _table = FontService.CreateOwnedFont(8.0F, FontStyle.Regular)
            _tableHeader = FontService.CreateOwnedFont(8.0F, FontStyle.Bold)
            _summary = FontService.CreateOwnedFont(9.5F, FontStyle.Bold)
            _footer = FontService.CreateOwnedFont(8.0F, FontStyle.Regular)
        End Sub

        Public ReadOnly Property AppName As Font
            Get
                Return _appName
            End Get
        End Property

        Public ReadOnly Property Subtitle As Font
            Get
                Return _subtitle
            End Get
        End Property

        Public ReadOnly Property Title As Font
            Get
                Return _title
            End Get
        End Property

        Public ReadOnly Property Body As Font
            Get
                Return _body
            End Get
        End Property

        Public ReadOnly Property Table As Font
            Get
                Return _table
            End Get
        End Property

        Public ReadOnly Property TableHeader As Font
            Get
                Return _tableHeader
            End Get
        End Property

        Public ReadOnly Property Summary As Font
            Get
                Return _summary
            End Get
        End Property

        Public ReadOnly Property Footer As Font
            Get
                Return _footer
            End Get
        End Property

        Public Sub Dispose() Implements IDisposable.Dispose
            If _disposed Then
                Return
            End If
            _disposed = True
            _appName.Dispose()
            _subtitle.Dispose()
            _title.Dispose()
            _body.Dispose()
            _table.Dispose()
            _tableHeader.Dispose()
            _summary.Dispose()
            _footer.Dispose()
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
