Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Windows.Forms
Imports SmartBookHub.Enums
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Services
Imports SmartBookHub.Storage

    ''' <summary>
    ''' Dialog tambah/ubah buku termasuk pemilihan cover. Validasi data dan
    ''' file dilakukan service; dialog hanya menampilkan pesan kesalahan.
    ''' </summary>
    Public Class FrmBookEdit

        Private Shared ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Private ReadOnly _bookService As New BookService()
        Private ReadOnly _categoryService As New CategoryService()
        Private ReadOnly _storage As New CoverStorageService()

        Private _bookId As Integer
        Private _initialCategoryId As Integer?
        Private _existingCoverPath As String
        Private _selectedCoverPath As String
        Private _removeCover As Boolean
        Private _previewImage As Image

        Public Sub New()
            Me.New(Nothing)
        End Sub

        Public Sub New(book As BookModel)
            InitializeComponent()
            ApplyTheme()

            If book Is Nothing Then
                Me.txtPrice.Text = "0"
                Me.txtStock.Text = "0"
                Return
            End If

            _bookId = book.BookID
            _initialCategoryId = book.CategoryID
            _existingCoverPath = book.CoverPath

            Me.lblTitle.Text = "Ubah Buku"
            Me.txtCode.Text = If(book.BookCode, String.Empty)
            Me.txtTitle.Text = If(book.Title, String.Empty)
            Me.txtAuthor.Text = If(book.Author, String.Empty)
            Me.txtIsbn.Text = If(book.ISBN, String.Empty)
            Me.txtPrice.Text = book.Price.ToString("0.##", IdCulture)
            Me.txtStock.Text = book.Stock.ToString(CultureInfo.InvariantCulture)
        End Sub

        Private Sub ApplyTheme()
            UiTheme.StylePrimaryButton(Me.btnSave)
            UiTheme.StyleSecondaryButton(Me.btnCancel)
            UiTheme.StyleSecondaryButton(Me.btnChooseCover)
            UiTheme.StyleSecondaryButton(Me.btnRemoveCover)
        End Sub

        Private Sub FrmBookEdit_Shown(sender As Object, e As EventArgs) Handles Me.Shown
            LoadCategories()
            If _bookId > 0 OrElse Not String.IsNullOrWhiteSpace(_existingCoverPath) Then
                LoadExistingCover()
            End If
            Me.txtCode.Focus()
        End Sub

        Private Sub FrmBookEdit_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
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
                Dim bytes As Byte() = _storage.ReadExistingCoverBytes(_existingCoverPath)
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
                    Dim bytes As Byte() = _storage.ReadValidatedCoverBytes(dialog.FileName)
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

        Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
            Me.lblError.Text = String.Empty

            Dim price As Decimal
            If Not TryParsePrice(Me.txtPrice.Text, price) Then
                Me.lblError.Text = "Harga harus berupa angka yang valid, contoh: 150000 atau 150.000,50."
                Me.txtPrice.Focus()
                Return
            End If

            Dim stock As Integer
            If Not Integer.TryParse(Me.txtStock.Text.Trim(), NumberStyles.Integer,
                                    CultureInfo.InvariantCulture, stock) Then
                Me.lblError.Text = "Stok harus berupa bilangan bulat."
                Me.txtStock.Focus()
                Return
            End If

            Dim selectedCategoryId As Integer? = Nothing
            Dim choice As CategoryChoice = TryCast(Me.cboCategory.SelectedItem, CategoryChoice)
            If choice IsNot Nothing AndAlso choice.Id > 0 Then
                selectedCategoryId = choice.Id
            End If

            Dim book As New BookModel()
            book.BookID = _bookId
            book.BookCode = Me.txtCode.Text
            book.Title = Me.txtTitle.Text
            book.Author = Me.txtAuthor.Text
            book.ISBN = Me.txtIsbn.Text
            book.CategoryID = selectedCategoryId
            book.Price = price
            book.Stock = stock
            book.ProductType = ProductType.Buku

            Try
                Dim warning As String
                If _bookId > 0 Then
                    warning = _bookService.Update(book, _selectedCoverPath, _removeCover)
                Else
                    _bookService.Create(book, _selectedCoverPath)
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
                Me.lblError.Text = "Anda tidak memiliki akses untuk menyimpan data buku."
            Catch ex As IOException
                Me.lblError.Text = ex.Message
            Catch ex As Exception
                MessageBox.Show(Me, "Data buku gagal disimpan. Periksa koneksi database lalu coba lagi.",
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