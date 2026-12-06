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

    ''' <summary>Halaman manajemen pelanggan (FR-06) untuk Administrator.</summary>
    Public Class CtlCustomers

        Private ReadOnly _service As New CustomerService()
        Private _items As New List(Of CustomerModel)()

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

            Me.dgvCustomers.EnableHeadersVisualStyles = False
            Me.dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.AppBackground
            Me.dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor = UiTheme.SecondaryText
            Me.dgvCustomers.ColumnHeadersDefaultCellStyle.Font = UiTheme.FontLabel
            Me.dgvCustomers.ColumnHeadersDefaultCellStyle.SelectionBackColor = UiTheme.AppBackground
            Me.dgvCustomers.ColumnHeadersDefaultCellStyle.SelectionForeColor = UiTheme.SecondaryText

            Me.dgvCustomers.DefaultCellStyle.BackColor = UiTheme.Surface
            Me.dgvCustomers.DefaultCellStyle.ForeColor = UiTheme.PrimaryText
            Me.dgvCustomers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 238, 255)
            Me.dgvCustomers.DefaultCellStyle.SelectionForeColor = UiTheme.PrimaryText
            Me.dgvCustomers.DefaultCellStyle.Font = UiTheme.FontBody
            Me.dgvCustomers.DefaultCellStyle.Padding = New Padding(8, 0, 8, 0)
            Me.dgvCustomers.GridColor = UiTheme.BorderColor
            Me.dgvCustomers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 254)
        End Sub

        Private Sub CtlCustomers_Load(sender As Object, e As EventArgs) Handles Me.Load
            If DesignMode Then
                Return
            End If
            LoadData()
        End Sub

        Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
            Using dialog As New FrmCustomerEdit(Nothing)
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    LoadData()
                End If
            End Using
        End Sub

        Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
            Dim selected As CustomerModel = GetSelected()
            If selected Is Nothing Then
                Return
            End If

            Using dialog As New FrmCustomerEdit(selected)
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    LoadData()
                End If
            End Using
        End Sub

        Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
            Dim selected As CustomerModel = GetSelected()
            If selected Is Nothing Then
                Return
            End If

            Dim confirmation As DialogResult = MessageBox.Show(
                Me,
                "Hapus pelanggan """ & selected.CustomerName & """" & "?" &
                Environment.NewLine &
                "Tindakan ini tidak dapat dibatalkan. Pelanggan yang sudah memiliki transaksi tidak dapat dihapus.",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2)
            If confirmation <> DialogResult.Yes Then
                Return
            End If

            Try
                _service.Delete(selected.CustomerID)
                LoadData()
                MessageBox.Show(Me, "Pelanggan berhasil dihapus.", "Informasi",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As InvalidOperationException
                MessageBox.Show(Me, ex.Message, "Tidak Dapat Menghapus",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As UnauthorizedAccessException
                MessageBox.Show(Me, "Anda tidak memiliki akses untuk menghapus pelanggan.", "Akses Ditolak",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As Exception
                MessageBox.Show(Me, "Pelanggan gagal dihapus. Periksa koneksi database.", "Kesalahan",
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

        Private Sub dgvCustomers_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCustomers.CellDoubleClick
            If e.RowIndex >= 0 Then
                btnEdit.PerformClick()
            End If
        End Sub

        Private Sub dgvCustomers_SelectionChanged(sender As Object, e As EventArgs) Handles dgvCustomers.SelectionChanged
            Dim hasSelection As Boolean = Me.dgvCustomers.SelectedRows.Count > 0
            Me.btnEdit.Enabled = hasSelection
            Me.btnDelete.Enabled = hasSelection
        End Sub

        Private Sub LoadData()
            Dim term As String = Me.txtSearch.Text.Trim()
            Try
                ShowBusy("Memuat data pelanggan...")
                _items = _service.GetCustomers(term)
                FillGrid()

                If _items.Count = 0 Then
                    ShowState(If(term.Length = 0,
                                 "Belum ada pelanggan. Klik ""Tambah Pelanggan"" untuk menambahkan data pelanggan.",
                                 "Tidak ada pelanggan yang cocok dengan pencarian."),
                              UiTheme.SecondaryText)
                Else
                    Me.lblState.Visible = False
                End If
            Catch ex As UnauthorizedAccessException
                ShowState("Anda tidak memiliki akses ke modul pelanggan.", UiTheme.Danger)
                Me.dgvCustomers.Rows.Clear()
            Catch ex As Exception
                ShowState("Gagal memuat data pelanggan. Periksa koneksi database lalu coba lagi.", UiTheme.Danger)
                Me.dgvCustomers.Rows.Clear()
            Finally
                Me.dgvCustomers.Enabled = True
                Me.btnAdd.Enabled = True
                Me.btnSearch.Enabled = True
                Me.btnRefresh.Enabled = True
            End Try
        End Sub

        Private Sub FillGrid()
            Me.dgvCustomers.Rows.Clear()
            For Each item As CustomerModel In _items
                Dim index As Integer = Me.dgvCustomers.Rows.Add(
                    item.CustomerName,
                    If(String.IsNullOrEmpty(item.Phone), "-", item.Phone),
                    If(String.IsNullOrEmpty(item.Email), "-", item.Email),
                    If(String.IsNullOrEmpty(item.Address), "-", item.Address),
                    item.CustomerID)
                Me.dgvCustomers.Rows(index).Tag = item
            Next
            Me.dgvCustomers.ClearSelection()
            Me.btnEdit.Enabled = False
            Me.btnDelete.Enabled = False
        End Sub

        Private Sub ShowBusy(message As String)
            Me.lblState.ForeColor = UiTheme.SecondaryText
            Me.lblState.Text = message
            Me.lblState.Visible = True
            Me.lblState.BringToFront()
            Me.dgvCustomers.Enabled = False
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

        Private Function GetSelected() As CustomerModel
            If Me.dgvCustomers.SelectedRows.Count = 0 Then
                Return Nothing
            End If
            Return TryCast(Me.dgvCustomers.SelectedRows(0).Tag, CustomerModel)
        End Function

    End Class
