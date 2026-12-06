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

    ''' <summary>Halaman manajemen buku fisik (FR-04) untuk Administrator.</summary>
    Public Class CtlBooks

        Private ReadOnly _service As New BookService()
        Private _items As New List(Of BookModel)()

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
            Me.colStock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

            Me.dgvBooks.EnableHeadersVisualStyles = False
            Me.dgvBooks.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.AppBackground
            Me.dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor = UiTheme.SecondaryText
            Me.dgvBooks.ColumnHeadersDefaultCellStyle.Font = UiTheme.FontLabel
            Me.dgvBooks.ColumnHeadersDefaultCellStyle.SelectionBackColor = UiTheme.AppBackground
            Me.dgvBooks.ColumnHeadersDefaultCellStyle.SelectionForeColor = UiTheme.SecondaryText

            Me.dgvBooks.DefaultCellStyle.BackColor = UiTheme.Surface
            Me.dgvBooks.DefaultCellStyle.ForeColor = UiTheme.PrimaryText
            Me.dgvBooks.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 238, 255)
            Me.dgvBooks.DefaultCellStyle.SelectionForeColor = UiTheme.PrimaryText
            Me.dgvBooks.DefaultCellStyle.Font = UiTheme.FontBody
            Me.dgvBooks.DefaultCellStyle.Padding = New Padding(8, 0, 8, 0)
            Me.dgvBooks.GridColor = UiTheme.BorderColor
            Me.dgvBooks.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 254)
        End Sub

        Private Sub CtlBooks_Load(sender As Object, e As EventArgs) Handles Me.Load
            If DesignMode Then
                Return
            End If
            LoadData()
        End Sub

        Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
            Using dialog As New FrmBookEdit(Nothing)
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    LoadData()
                End If
            End Using
        End Sub

        Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
            Dim selected As BookModel = GetSelected()
            If selected Is Nothing Then
                Return
            End If

            Using dialog As New FrmBookEdit(selected)
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    LoadData()
                End If
            End Using
        End Sub

        Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
            Dim selected As BookModel = GetSelected()
            If selected Is Nothing Then
                Return
            End If

            Dim confirmation As DialogResult = MessageBox.Show(
                Me,
                "Hapus buku """ & selected.Title & """ (" & selected.BookCode & ")?" &
                Environment.NewLine & "Tindakan ini tidak dapat dibatalkan.",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2)
            If confirmation <> DialogResult.Yes Then
                Return
            End If

            Try
                Dim warning As String = _service.Delete(selected.BookID)
                LoadData()
                If String.IsNullOrEmpty(warning) Then
                    MessageBox.Show(Me, "Buku berhasil dihapus.", "Informasi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show(Me, warning, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As InvalidOperationException
                MessageBox.Show(Me, ex.Message, "Tidak Dapat Menghapus",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As UnauthorizedAccessException
                MessageBox.Show(Me, "Anda tidak memiliki akses untuk menghapus buku.", "Akses Ditolak",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As Exception
                MessageBox.Show(Me, "Buku gagal dihapus. Periksa koneksi database.", "Kesalahan",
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

        Private Sub dgvBooks_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBooks.CellDoubleClick
            If e.RowIndex >= 0 Then
                btnEdit.PerformClick()
            End If
        End Sub

        Private Sub dgvBooks_SelectionChanged(sender As Object, e As EventArgs) Handles dgvBooks.SelectionChanged
            Dim hasSelection As Boolean = Me.dgvBooks.SelectedRows.Count > 0
            Me.btnEdit.Enabled = hasSelection
            Me.btnDelete.Enabled = hasSelection
        End Sub

        Private Sub LoadData()
            Dim term As String = Me.txtSearch.Text.Trim()
            Try
                ShowBusy("Memuat data buku...")
                _items = _service.GetBooks(term)
                FillGrid()

                If _items.Count = 0 Then
                    ShowState(If(term.Length = 0,
                                 "Belum ada buku. Klik ""Tambah Buku"" untuk menambahkan data buku.",
                                 "Tidak ada buku yang cocok dengan pencarian."),
                              UiTheme.SecondaryText)
                Else
                    Me.lblState.Visible = False
                End If
            Catch ex As UnauthorizedAccessException
                ShowState("Anda tidak memiliki akses ke modul buku.", UiTheme.Danger)
                Me.dgvBooks.Rows.Clear()
            Catch ex As Exception
                ShowState("Gagal memuat data buku. Periksa koneksi database lalu coba lagi.", UiTheme.Danger)
                Me.dgvBooks.Rows.Clear()
            Finally
                Me.dgvBooks.Enabled = True
                Me.btnAdd.Enabled = True
                Me.btnSearch.Enabled = True
                Me.btnRefresh.Enabled = True
            End Try
        End Sub

        Private Sub FillGrid()
            Me.dgvBooks.Rows.Clear()
            For Each item As BookModel In _items
                Dim categoryName As String = If(String.IsNullOrEmpty(item.CategoryName), "-", item.CategoryName)
                Dim index As Integer = Me.dgvBooks.Rows.Add(
                    item.BookCode, item.Title, categoryName, Formatter.Rupiah(item.Price), item.Stock, item.BookID)
                Me.dgvBooks.Rows(index).Tag = item
            Next
            Me.dgvBooks.ClearSelection()
            Me.btnEdit.Enabled = False
            Me.btnDelete.Enabled = False
        End Sub

        Private Sub ShowBusy(message As String)
            Me.lblState.ForeColor = UiTheme.SecondaryText
            Me.lblState.Text = message
            Me.lblState.Visible = True
            Me.lblState.BringToFront()
            Me.dgvBooks.Enabled = False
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

        Private Function GetSelected() As BookModel
            If Me.dgvBooks.SelectedRows.Count = 0 Then
                Return Nothing
            End If
            Return TryCast(Me.dgvBooks.SelectedRows(0).Tag, BookModel)
        End Function

    End Class