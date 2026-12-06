Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Drawing.Printing

Namespace Helpers.Printing

    ''' <summary>
    ''' Dokumen cetak SMARTBOOK HUB. Semua halaman memakai tata letak yang sama
    ''' (logo, identitas aplikasi, judul, info, header tabel berulang) dan nomor
    ''' halaman "Halaman X dari N" dihitung dari rencana paginasi final.
    ''' </summary>
    Public Class SmartBookHubPrintDocument
        Inherits PrintDocument

        Private ReadOnly _model As PrintDocumentModel
        Private ReadOnly _fonts As PrintFontSet
        Private _brandMark As Bitmap
        Private _plan As PrintPagesPlan
        Private _pageIndex As Integer
        Private _disposed As Boolean

        Public Sub New(model As PrintDocumentModel)
            If model Is Nothing Then
                Throw New ArgumentNullException("model")
            End If
            _model = model
            _fonts = New PrintFontSet()
            Me.DocumentName = If(String.IsNullOrWhiteSpace(model.Title), "Dokumen", model.Title)
            ' Margin 0,5 inci memberi ruang tabel laporan tanpa memotong kolom.
            Me.DefaultPageSettings.Margins = New Margins(50, 50, 50, 50)
        End Sub

        ''' <summary>Jumlah halaman hasil paginasi; 0 sebelum halaman pertama dirender.</summary>
        Public ReadOnly Property PageCount As Integer
            Get
                Return If(_plan Is Nothing, 0, _plan.Pages.Count)
            End Get
        End Property

        ''' <summary>Rencana halaman terakhir yang dihitung (Nothing bila belum dirender).</summary>
        Public ReadOnly Property LastPlan As PrintPagesPlan
            Get
                Return _plan
            End Get
        End Property

        ''' <summary>
        ''' Merender satu halaman ke Graphics apa pun (mis. bitmap) tanpa printer.
        ''' Dipakai untuk pratinjau uji, tidak mengirim pekerjaan cetak.
        ''' </summary>
        Public Sub RenderPreviewPage(graphics As Graphics, bounds As Rectangle, pageIndex As Integer)
            If graphics Is Nothing Then
                Throw New ArgumentNullException("graphics")
            End If
            If _plan Is Nothing Then
                _plan = PrintLayoutEngine.Plan(graphics, bounds, _model, _fonts)
            End If
            If _brandMark Is Nothing Then
                _brandMark = Branding.CreateBrandMark(48, False)
            End If
            PrintLayoutEngine.RenderPage(graphics, bounds, _model, _plan, pageIndex, _fonts, _brandMark)
        End Sub

        Protected Overrides Sub OnBeginPrint(e As PrintEventArgs)
            MyBase.OnBeginPrint(e)
            _plan = Nothing
            _pageIndex = 0
            If _brandMark Is Nothing Then
                _brandMark = Branding.CreateBrandMark(48, False)
            End If
        End Sub

        Protected Overrides Sub OnPrintPage(e As PrintPageEventArgs)
            MyBase.OnPrintPage(e)
            If e.Graphics Is Nothing Then
                e.HasMorePages = False
                Return
            End If
            If _plan Is Nothing Then
                _plan = PrintLayoutEngine.Plan(e.Graphics, e.MarginBounds, _model, _fonts)
            End If
            PrintLayoutEngine.RenderPage(e.Graphics, e.MarginBounds, _model, _plan, _pageIndex, _fonts, _brandMark)
            _pageIndex += 1
            e.HasMorePages = _pageIndex < _plan.Pages.Count
        End Sub

        Protected Overrides Sub OnEndPrint(e As PrintEventArgs)
            _pageIndex = 0
            MyBase.OnEndPrint(e)
        End Sub

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso Not _disposed Then
                _disposed = True
                _fonts.Dispose()
                If _brandMark IsNot Nothing Then
                    _brandMark.Dispose()
                    _brandMark = Nothing
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

    End Class

End Namespace
