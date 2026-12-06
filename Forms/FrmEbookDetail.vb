Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Diagnostics
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Windows.Forms
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Services
Imports SmartBookHub.Storage

    ''' <summary>
    ''' Pratinjau metadata ebook dan aksi Unduh PDF/Buka PDF. Bukan PDF viewer:
    ''' PDF dibuka hanya dengan aplikasi default Windows sebagai aksi tambahan.
    ''' </summary>
    Public Class FrmEbookDetail

        Private ReadOnly _ebook As EbookModel
        Private ReadOnly _coverStorage As CoverStorageService
        Private ReadOnly _pdfStorage As EbookStorageService
        Private ReadOnly _service As EbookService
        Private _previewImage As Image

        Public Sub New(ebook As EbookModel, coverStorage As CoverStorageService, _
                       pdfStorage As EbookStorageService, service As EbookService)
            If ebook Is Nothing Then
                Throw New ArgumentNullException("ebook")
            End If
            InitializeComponent()
            _ebook = ebook
            _coverStorage = coverStorage
            _pdfStorage = pdfStorage
            _service = service

            UiTheme.StylePrimaryButton(Me.btnDownload)
            UiTheme.StyleSecondaryButton(Me.btnOpenPdf)
            UiTheme.StyleSecondaryButton(Me.btnClose)
            FillMetadata()
        End Sub

        Private Sub FrmEbookDetail_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
            DisposePreview()
        End Sub

        Private Sub FillMetadata()
            Me.lblCode.Text = "Kode: " & If(_ebook.EbookCode, "-")
            Me.lblTitleValue.Text = If(_ebook.Title, "-")
            Me.lblAuthorValue.Text = If(String.IsNullOrWhiteSpace(_ebook.Author), "-", _ebook.Author)
            Me.lblCategoryValue.Text = If(String.IsNullOrWhiteSpace(_ebook.CategoryName), "-", _ebook.CategoryName)
            Me.lblPriceValue.Text = Formatter.Rupiah(_ebook.Price)

            FillCover()
            FillPdf()
        End Sub

        Private Sub FillCover()
            If String.IsNullOrWhiteSpace(_ebook.CoverPath) Then
                ShowNoCover()
                Return
            End If

            Try
                Dim bytes As Byte() = _coverStorage.ReadExistingCoverBytes(_ebook.CoverPath)
                If bytes Is Nothing Then
                    ShowNoCover()
                    Me.lblCoverValue.Text = "File cover tidak ditemukan."
                    Return
                End If
                ShowPreview(bytes)
                Me.lblCoverValue.Text = "Tersedia"
            Catch ex As Exception
                ShowNoCover()
                Me.lblCoverValue.Text = "Cover tidak dapat ditampilkan."
            End Try
        End Sub

        Private Sub FillPdf()
            If String.IsNullOrWhiteSpace(_ebook.PdfPath) Then
                Me.lblPdfValue.Text = "Tidak ada file PDF."
                Me.btnDownload.Enabled = False
                Me.btnOpenPdf.Enabled = False
                Return
            End If

            Dim fileName As String = Path.GetFileName(_ebook.PdfPath.Replace("/"c, "\"c))
            Dim length As Long? = _pdfStorage.GetStoredPdfLength(_ebook.PdfPath)
            If length.HasValue Then
                Me.lblPdfValue.Text = fileName & Environment.NewLine & FormatSize(length.Value) & " - Tersedia"
                Me.btnDownload.Enabled = True
                Me.btnOpenPdf.Enabled = True
            Else
                Me.lblPdfValue.Text = fileName & Environment.NewLine & "File tidak ditemukan di penyimpanan."
                Me.lblPdfValue.ForeColor = UiTheme.Warning
                Me.btnDownload.Enabled = False
                Me.btnOpenPdf.Enabled = False
            End If
        End Sub

        Private Sub btnDownload_Click(sender As Object, e As EventArgs) Handles btnDownload.Click
            Using dialog As New SaveFileDialog()
                dialog.Title = "Simpan PDF"
                dialog.Filter = "File PDF (*.pdf)|*.pdf"
                dialog.DefaultExt = "pdf"
                dialog.AddExtension = True
                dialog.OverwritePrompt = True
                dialog.FileName = BuildDefaultFileName()

                If dialog.ShowDialog(Me) <> DialogResult.OK Then
                    Return
                End If

                Try
                    _service.ExportPdf(_ebook.EbookID, dialog.FileName)
                    MessageBox.Show(Me, "File PDF berhasil diunduh ke:" & Environment.NewLine & dialog.FileName,
                                    "Unduh PDF", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As InvalidOperationException
                    MessageBox.Show(Me, ex.Message, "Unduh PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Catch ex As IOException
                    MessageBox.Show(Me, ex.Message, "Unduh PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Catch ex As UnauthorizedAccessException
                    MessageBox.Show(Me, "Anda tidak memiliki akses untuk mengunduh PDF.", "Unduh PDF",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            End Using
        End Sub

        Private Sub btnOpenPdf_Click(sender As Object, e As EventArgs) Handles btnOpenPdf.Click
            Try
                Dim fullPath As String = _pdfStorage.ResolvePdfPath(_ebook.PdfPath)
                If Not File.Exists(fullPath) Then
                    MessageBox.Show(Me, "File PDF tidak ditemukan di penyimpanan.", "Buka PDF",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                Dim startInfo As New ProcessStartInfo(fullPath)
                startInfo.UseShellExecute = True
                Process.Start(startInfo)
            Catch ex As ArgumentException
                MessageBox.Show(Me, "Path PDF tidak valid.", "Buka PDF",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As Exception
                MessageBox.Show(Me, "PDF tidak dapat dibuka dengan aplikasi default Windows.", "Buka PDF",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Function BuildDefaultFileName() As String
            Dim baseName As String = If(String.IsNullOrWhiteSpace(_ebook.Title), _ebook.EbookCode, _ebook.Title)
            For Each invalid As Char In Path.GetInvalidFileNameChars()
                baseName = baseName.Replace(invalid, "_"c)
            Next
            baseName = baseName.Trim()
            If baseName.Length = 0 Then
                baseName = "ebook"
            End If
            If baseName.Length > 80 Then
                baseName = baseName.Substring(0, 80)
            End If
            Return baseName & ".pdf"
        End Function

        Private Sub ShowPreview(bytes As Byte())
            Dim preview As Image
            Using stream As New MemoryStream(bytes)
                Using temporary As Image = Image.FromStream(stream, False, True)
                    preview = New Bitmap(temporary)
                End Using
            End Using
            DisposePreview()
            _previewImage = preview
            Me.picCover.Image = preview
            Me.lblNoCover.Visible = False
        End Sub

        Private Sub ShowNoCover()
            DisposePreview()
            Me.picCover.Image = Nothing
            Me.lblNoCover.Visible = True
        End Sub

        Private Sub DisposePreview()
            If _previewImage IsNot Nothing Then
                _previewImage.Dispose()
                _previewImage = Nothing
            End If
            Me.picCover.Image = Nothing
        End Sub

        Private Shared Function FormatSize(sizeBytes As Long) As String
            If sizeBytes >= 1048576 Then
                Return (sizeBytes / 1048576.0).ToString("0.0", CultureInfo.GetCultureInfo("id-ID")) & " MB"
            End If
            If sizeBytes < 1024 Then
                Return sizeBytes.ToString(CultureInfo.GetCultureInfo("id-ID")) & " byte"
            End If
            Return (sizeBytes / 1024.0).ToString("0.#", CultureInfo.GetCultureInfo("id-ID")) & " KB"
        End Function

    End Class
