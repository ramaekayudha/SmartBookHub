Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Enums
Imports SmartBookHub.Helpers
Imports SmartBookHub.Helpers.Printing
Imports SmartBookHub.Models
Imports SmartBookHub.Services

''' <summary>
''' Halaman riwayat transaksi (FR-09). Read-only: daftar transaksi tersimpan,
''' filter kata kunci/rentang tanggal, dan rincian item transaksi terpilih.
''' Seluruh query dan validasi berada di TransactionHistoryService.
''' </summary>
Public Class CtlHistory

    Private ReadOnly _service As New TransactionHistoryService()
    Private _items As New List(Of TransactionHistoryModel)()
    Private _suspendSelection As Boolean
    Private _currentItem As TransactionHistoryModel
    Private _currentDetails As List(Of TransactionHistoryDetailModel)
    Private _currentTotals As CartTotalsModel

    Public Sub New()
        InitializeComponent()
        ApplyTheme()
    End Sub

    Private Sub ApplyTheme()
        UiTheme.StylePrimaryButton(Me.btnApply)
        UiTheme.StyleSecondaryButton(Me.btnReload)
        UiTheme.StyleSecondaryButton(Me.btnReset)
        UiTheme.StyleSecondaryButton(Me.btnPrintList)
        UiTheme.StyleSecondaryButton(Me.btnPrintDetail)

        StyleGrid(Me.dgvHistory)
        StyleGrid(Me.dgvDetails)
    End Sub

    Private Shared Sub StyleGrid(grid As DataGridView)
        grid.EnableHeadersVisualStyles = False
        grid.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.AppBackground
        grid.ColumnHeadersDefaultCellStyle.ForeColor = UiTheme.SecondaryText
        grid.ColumnHeadersDefaultCellStyle.Font = UiTheme.FontLabel
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = UiTheme.AppBackground
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = UiTheme.SecondaryText

        grid.DefaultCellStyle.BackColor = UiTheme.Surface
        grid.DefaultCellStyle.ForeColor = UiTheme.PrimaryText
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 238, 255)
        grid.DefaultCellStyle.SelectionForeColor = UiTheme.PrimaryText
        grid.DefaultCellStyle.Font = UiTheme.FontBody
        grid.DefaultCellStyle.Padding = New Padding(8, 0, 8, 0)
        grid.GridColor = UiTheme.BorderColor
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 254)
    End Sub

    Private Sub CtlHistory_Load(sender As Object, e As EventArgs) Handles Me.Load
        If DesignMode Then
            Return
        End If
        LoadHistory()
    End Sub

    Private Sub LoadHistory()
        Try
            SetBusy(True)

            Dim fromDate As DateTime? = Nothing
            If Me.dtpFrom.Checked Then
                fromDate = Me.dtpFrom.Value.Date
            End If
            Dim toDate As DateTime? = Nothing
            If Me.dtpTo.Checked Then
                toDate = Me.dtpTo.Value.Date
            End If

            _items = _service.GetHistory(Me.txtSearch.Text, fromDate, toDate)
            FillHistory()
        Catch ex As UnauthorizedAccessException
            _items = New List(Of TransactionHistoryModel)()
            FillHistory()
            ShowState("Anda tidak memiliki akses ke modul riwayat transaksi.", UiTheme.Danger)
            DisableFilters()
        Catch ex As ArgumentException
            MessageBox.Show(Me, ex.Message, "Filter Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            _items = New List(Of TransactionHistoryModel)()
            FillHistory()
            ShowState("Gagal memuat riwayat transaksi. Periksa koneksi database lalu coba lagi.", UiTheme.Danger)
            MessageBox.Show(Me, "Riwayat transaksi gagal dimuat. Periksa koneksi database.", "Kesalahan",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            SetBusy(False)
        End Try
    End Sub

    Private Sub FillHistory()
        _suspendSelection = True
        Try
            Me.dgvHistory.Rows.Clear()
            For Each item As TransactionHistoryModel In _items
                Dim index As Integer = Me.dgvHistory.Rows.Add(
                    TransactionHistoryService.FormatTransactionNumber(item.TransactionID),
                    Formatter.Tanggal(item.TransactionDate),
                    CustomerLabel(item.CustomerName),
                    EnumMap.PaymentToDb(item.PaymentMethod),
                    item.ItemCount.ToString(),
                    Formatter.Rupiah(item.TotalAmount))
                Me.dgvHistory.Rows(index).Tag = item
            Next
            Me.dgvHistory.ClearSelection()
        Finally
            _suspendSelection = False
        End Try

        If _items.Count = 0 Then
            ClearDetails()
            ShowState(EmptyStateText(), UiTheme.SecondaryText)
        Else
            Me.lblHistoryState.Visible = False
            Me.dgvHistory.CurrentCell = Me.dgvHistory.Rows(0).Cells(0)
            Me.dgvHistory.Rows(0).Selected = True
        End If
    End Sub

    Private Function EmptyStateText() As String
        If Me.txtSearch.Text.Trim().Length > 0 OrElse Me.dtpFrom.Checked OrElse Me.dtpTo.Checked Then
            Return "Tidak ada transaksi yang cocok dengan filter."
        End If
        Return "Belum ada transaksi tersimpan."
    End Function

    Private Shared Function CustomerLabel(name As String) As String
        Return Formatter.Pelanggan(name)
    End Function

    Private Sub ShowState(text As String, color As Color)
        Me.lblHistoryState.Text = text
        Me.lblHistoryState.ForeColor = color
        Me.lblHistoryState.Visible = True
        Me.lblHistoryState.BringToFront()
    End Sub

    Private Sub SetBusy(busy As Boolean)
        Me.UseWaitCursor = busy
        Me.btnApply.Enabled = Not busy
        Me.btnReload.Enabled = Not busy
        Me.btnReset.Enabled = Not busy
    End Sub

    Private Sub DisableFilters()
        Me.txtSearch.Enabled = False
        Me.dtpFrom.Enabled = False
        Me.dtpTo.Enabled = False
        Me.btnApply.Enabled = False
        Me.btnReload.Enabled = False
        Me.btnReset.Enabled = False
        Me.btnPrintList.Enabled = False
        Me.btnPrintDetail.Enabled = False
    End Sub

    Private Sub dgvHistory_SelectionChanged(sender As Object, e As EventArgs) Handles dgvHistory.SelectionChanged
        If _suspendSelection Then
            Return
        End If
        If Me.dgvHistory.SelectedRows.Count = 0 Then
            ClearDetails()
            Return
        End If
        Dim item As TransactionHistoryModel = TryCast(Me.dgvHistory.SelectedRows(0).Tag, TransactionHistoryModel)
        If item Is Nothing Then
            ClearDetails()
            Return
        End If
        ShowDetails(item)
    End Sub

    Private Sub ShowDetails(item As TransactionHistoryModel)
        Me.lblDetailMeta.Text = TransactionHistoryService.FormatTransactionNumber(item.TransactionID) &
            "   ·   " & Formatter.Tanggal(item.TransactionDate) &
            "   ·   " & CustomerLabel(item.CustomerName) &
            "   ·   " & EnumMap.PaymentToDb(item.PaymentMethod)

        Try
            Dim details As List(Of TransactionHistoryDetailModel) = _service.GetDetails(item.TransactionID)
            Dim totals As CartTotalsModel = _service.BuildTotals(item, details)

            Me.dgvDetails.Rows.Clear()
            For Each detail As TransactionHistoryDetailModel In details
                Me.dgvDetails.Rows.Add(
                    EnumMap.ProductTypeToDb(detail.ProductType),
                    DetailTitle(detail),
                    Formatter.Rupiah(detail.Price),
                    detail.Quantity.ToString(),
                    Formatter.Rupiah(detail.Subtotal))
            Next
            Me.lblDetailTotals.Text = "Subtotal: " & Formatter.Rupiah(totals.Subtotal) &
                "        PPN: " & Formatter.Rupiah(totals.Tax) &
                "        Total: " & Formatter.Rupiah(totals.Total)

            _currentItem = item
            _currentDetails = details
            _currentTotals = totals
            Me.btnPrintDetail.Enabled = True
        Catch ex As UnauthorizedAccessException
            ClearDetails()
            MessageBox.Show(Me, "Anda tidak memiliki akses ke detail transaksi.", "Akses Ditolak",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            ClearDetails()
            MessageBox.Show(Me, "Detail transaksi gagal dimuat. Periksa koneksi database.", "Kesalahan",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Shared Function DetailTitle(detail As TransactionHistoryDetailModel) As String
        Return Formatter.Produk(detail.ProductTitle, detail.ProductID)
    End Function

    Private Sub ClearDetails()
        _currentItem = Nothing
        _currentDetails = Nothing
        _currentTotals = Nothing
        Me.btnPrintDetail.Enabled = False
        Me.lblDetailMeta.Text = "Pilih transaksi untuk melihat detail."
        Me.lblDetailTotals.Text = ""
        Me.dgvDetails.Rows.Clear()
    End Sub

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
        LoadHistory()
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        LoadHistory()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Me.txtSearch.Clear()
        Me.dtpFrom.Checked = False
        Me.dtpTo.Checked = False
        LoadHistory()
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            LoadHistory()
        End If
    End Sub

    Private Sub btnPrintList_Click(sender As Object, e As EventArgs) Handles btnPrintList.Click
        If _items.Count = 0 Then
            MessageBox.Show(Me, "Tidak ada transaksi untuk dicetak pada filter saat ini.", "Cetak Riwayat",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim model As PrintDocumentModel = PrintModelFactory.CreateHistoryList(_items, FilterDescription(), DateTime.Now)
        Using document As New SmartBookHubPrintDocument(model)
            Dim result As PrintRunResult = PrintPreviewRunner.Run(document, Me)
            PrintResultPresenter.Show(Me, result)
        End Using
    End Sub

    Private Sub btnPrintDetail_Click(sender As Object, e As EventArgs) Handles btnPrintDetail.Click
        If _currentItem Is Nothing OrElse _currentDetails Is Nothing OrElse _currentTotals Is Nothing Then
            MessageBox.Show(Me, "Pilih transaksi terlebih dahulu untuk mencetak detail.", "Cetak Detail",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim model As PrintDocumentModel = PrintModelFactory.CreateTransactionDetail(
            _currentItem, _currentDetails, _currentTotals, DateTime.Now)
        Using document As New SmartBookHubPrintDocument(model)
            Dim result As PrintRunResult = PrintPreviewRunner.Run(document, Me)
            PrintResultPresenter.Show(Me, result)
        End Using
    End Sub

    Private Function FilterDescription() As String
        Dim parts As New List(Of String)()
        Dim term As String = Me.txtSearch.Text.Trim()
        If term.Length > 0 Then
            parts.Add("Kata kunci: " & term)
        End If
        If Me.dtpFrom.Checked Then
            parts.Add("Dari: " & Formatter.TanggalSaja(Me.dtpFrom.Value))
        End If
        If Me.dtpTo.Checked Then
            parts.Add("Sampai: " & Formatter.TanggalSaja(Me.dtpTo.Value))
        End If
        If parts.Count = 0 Then
            Return "Semua transaksi tersimpan"
        End If
        Return String.Join("  |  ", parts)
    End Function

End Class
