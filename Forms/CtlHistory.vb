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
    Private _appliedFilter As New HistoryFilterSnapshot(String.Empty, Nothing, Nothing)
    Private _rootLayout As TableLayoutPanel
    Private _historyGridHost As Panel
    Private _filterFlow As FlowLayoutPanel

    Public Sub New()
        InitializeComponent()
        BuildResponsiveLayout()
        ApplyTheme()
    End Sub

    Private Sub BuildResponsiveLayout()
        Me.pnlHeader.SuspendLayout()
        Me.pnlHeader.Controls.Clear()
        Me.pnlHeader.Dock = DockStyle.Top
        Me.pnlHeader.AutoSize = True
        Me.pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Me.pnlHeader.Padding = New Padding(12, 8, 12, 4)

        Dim headerFlow As New FlowLayoutPanel() With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .Dock = DockStyle.Top,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = True,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        Dim headerText As New TableLayoutPanel() With {
            .ColumnCount = 1,
            .RowCount = 2,
            .Size = New Size(560, 72),
            .Margin = New Padding(0, 0, 12, 0),
            .Padding = New Padding(0)
        }
        headerText.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        headerText.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        Me.lblHeading.AutoSize = False
        Me.lblHeading.Dock = DockStyle.Fill
        Me.lblHeading.TextAlign = ContentAlignment.MiddleLeft
        Me.lblDescription.AutoSize = False
        Me.lblDescription.Dock = DockStyle.Fill
        Me.lblDescription.TextAlign = ContentAlignment.MiddleLeft
        Me.lblDescription.AutoEllipsis = False
        headerText.Controls.Add(Me.lblHeading, 0, 0)
        headerText.Controls.Add(Me.lblDescription, 0, 1)

        Dim headerActions As New FlowLayoutPanel() With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = False,
            .Margin = New Padding(0, 4, 0, 0),
            .Padding = New Padding(0)
        }
        Me.btnPrintList.Size = New Size(132, 36)
        Me.btnPrintList.Margin = New Padding(0, 0, 8, 0)
        Me.btnReload.Size = New Size(132, 36)
        Me.btnReload.Margin = New Padding(0)
        headerActions.Controls.Add(Me.btnPrintList)
        headerActions.Controls.Add(Me.btnReload)
        headerFlow.Controls.Add(headerText)
        headerFlow.Controls.Add(headerActions)
        Me.pnlHeader.Controls.Add(headerFlow)
        Me.pnlHeader.ResumeLayout(False)

        Me.pnlFilters.SuspendLayout()
        Me.pnlFilters.Controls.Clear()
        Me.pnlFilters.Dock = DockStyle.Top
        Me.pnlFilters.AutoSize = True
        Me.pnlFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Me.pnlFilters.Padding = New Padding(12, 8, 12, 8)
        _filterFlow = New FlowLayoutPanel() With {
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .Dock = DockStyle.Top,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = True,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        _filterFlow.Controls.Add(CreateFilterField(Me.lblSearch, Me.txtSearch, 300))
        _filterFlow.Controls.Add(CreateFilterField(Me.lblFrom, Me.dtpFrom, 214))
        _filterFlow.Controls.Add(CreateFilterField(Me.lblTo, Me.dtpTo, 224))
        Me.btnApply.Size = New Size(136, 34)
        Me.btnApply.Margin = New Padding(0, 0, 8, 0)
        Me.btnReset.Size = New Size(88, 34)
        Me.btnReset.Margin = New Padding(0)
        _filterFlow.Controls.Add(Me.btnApply)
        _filterFlow.Controls.Add(Me.btnReset)
        Me.pnlFilters.Controls.Add(_filterFlow)
        Me.pnlFilters.ResumeLayout(False)

        _historyGridHost = New Panel() With {
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 0, 0, 10),
            .BackColor = UiTheme.Surface
        }
        Me.dgvHistory.Dock = DockStyle.Fill
        Me.lblHistoryState.Dock = DockStyle.Fill
        _historyGridHost.Controls.Add(Me.dgvHistory)
        _historyGridHost.Controls.Add(Me.lblHistoryState)
        Me.lblHistoryState.BringToFront()

        Me.pnlDetail.SuspendLayout()
        Me.pnlDetail.Controls.Clear()
        Me.pnlDetail.Dock = DockStyle.Fill
        Me.pnlDetail.Padding = New Padding(0)
        Dim detailLayout As New TableLayoutPanel() With {
            .ColumnCount = 1,
            .RowCount = 3,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        detailLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        detailLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 78.0F))
        detailLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        detailLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 42.0F))

        Me.pnlDetailHeader.Controls.Clear()
        Me.pnlDetailHeader.Dock = DockStyle.Fill
        Me.pnlDetailHeader.Padding = New Padding(8, 4, 8, 4)
        Dim detailHeaderLayout As New TableLayoutPanel() With {
            .ColumnCount = 2,
            .RowCount = 1,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        detailHeaderLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        detailHeaderLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 148.0F))
        detailHeaderLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        Dim detailText As New TableLayoutPanel() With {
            .ColumnCount = 1,
            .RowCount = 2,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 0, 8, 0),
            .Padding = New Padding(0)
        }
        detailText.RowStyles.Add(New RowStyle(SizeType.Absolute, 28.0F))
        detailText.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        detailText.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        Me.lblDetailTitle.AutoSize = False
        Me.lblDetailTitle.Dock = DockStyle.Fill
        Me.lblDetailTitle.TextAlign = ContentAlignment.MiddleLeft
        Me.lblDetailMeta.AutoSize = False
        Me.lblDetailMeta.Dock = DockStyle.Fill
        Me.lblDetailMeta.AutoEllipsis = False
        Me.lblDetailMeta.TextAlign = ContentAlignment.MiddleLeft
        detailText.Controls.Add(Me.lblDetailTitle, 0, 0)
        detailText.Controls.Add(Me.lblDetailMeta, 0, 1)
        Me.btnPrintDetail.Dock = DockStyle.Fill
        Me.btnPrintDetail.Margin = New Padding(0, 8, 0, 4)
        detailHeaderLayout.Controls.Add(detailText, 0, 0)
        detailHeaderLayout.Controls.Add(Me.btnPrintDetail, 1, 0)
        Me.pnlDetailHeader.Controls.Add(detailHeaderLayout)

        Me.pnlDetailFooter.Controls.Clear()
        Me.pnlDetailFooter.Dock = DockStyle.Fill
        Me.lblDetailTotals.Dock = DockStyle.Fill
        Me.lblDetailTotals.AutoEllipsis = False
        Me.pnlDetailFooter.Controls.Add(Me.lblDetailTotals)
        Me.dgvDetails.Dock = DockStyle.Fill
        detailLayout.Controls.Add(Me.pnlDetailHeader, 0, 0)
        detailLayout.Controls.Add(Me.dgvDetails, 0, 1)
        detailLayout.Controls.Add(Me.pnlDetailFooter, 0, 2)
        Me.pnlDetail.Controls.Add(detailLayout)
        Me.pnlDetail.ResumeLayout(False)

        _rootLayout = New TableLayoutPanel() With {
            .ColumnCount = 1,
            .RowCount = 4,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0),
            .Padding = New Padding(8)
        }
        _rootLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        _rootLayout.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        _rootLayout.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        _rootLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 46.0F))
        _rootLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 54.0F))
        _rootLayout.Controls.Add(Me.pnlHeader, 0, 0)
        _rootLayout.Controls.Add(Me.pnlFilters, 0, 1)
        _rootLayout.Controls.Add(_historyGridHost, 0, 2)
        _rootLayout.Controls.Add(Me.pnlDetail, 0, 3)

        Me.Controls.Clear()
        Me.Controls.Add(_rootLayout)
    End Sub

    Private Shared Function CreateFilterField(caption As Label,
                                              editor As Control,
                                              preferredWidth As Integer) As TableLayoutPanel
        Dim field As New TableLayoutPanel() With {
            .ColumnCount = 2,
            .RowCount = 1,
            .Size = New Size(preferredWidth, 36),
            .MinimumSize = New Size(190, 36),
            .Margin = New Padding(0, 0, 10, 6),
            .Padding = New Padding(0)
        }
        field.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        field.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        field.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        caption.AutoSize = True
        caption.Anchor = AnchorStyles.Left
        caption.Margin = New Padding(0, 0, 8, 0)
        editor.Dock = DockStyle.Fill
        editor.Margin = New Padding(0, 2, 0, 2)
        field.Controls.Add(caption, 0, 0)
        field.Controls.Add(editor, 1, 0)
        Return field
    End Function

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

            Dim filter As HistoryFilterSnapshot = CurrentFilterSnapshot()

            Dim items As List(Of TransactionHistoryModel) =
                _service.GetHistory(filter.Keyword, filter.FromDate, filter.ToDate)

            _items = items
            _appliedFilter = filter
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

    ''' <summary>
    ''' Snapshot kontrol filter saat ini; baru dianggap "diterapkan" setelah
    ''' pemuatan data berhasil.
    ''' </summary>
    Private Function CurrentFilterSnapshot() As HistoryFilterSnapshot
        Dim fromDate As DateTime? = Nothing
        If Me.dtpFrom.Checked Then
            fromDate = Me.dtpFrom.Value.Date
        End If
        Dim toDate As DateTime? = Nothing
        If Me.dtpTo.Checked Then
            toDate = Me.dtpTo.Value.Date
        End If
        Return New HistoryFilterSnapshot(Me.txtSearch.Text, fromDate, toDate)
    End Function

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
        If _appliedFilter.IsFiltered Then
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
        Return _appliedFilter.Describe()
    End Function

End Class
