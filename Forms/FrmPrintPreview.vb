Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing.Printing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

''' <summary>
''' Pratinjau cetak dengan pilihan printer dan pengaturan halaman. Dokumen
''' hanya dikirim setelah pengguna menekan Cetak dan menyetujui dialog printer;
''' menutup pratinjau tidak mengirim pekerjaan cetak.
''' </summary>
Public Class FrmPrintPreview

    Private ReadOnly _document As PrintDocument
    Private _printed As Boolean
    Private _printerUnavailable As Boolean

    Public Sub New(document As PrintDocument)
        Me.New(document, If(document Is Nothing, String.Empty, document.DocumentName))
    End Sub

    Public Sub New(document As PrintDocument, documentTitle As String)
        If document Is Nothing Then
            Throw New ArgumentNullException("document")
        End If
        InitializeComponent()

        _document = document
        Me.lblPreviewTitle.Text = "Pratinjau Cetak — " & documentTitle
        Me.Text = "Pratinjau Cetak - " & documentTitle
        Me.Icon = Branding.GetSharedAppIcon()

        UiTheme.StylePrimaryButton(Me.btnPrint)
        UiTheme.StyleSecondaryButton(Me.btnPageSetup)
        UiTheme.StyleSecondaryButton(Me.btnClose)

        Me.preview.Document = _document
        Me.preview.UseAntiAlias = True
        Me.preview.AutoZoom = True
    End Sub

    Public ReadOnly Property PrintedSuccessfully As Boolean
        Get
            Return _printed
        End Get
    End Property

    Public ReadOnly Property PrinterUnavailable As Boolean
        Get
            Return _printerUnavailable
        End Get
    End Property

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Using dialog As New PrintDialog()
            dialog.Document = _document
            dialog.UseEXDialog = True
            If dialog.ShowDialog(Me) <> DialogResult.OK Then
                Return
            End If

            Me.btnPrint.Enabled = False
            Try
                _document.Print()
                _printed = True
                MessageBox.Show(Me, "Dokumen berhasil dikirim ke printer.", "Cetak",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.DialogResult = DialogResult.OK
                Me.Close()
            Catch ex As InvalidPrinterException
                _printerUnavailable = True
                MessageBox.Show(Me, "Printer tidak tersedia: " & ex.Message, "Printer Tidak Tersedia",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As Exception
                MessageBox.Show(Me, "Cetak gagal: " & ex.Message, "Kesalahan Cetak",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If Not Me.IsDisposed Then
                    Me.btnPrint.Enabled = True
                End If
            End Try
        End Using
    End Sub

    Private Sub btnPageSetup_Click(sender As Object, e As EventArgs) Handles btnPageSetup.Click
        Using dialog As New PageSetupDialog()
            dialog.Document = _document
            dialog.ShowNetwork = False
            Try
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    Me.preview.InvalidatePreview()
                End If
            Catch ex As InvalidPrinterException
                _printerUnavailable = True
                MessageBox.Show(Me, "Printer tidak tersedia: " & ex.Message, "Printer Tidak Tersedia",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Using
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
