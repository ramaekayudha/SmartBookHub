Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Windows.Forms
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Services
Imports SmartBookHub.Storage

    ''' <summary>
    ''' Dialog tambah/ubah ebook termasuk pemilihan cover dan file PDF.
    ''' Validasi data dan file dilakukan service; dialog menampilkan pesan.
    ''' </summary>
    Public Class FrmEbookEdit

        Private Shared ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Private ReadOnly _ebookService As New EbookService()
        Private ReadOnly _categoryService As New CategoryService()
        Private ReadOnly _coverStorage As New CoverStorageService()
        Private ReadOnly _pdfStorage As New EbookStorageService()

        Private _ebookId As Integer
        Private _initialCategoryId As Integer?
        Private _existingCoverPath As String
        Private _existingPdfPath As String
        Private _selectedCoverPath As String
        Private _selectedPdfPath As String
        Private _removeCover As Boolean
        Private _previewImage As Image

        Public Sub New()
            Me.New(Nothing)
        End Sub

        Public Sub New(ebook As EbookModel)
            InitializeComponent()
            ApplyTheme()

            If ebook Is Nothing Then
                Me.txtPrice.Text = "0"
                Return
            End If

            _ebookId = ebook.EbookID
            _initialCategoryId = ebook.CategoryID
            _existingCoverPath = ebook.CoverPath
            _existingPdfPath = ebook.PdfPath

            Me.lblTitle.Text = "Ubah Ebook"
            Me.txtCode.Text = If(ebook.EbookCode, String.Empty)
            Me.txtTitle.Text = If(ebook.Title, String.Empty)
            Me.txtAuthor.Text = If(ebook.Author, String.Empty)
            Me.txtPrice.Text = ebook.Price.ToString("0.##", IdCulture)
        End Sub

        Private Sub ApplyTheme()
            UiTheme.StylePrimaryButton(Me.btnSave)
            UiTheme.StyleSecondaryButton(Me.btnCancel)
            UiTheme.StyleSecondaryButton(Me.btnChooseCover)
            UiTheme.StyleSecondaryButton(Me.btnRemoveCover)
            UiTheme.StyleSecondaryButton(Me.btnChoosePdf)
        End Sub

        Private Sub FrmEbookEdit_Shown(sender As Object, e As EventArgs) Handles Me.Shown
            LoadCategories()
            If _ebookId > 0 Then
                LoadExistingCover()
            End If
            ShowExistingPdfInfo()
            Me.txtCode.Focus()
        End Sub

        Private Sub FrmEbookEdit_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
            DisposePreview()
        End Sub

        Private Sub LoadCategories()
            Me.cboCategory.Items.Clear()
            Me.cboCategory.Items.Add(New CategoryChoice(0, "(Tanpa kategori)"))

            Try
                For Each category As CategoryModel In _categoryService.GetCategories(String.Empty)
                    Me.cboCategory.Items.Add(New CategoryChoice(category.CategoryID, category.CategoryName))
                Next
            Catch ex As UnauthorizedAccessException
                Me.lblError.Text = "Daftar kategori tidak dapat dimuat karena akses ditolak."
            Catch ex As Exception
                Me.lblError.Text = "Daftar kategori gagal dimuat. Periksa koneksi database."
            End Try

            SelectCategory(_initialCategoryId)
        End Sub

        Private Sub SelectCategory(categoryId As Integer?)
            For index As Integer = 0 To Me.cboCategory.Items.Count - 1
                Dim choice As CategoryChoice = TryCast(Me.cboCategory.Items(index), CategoryChoice)
                If choice IsNot Nothing AndAlso categoryId.HasValue AndAlso choice.Id = categoryId.Value Then
                    Me.cboCategory.SelectedIndex = index
                    Return
                End If
            Next
            If Me.cboCategory.Items.Count > 0 Then
                Me.cboCategory.SelectedIndex = 0
            End If
        End Sub

        Private Sub LoadExistingCover()
            If String.IsNullOrWhiteSpace(_existingCoverPath) Then
                ShowNoCover("Belum ada cover.")
                Return
            End If

            Try
                Dim bytes As Byte() = _coverStorage.ReadExistingCoverBytes(_existingCoverPath)
                If bytes Is Nothing Then
                    ShowNoCover("File cover tidak ditemukan di penyimpanan.")
                    Return
                End If
                ShowPreview(bytes)
                Me.lblCoverInfo.Text = "Cover tersimpan."
            Catch ex As Exception
                ShowNoCover("Cover tersimpan tidak dapat ditampilkan.")
            End Try
        End Sub

        Private Sub ShowExistingPdfInfo()
            If String.IsNullOrWhiteSpace(_existingPdfPath) Then
                Me.lblPdfInfo.Text = "PDF wajib dipilih untuk ebook baru."
                Return
            End If

            Dim length As Long? = _pdfStorage.GetStoredPdfLength(_existingPdfPath)
            Dim fileName As String = Path.GetFileName(_existingPdfPath.Replace("/"c, "\"c))
            If length.HasValue Then
                Me.lblPdfInfo.Text = "PDF tersimpan: " & fileName & Environment.NewLine &
                                     "Ukuran: " & FormatSize(length.Value)
            Else
                Me.lblPdfInfo.Text = "File PDF tidak ditemukan di penyimpanan. Path database tetap dipertahankan."
            End If
        End Sub

        Private Sub btnChooseCover_Click(sender As Object, e As EventArgs) Handles btnChooseCover.Click
            Using dialog As New OpenFileDialog()
                dialog.Title = "Pilih File Cover"
                dialog.Filter = "Gambar Cover (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
                dialog.CheckFileExists = True
                dialog.Multiselect = False

                If dialog.ShowDialog(Me) <> DialogResult.OK Then
                    Return
                End If

                Try
                    Dim bytes As Byte() = _coverStorage.ReadValidatedCoverBytes(dialog.FileName)
                    ShowPreview(bytes)
                    _selectedCoverPath = dialog.FileName
                    _removeCover = False
                    Me.lblCoverInfo.Text = "Cover baru: " & Path.GetFileName(dialog.FileName)
                    Me.lblError.Text = String.Empty
                Catch ex As ArgumentException
                    MessageBox.Show(Me, ex.Message, "Cover Tidak Valid",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Catch ex As IOException
                    MessageBox.Show(Me, ex.Message, "Cover Tidak Dapat Dibaca",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Catch ex As UnauthorizedAccessException
                    MessageBox.Show(Me, "File cover tidak dapat dibaca karena akses ditolak.",
                                    "Cover Tidak Dapat Dibaca", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            End Using
        End Sub

        Private Sub btnRemoveCover_Click(sender As Object, e As EventArgs) Handles btnRemoveCover.Click
            If String.IsNullOrWhiteSpace(_selectedCoverPath) AndAlso String.IsNullOrWhiteSpace(_existingCoverPath) Then
                Return
            End If

            _selectedCoverPath = Nothing
            _removeCover = Not String.IsNullOrWhiteSpace(_existingCoverPath)
            ShowNoCover(If(_removeCover, "Cover akan dihapus saat data disimpan.", "Belum ada cover."))
        End Sub

        Private Sub btnChoosePdf_Click(sender As Object, e As EventArgs) Handles btnChoosePdf.Click
            Using dialog As New OpenFileDialog()
                dialog.Title = "Pilih File PDF"
                dialog.Filter = "File PDF (*.pdf)|*.pdf"
                dialog.CheckFileExists = True
                dialog.Multiselect = False

                If dialog.ShowDialog(Me) <> DialogResult.OK Then
                    Return
                End If

                Try
                    Dim info As PdfFileInfo = _pdfStorage.InspectPdf(dialog.FileName)
                    _selectedPdfPath = dialog.FileName
                    Me.lblPdfInfo.Text = "PDF baru: " & info.FileName & Environment.NewLine &
                                         "Ukuran: " & FormatSize(info.SizeBytes)
                    Me.lblError.Text = String.Empty
                Catch ex As ArgumentException
                    MessageBox.Show(Me, ex.Message, "PDF Tidak Valid",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Catch ex As IOException
                    MessageBox.Show(Me, ex.Message, "PDF Tidak Dapat Dibaca",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Catch ex As UnauthorizedAccessException
                    MessageBox.Show(Me, "File PDF tidak dapat dibaca karena akses ditolak.",
                                    "PDF Tidak Dapat Dibaca", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            End Using
        End Sub

        Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
            Me.lblError.Text = String.Empty

            Dim price As Decimal
            If Not TryParsePrice(Me.txtPrice.Text, price) Then
                Me.lblError.Text = "Harga harus berupa angka yang valid, contoh: 150000 atau 150.000,50."
                Me.txtPrice.Focus()
                Return
            End If

            If String.IsNullOrWhiteSpace(_selectedPdfPath) AndAlso String.IsNullOrWhiteSpace(_existingPdfPath) Then
                Me.lblError.Text = "File PDF ebook wajib dipilih."
                Me.btnChoosePdf.Focus()
                Return
            End If

            Dim selectedCategoryId As Integer? = Nothing
            Dim choice As CategoryChoice = TryCast(Me.cboCategory.SelectedItem, CategoryChoice)
            If choice IsNot Nothing AndAlso choice.Id > 0 Then
                selectedCategoryId = choice.Id
            End If

            Dim ebook As New EbookModel()
            ebook.EbookID = _ebookId
            ebook.EbookCode = Me.txtCode.Text
            ebook.Title = Me.txtTitle.Text
            ebook.Author = Me.txtAuthor.Text
            ebook.CategoryID = selectedCategoryId
            ebook.Price = price

            Try
                Dim warning As String
                If _ebookId > 0 Then
                    warning = _ebookService.Update(ebook, _selectedCoverPath, _selectedPdfPath, _removeCover)
                Else
                    _ebookService.Create(ebook, _selectedCoverPath, _selectedPdfPath)
                    warning = Nothing
                End If

                If Not String.IsNullOrEmpty(warning) Then
                    MessageBox.Show(Me, warning, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                Me.DialogResult = DialogResult.OK
                Me.Close()
            Catch ex As ArgumentException
                Me.lblError.Text = ex.Message
            Catch ex As InvalidOperationException
                Me.lblError.Text = ex.Message
            Catch ex As UnauthorizedAccessException
                Me.lblError.Text = "Anda tidak memiliki akses untuk menyimpan data ebook."
            Catch ex As IOException
                Me.lblError.Text = ex.Message
            Catch ex As Exception
                MessageBox.Show(Me, "Data ebook gagal disimpan. Periksa koneksi database lalu coba lagi.",
                                "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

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
        End Sub

        Private Sub ShowNoCover(message As String)
            DisposePreview()
            Me.picCover.Image = Nothing
            Me.lblCoverInfo.Text = message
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
                Return (sizeBytes / 1048576.0).ToString("0.0", IdCulture) & " MB"
            End If
            If sizeBytes < 1024 Then
                Return sizeBytes.ToString(IdCulture) & " byte"
            End If
            Return (sizeBytes / 1024.0).ToString("0.#", IdCulture) & " KB"
        End Function

        Private Shared Function TryParsePrice(value As String, ByRef price As Decimal) As Boolean
            Dim text As String = If(value, String.Empty).Trim()
            If text.Length = 0 Then
                Return False
            End If
            If Decimal.TryParse(text, NumberStyles.Number, IdCulture, price) Then
                Return True
            End If
            Return Decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, price)
        End Function

        Private NotInheritable Class CategoryChoice

            Public Sub New(id As Integer, name As String)
                Me.Id = id
                Me.Name = name
            End Sub

            Public ReadOnly Property Id As Integer
            Public ReadOnly Property Name As String

            Public Overrides Function ToString() As String
                Return Me.Name
            End Function

        End Class

    End Class
