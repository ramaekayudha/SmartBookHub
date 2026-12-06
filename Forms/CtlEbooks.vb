Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Services
Imports SmartBookHub.Storage

    ''' <summary>Halaman manajemen ebook (FR-05) untuk Administrator.</summary>
    Public Class CtlEbooks

        Private ReadOnly _service As New EbookService()
        Private ReadOnly _coverStorage As New CoverStorageService()
        Private ReadOnly _pdfStorage As New EbookStorageService()
        Private _items As New List(Of EbookModel)()

        Public Sub New()
            InitializeComponent()
            ApplyTheme()
        End Sub

        Private Sub ApplyTheme()
            UiTheme.StylePrimaryButton(Me.btnAdd)
            UiTheme.StyleSecondaryButton(Me.btnSearch)
            UiTheme.StyleSecondaryButton(Me.btnRefresh)
            UiTheme.StyleSecondaryButton(Me.btnEdit)
            UiTheme.StyleSecondaryButton(Me.btnDelete)

            Me.btnEdit.Enabled = False
            Me.btnDelete.Enabled = False

            Me.colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            Me.colPdf.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            Me.colCover.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            Me.dgvEbooks.EnableHeadersVisualStyles = False
            Me.dgvEbooks.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.AppBackground
            Me.dgvEbooks.ColumnHeadersDefaultCellStyle.ForeColor = UiTheme.SecondaryText
            Me.dgvEbooks.ColumnHeadersDefaultCellStyle.Font = UiTheme.FontLabel
            Me.dgvEbooks.ColumnHeadersDefaultCellStyle.SelectionBackColor = UiTheme.AppBackground
            Me.dgvEbooks.ColumnHeadersDefaultCellStyle.SelectionForeColor = UiTheme.SecondaryText

            Me.dgvEbooks.DefaultCellStyle.BackColor = UiTheme.Surface
            Me.dgvEbooks.DefaultCellStyle.ForeColor = UiTheme.PrimaryText
            Me.dgvEbooks.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 238, 255)
            Me.dgvEbooks.DefaultCellStyle.SelectionForeColor = UiTheme.PrimaryText
            Me.dgvEbooks.DefaultCellStyle.Font = UiTheme.FontBody
            Me.dgvEbooks.DefaultCellStyle.Padding = New Padding(8, 0, 8, 0)
            Me.dgvEbooks.GridColor = UiTheme.BorderColor
            Me.dgvEbooks.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 254)
        End Sub

        Private Sub CtlEbooks_Load(sender As Object, e As EventArgs) Handles Me.Load
            If DesignMode Then
                Return
            End If
            LoadData()
        End Sub

        Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
            Using dialog As New FrmEbookEdit(Nothing)
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    LoadData()
                End If
            End Using
        End Sub

        Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
            Dim selected As EbookModel = GetSelected()
            If selected Is Nothing Then
                Return
            End If

            Using dialog As New FrmEbookEdit(selected)
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    LoadData()
                End If
            End Using
        End Sub

        Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
            Dim selected As EbookModel = GetSelected()
            If selected Is Nothing Then
                Return
            End If

            Dim confirmation As DialogResult = MessageBox.Show(
                Me,
                "Hapus ebook """ & selected.Title & """ (" & selected.EbookCode & ")?" &
                Environment.NewLine & "File cover dan PDF terkait juga akan dibersihkan bila tidak dipakai data lain.",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2)
            If confirmation <> DialogResult.Yes Then
                Return
            End If

            Try
                Dim warning As String = _service.Delete(selected.EbookID)
                LoadData()
                If String.IsNullOrEmpty(warning) Then
                    MessageBox.Show(Me, "Ebook berhasil dihapus.", "Informasi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show(Me, warning, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As InvalidOperationException
                MessageBox.Show(Me, ex.Message, "Tidak Dapat Menghapus",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As UnauthorizedAccessException
                MessageBox.Show(Me, "Anda tidak memiliki akses untuk menghapus ebook.", "Akses Ditolak",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As Exception
                MessageBox.Show(Me, "Ebook gagal dihapus. Periksa koneksi database.", "Kesalahan",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
            LoadData()
        End Sub

        Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            Me.txtSearch.Clear()
            LoadData()
        End Sub

        Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                LoadData()
            End If
        End Sub

        Private Sub dgvEbooks_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEbooks.CellDoubleClick
            If e.RowIndex >= 0 Then
                ShowDetail()
            End If
        End Sub

        Private Sub dgvEbooks_SelectionChanged(sender As Object, e As EventArgs) Handles dgvEbooks.SelectionChanged
            Dim hasSelection As Boolean = Me.dgvEbooks.SelectedRows.Count > 0
            Me.btnEdit.Enabled = hasSelection
            Me.btnDelete.Enabled = hasSelection
        End Sub

        Private Sub ShowDetail()
            Dim selected As EbookModel = GetSelected()
            If selected Is Nothing Then
                Return
            End If
            Using dialog As New FrmEbookDetail(selected, _coverStorage, _pdfStorage, _service)
                dialog.ShowDialog(Me)
            End Using
        End Sub

        Private Sub LoadData()
            Dim term As String = Me.txtSearch.Text.Trim()
            Try
                ShowBusy("Memuat data ebook...")
                _items = _service.GetEbooks(term)
                FillGrid()

                If _items.Count = 0 Then
                    ShowState(If(term.Length = 0,
                                 "Belum ada ebook. Klik ""Tambah Ebook"" untuk menambahkan data ebook.",
                                 "Tidak ada ebook yang cocok dengan pencarian."),
                              UiTheme.SecondaryText)
                Else
                    Me.lblState.Visible = False
                End If
            Catch ex As UnauthorizedAccessException
                ShowState("Anda tidak memiliki akses ke modul ebook.", UiTheme.Danger)
                Me.dgvEbooks.Rows.Clear()
            Catch ex As Exception
                ShowState("Gagal memuat data ebook. Periksa koneksi database lalu coba lagi.", UiTheme.Danger)
                Me.dgvEbooks.Rows.Clear()
            Finally
                Me.dgvEbooks.Enabled = True
                Me.btnAdd.Enabled = True
                Me.btnSearch.Enabled = True
                Me.btnRefresh.Enabled = True
            End Try
        End Sub

        Private Sub FillGrid()
            Me.dgvEbooks.Rows.Clear()
            For Each item As EbookModel In _items
                Dim categoryName As String = If(String.IsNullOrEmpty(item.CategoryName), "-", item.CategoryName)
                Dim pdfStatus As String = If(_pdfStorage.PdfFileExists(item.PdfPath), "Ada", "Tidak ada")
                Dim coverStatus As String = If(_coverStorage.CoverFileExists(item.CoverPath), "Ada", "Tidak ada")
                Dim index As Integer = Me.dgvEbooks.Rows.Add(
                    item.EbookCode, item.Title, If(item.Author, "-"), categoryName,
                    Formatter.Rupiah(item.Price), pdfStatus, coverStatus, item.EbookID)
                Me.dgvEbooks.Rows(index).Tag = item
                If pdfStatus <> "Ada" Then
                    Me.dgvEbooks.Rows(index).Cells(5).Style.ForeColor = UiTheme.Warning
                End If
                If coverStatus <> "Ada" Then
                    Me.dgvEbooks.Rows(index).Cells(6).Style.ForeColor = UiTheme.SecondaryText
                End If
            Next
            Me.dgvEbooks.ClearSelection()
            Me.btnEdit.Enabled = False
            Me.btnDelete.Enabled = False
        End Sub

        Private Sub ShowBusy(message As String)
            Me.lblState.ForeColor = UiTheme.SecondaryText
            Me.lblState.Text = message
            Me.lblState.Visible = True
            Me.lblState.BringToFront()
            Me.dgvEbooks.Enabled = False
            Me.btnAdd.Enabled = False
            Me.btnSearch.Enabled = False
            Me.btnRefresh.Enabled = False
            Me.Refresh()
        End Sub

        Private Sub ShowState(message As String, color As Color)
            Me.lblState.ForeColor = color
            Me.lblState.Text = message
            Me.lblState.Visible = True
            Me.lblState.BringToFront()
        End Sub

        Private Function GetSelected() As EbookModel
            If Me.dgvEbooks.SelectedRows.Count = 0 Then
                Return Nothing
            End If
            Return TryCast(Me.dgvEbooks.SelectedRows(0).Tag, EbookModel)
        End Function

    End Class
