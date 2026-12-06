Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing.Printing
Imports System.Windows.Forms

Namespace Helpers.Printing

    ''' <summary>Hasil alur pratinjau/cetak.</summary>
    Public Enum PrintOutcome
        ''' <summary>Pengguna menyelesaikan dialog printer dan dokumen dikirim.</summary>
        Printed = 1
        ''' <summary>Pratinjau ditutup atau dialog printer dibatalkan; tidak ada pekerjaan cetak.</summary>
        Cancelled = 2
        ''' <summary>Printer tidak valid/tidak terpasang.</summary>
        PrinterUnavailable = 3
        ''' <summary>Terjadi kesalahan tak terduga saat mencetak.</summary>
        Failed = 4
    End Enum

    Public Class PrintRunResult
        Public Property Outcome As PrintOutcome
        Public Property Message As String = String.Empty

        Public ReadOnly Property IsPrinted As Boolean
            Get
                Return Outcome = PrintOutcome.Printed
            End Get
        End Property
    End Class

    ''' <summary>Abstraksi dialog pratinjau agar alur dapat diuji tanpa printer.</summary>
    Public Interface IPrintPreviewDialog
        Function ShowPreview(document As PrintDocument, owner As IWin32Window) As DialogResult
    End Interface

    ''' <summary>Dialog pratinjau cetak nyata (berbasis PrintPreviewControl).</summary>
    Public Class PrintPreviewDialogAdapter
        Implements IPrintPreviewDialog

        Public Function ShowPreview(document As PrintDocument, owner As IWin32Window) As DialogResult Implements IPrintPreviewDialog.ShowPreview
            If document Is Nothing Then
                Throw New ArgumentNullException("document")
            End If
            Using dialog As New FrmPrintPreview(document, document.DocumentName)
                Return dialog.ShowDialog(owner)
            End Using
        End Function

    End Class

    ''' <summary>
    ''' Alur aman: periksa printer, tampilkan pratinjau, dan kembalikan hasil
    ''' yang eksplisit. Dokumen hanya tercetak bila pengguna menyelesaikan
    ''' dialog printer di dalam pratinjau; menutup pratinjau tidak mencetak.
    ''' </summary>
    Public NotInheritable Class PrintPreviewRunner

        Private Sub New()
        End Sub

        Public Shared Function Run(document As PrintDocument, owner As IWin32Window) As PrintRunResult
            Return Run(document, owner, Nothing)
        End Function

        Public Shared Function Run(document As PrintDocument, owner As IWin32Window,
                                   previewDialog As IPrintPreviewDialog) As PrintRunResult
            If document Is Nothing Then
                Throw New ArgumentNullException("document")
            End If

            Try
                Dim settings As PrinterSettings = document.PrinterSettings
                If settings Is Nothing OrElse Not settings.IsValid Then
                    Return New PrintRunResult() With {
                        .Outcome = PrintOutcome.PrinterUnavailable,
                        .Message = "Tidak ada printer yang valid. Periksa instalasi printer lalu coba lagi."
                    }
                End If
            Catch ex As Exception
                Return New PrintRunResult() With {
                    .Outcome = PrintOutcome.PrinterUnavailable,
                    .Message = "Printer tidak dapat digunakan: " & ex.Message
                }
            End Try

            Dim dialog As IPrintPreviewDialog = If(previewDialog, New PrintPreviewDialogAdapter())
            Try
                Dim result As DialogResult = dialog.ShowPreview(document, owner)
                If result = DialogResult.OK Then
                    Return New PrintRunResult() With {.Outcome = PrintOutcome.Printed}
                End If
                Return New PrintRunResult() With {.Outcome = PrintOutcome.Cancelled}
            Catch ex As InvalidPrinterException
                Return New PrintRunResult() With {
                    .Outcome = PrintOutcome.PrinterUnavailable,
                    .Message = "Printer tidak tersedia: " & ex.Message
                }
            Catch ex As Exception
                Return New PrintRunResult() With {
                    .Outcome = PrintOutcome.Failed,
                    .Message = ex.Message
                }
            End Try
        End Function

    End Class

    ''' <summary>Menampilkan umpan balik hasil cetak secara konsisten di UI.</summary>
    Public NotInheritable Class PrintResultPresenter

        Private Sub New()
        End Sub

        ''' <summary>True bila dokumen terkirim; pesan galat ditampilkan untuk kegagalan.</summary>
        Public Shared Function Show(owner As IWin32Window, result As PrintRunResult) As Boolean
            If result Is Nothing Then
                Return False
            End If
            Select Case result.Outcome
                Case PrintOutcome.Printed
                    Return True
                Case PrintOutcome.PrinterUnavailable
                    MessageBox.Show(owner,
                                    If(String.IsNullOrWhiteSpace(result.Message),
                                       "Tidak ada printer yang valid. Periksa instalasi printer lalu coba lagi.",
                                       result.Message),
                                    "Printer Tidak Tersedia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Case PrintOutcome.Failed
                    MessageBox.Show(owner,
                                    "Cetak gagal: " & If(String.IsNullOrWhiteSpace(result.Message), "kesalahan tidak diketahui.", result.Message),
                                    "Kesalahan Cetak", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Select
            Return False
        End Function

    End Class

End Namespace
