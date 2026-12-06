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

    ''' <summary>Halaman manajemen kategori (FR-03) untuk Administrator.</summary>
    Public Class CtlCategories

        Private ReadOnly _service As New CategoryService()
        Private _items As New List(Of CategoryModel)()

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

            Me.btnSearch.Text = "Cari"
            Me.btnEdit.Enabled = False
            Me.btnDelete.Enabled = False

            Me.dgvCategories.EnableHeadersVisualStyles = False
            Me.dgvCategories.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.AppBackground
            Me.dgvCategories.ColumnHeadersDefaultCellStyle.ForeColor = UiTheme.SecondaryText
            Me.dgvCategories.ColumnHeadersDefaultCellStyle.Font = UiTheme.FontLabel
            Me.dgvCategories.ColumnHeadersDefaultCellStyle.SelectionBackColor = UiTheme.AppBackground
            Me.dgvCategories.ColumnHeadersDefaultCellStyle.SelectionForeColor = UiTheme.SecondaryText

            Me.dgvCategories.DefaultCellStyle.BackColor = UiTheme.Surface
            Me.dgvCategories.DefaultCellStyle.ForeColor = UiTheme.PrimaryText
            Me.dgvCategories.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 238, 255)
            Me.dgvCategories.DefaultCellStyle.SelectionForeColor = UiTheme.PrimaryText
            Me.dgvCategories.DefaultCellStyle.Font = UiTheme.FontBody
            Me.dgvCategories.DefaultCellStyle.Padding = New Padding(8, 0, 8, 0)
            Me.dgvCategories.GridColor = UiTheme.BorderColor
            Me.dgvCategories.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 254)
        End Sub

        Private Sub CtlCategories_Load(sender As Object, e As EventArgs) Handles Me.Load
            If DesignMode Then
                Return
            End If
            LoadData()
        End Sub

        Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
            Using dialog As New FrmCategoryEdit(Nothing)
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    LoadData()
                End If
            End Using
        End Sub

        Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
            Dim selected As CategoryModel = GetSelected()
            If selected Is Nothing Then
                Return
            End If

            Using dialog As New FrmCategoryEdit(selected)
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    LoadData()
                End If
            End Using
        End Sub

        Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
            Dim selected As CategoryModel = GetSelected()
            If selected Is Nothing Then
                Return
            End If

            Dim confirmation As DialogResult = MessageBox.Show(
                Me,
                "Hapus kategori """ & selected.CategoryName & """? Tindakan ini tidak dapat dibatalkan.",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2)
            If confirmation <> DialogResult.Yes Then
                Return
            End If

            Try
                _service.Delete(selected.CategoryID)
                LoadData()
                MessageBox.Show(Me, "Kategori berhasil dihapus.", "Informasi",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As InvalidOperationException
                MessageBox.Show(Me, ex.Message, "Tidak Dapat Menghapus",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As UnauthorizedAccessException
                MessageBox.Show(Me, "Anda tidak memiliki akses untuk menghapus kategori.", "Akses Ditolak",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As Exception
                MessageBox.Show(Me, "Kategori gagal dihapus. Periksa koneksi database.", "Kesalahan",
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

        Private Sub dgvCategories_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCategories.CellDoubleClick
            If e.RowIndex >= 0 Then
                btnEdit.PerformClick()
            End If
        End Sub

        Private Sub dgvCategories_SelectionChanged(sender As Object, e As EventArgs) Handles dgvCategories.SelectionChanged
            Dim hasSelection As Boolean = Me.dgvCategories.SelectedRows.Count > 0
            Me.btnEdit.Enabled = hasSelection
            Me.btnDelete.Enabled = hasSelection
        End Sub

        Private Sub LoadData()
            Dim term As String = Me.txtSearch.Text.Trim()
            Try
                ShowBusy("Memuat data kategori...")
                _items = _service.GetCategories(term)
                FillGrid()

                If _items.Count = 0 Then
                    ShowState(If(term.Length = 0,
                                 "Belum ada kategori. Klik ""Tambah Kategori"" untuk membuat kategori pertama.",
                                 "Tidak ada kategori yang cocok dengan pencarian."),
                              UiTheme.SecondaryText)
                Else
                    Me.lblState.Visible = False
                End If
            Catch ex As UnauthorizedAccessException
                ShowState("Anda tidak memiliki akses ke modul kategori.", UiTheme.Danger)
                Me.dgvCategories.Rows.Clear()
            Catch ex As Exception
                ShowState("Gagal memuat data kategori. Periksa koneksi database lalu coba lagi.", UiTheme.Danger)
                Me.dgvCategories.Rows.Clear()
            Finally
                Me.dgvCategories.Enabled = True
                Me.btnAdd.Enabled = True
                Me.btnSearch.Enabled = True
                Me.btnRefresh.Enabled = True
            End Try
        End Sub

        Private Sub FillGrid()
            Me.dgvCategories.Rows.Clear()
            For Each item As CategoryModel In _items
                Dim index As Integer = Me.dgvCategories.Rows.Add(item.CategoryName, item.CategoryID)
                Me.dgvCategories.Rows(index).Tag = item
            Next
            Me.dgvCategories.ClearSelection()
            Me.btnEdit.Enabled = False
            Me.btnDelete.Enabled = False
        End Sub

        Private Sub ShowBusy(message As String)
            Me.lblState.ForeColor = UiTheme.SecondaryText
            Me.lblState.Text = message
            Me.lblState.Visible = True
            Me.lblState.BringToFront()
            Me.dgvCategories.Enabled = False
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

        Private Function GetSelected() As CategoryModel
            If Me.dgvCategories.SelectedRows.Count = 0 Then
                Return Nothing
            End If
            Return TryCast(Me.dgvCategories.SelectedRows(0).Tag, CategoryModel)
        End Function

    End Class