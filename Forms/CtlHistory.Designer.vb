Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class CtlHistory
    Inherits UserControl

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblHeading As Label
    Friend WithEvents lblDescription As Label
    Friend WithEvents btnReload As Button
    Friend WithEvents btnPrintList As Button
    Friend WithEvents pnlFilters As Panel
    Friend WithEvents lblSearch As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents lblFrom As Label
    Friend WithEvents dtpFrom As DateTimePicker
    Friend WithEvents lblTo As Label
    Friend WithEvents dtpTo As DateTimePicker
    Friend WithEvents btnApply As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents dgvHistory As DataGridView
    Friend WithEvents colHisNumber As DataGridViewTextBoxColumn
    Friend WithEvents colHisDate As DataGridViewTextBoxColumn
    Friend WithEvents colHisCustomer As DataGridViewTextBoxColumn
    Friend WithEvents colHisPayment As DataGridViewTextBoxColumn
    Friend WithEvents colHisItems As DataGridViewTextBoxColumn
    Friend WithEvents colHisTotal As DataGridViewTextBoxColumn
    Friend WithEvents lblHistoryState As Label
    Friend WithEvents pnlDetail As Panel
    Friend WithEvents pnlDetailHeader As Panel
    Friend WithEvents lblDetailTitle As Label
    Friend WithEvents lblDetailMeta As Label
    Friend WithEvents btnPrintDetail As Button
    Friend WithEvents pnlDetailFooter As Panel
    Friend WithEvents lblDetailTotals As Label
    Friend WithEvents dgvDetails As DataGridView
    Friend WithEvents colDetType As DataGridViewTextBoxColumn
    Friend WithEvents colDetTitle As DataGridViewTextBoxColumn
    Friend WithEvents colDetPrice As DataGridViewTextBoxColumn
    Friend WithEvents colDetQty As DataGridViewTextBoxColumn
    Friend WithEvents colDetSubtotal As DataGridViewTextBoxColumn

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlHeader = New Panel()
        Me.lblHeading = New Label()
        Me.lblDescription = New Label()
        Me.btnReload = New Button()
        Me.btnPrintList = New Button()
        Me.pnlFilters = New Panel()
        Me.lblSearch = New Label()
        Me.txtSearch = New TextBox()
        Me.lblFrom = New Label()
        Me.dtpFrom = New DateTimePicker()
        Me.lblTo = New Label()
        Me.dtpTo = New DateTimePicker()
        Me.btnApply = New Button()
        Me.btnReset = New Button()
        Me.dgvHistory = New DataGridView()
        Me.colHisNumber = New DataGridViewTextBoxColumn()
        Me.colHisDate = New DataGridViewTextBoxColumn()
        Me.colHisCustomer = New DataGridViewTextBoxColumn()
        Me.colHisPayment = New DataGridViewTextBoxColumn()
        Me.colHisItems = New DataGridViewTextBoxColumn()
        Me.colHisTotal = New DataGridViewTextBoxColumn()
        Me.lblHistoryState = New Label()
        Me.pnlDetail = New Panel()
        Me.pnlDetailHeader = New Panel()
        Me.lblDetailTitle = New Label()
        Me.lblDetailMeta = New Label()
        Me.btnPrintDetail = New Button()
        Me.pnlDetailFooter = New Panel()
        Me.lblDetailTotals = New Label()
        Me.dgvDetails = New DataGridView()
        Me.colDetType = New DataGridViewTextBoxColumn()
        Me.colDetTitle = New DataGridViewTextBoxColumn()
        Me.colDetPrice = New DataGridViewTextBoxColumn()
        Me.colDetQty = New DataGridViewTextBoxColumn()
        Me.colDetSubtotal = New DataGridViewTextBoxColumn()
        Me.pnlHeader.SuspendLayout()
        Me.pnlFilters.SuspendLayout()
        CType(Me.dgvHistory, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDetail.SuspendLayout()
        Me.pnlDetailHeader.SuspendLayout()
        Me.pnlDetailFooter.SuspendLayout()
        CType(Me.dgvDetails, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' pnlHeader
        '
        Me.pnlHeader.BackColor = UiTheme.AppBackground
        Me.pnlHeader.Controls.Add(Me.lblHeading)
        Me.pnlHeader.Controls.Add(Me.lblDescription)
        Me.pnlHeader.Controls.Add(Me.btnReload)
        Me.pnlHeader.Controls.Add(Me.btnPrintList)
        Me.pnlHeader.Dock = DockStyle.Top
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New Size(900, 84)
        '
        ' lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.Font = UiTheme.FontTitle
        Me.lblHeading.ForeColor = UiTheme.PrimaryText
        Me.lblHeading.Location = New Point(0, 0)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New Size(250, 37)
        Me.lblHeading.Text = "Riwayat Transaksi"
        '
        ' lblDescription
        '
        Me.lblDescription.AutoSize = True
        Me.lblDescription.Font = UiTheme.FontBody
        Me.lblDescription.ForeColor = UiTheme.SecondaryText
        Me.lblDescription.Location = New Point(2, 44)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New Size(620, 17)
        Me.lblDescription.Text = "Telusuri transaksi tersimpan beserta pelanggan, metode pembayaran, dan rincian item."
        '
        ' btnReload
        '
        Me.btnReload.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnReload.Location = New Point(760, 12)
        Me.btnReload.Name = "btnReload"
        Me.btnReload.Size = New Size(120, 32)
        Me.btnReload.TabIndex = 0
        Me.btnReload.Text = "Muat Ulang"
        '
        ' btnPrintList
        '
        Me.btnPrintList.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnPrintList.Location = New Point(626, 12)
        Me.btnPrintList.Name = "btnPrintList"
        Me.btnPrintList.Size = New Size(120, 32)
        Me.btnPrintList.TabIndex = 1
        Me.btnPrintList.Text = "Cetak Daftar"
        '
        ' pnlFilters
        '
        Me.pnlFilters.BackColor = UiTheme.Surface
        Me.pnlFilters.Controls.Add(Me.lblSearch)
        Me.pnlFilters.Controls.Add(Me.txtSearch)
        Me.pnlFilters.Controls.Add(Me.lblFrom)
        Me.pnlFilters.Controls.Add(Me.dtpFrom)
        Me.pnlFilters.Controls.Add(Me.lblTo)
        Me.pnlFilters.Controls.Add(Me.dtpTo)
        Me.pnlFilters.Controls.Add(Me.btnApply)
        Me.pnlFilters.Controls.Add(Me.btnReset)
        Me.pnlFilters.Dock = DockStyle.Top
        Me.pnlFilters.Name = "pnlFilters"
        Me.pnlFilters.Size = New Size(900, 62)
        '
        ' lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Font = UiTheme.FontBody
        Me.lblSearch.ForeColor = UiTheme.SecondaryText
        Me.lblSearch.Location = New Point(0, 19)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New Size(33, 17)
        Me.lblSearch.Text = "Cari"
        '
        ' txtSearch
        '
        Me.txtSearch.Font = UiTheme.FontBody
        Me.txtSearch.Location = New Point(38, 15)
        Me.txtSearch.MaxLength = 100
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New Size(240, 25)
        Me.txtSearch.TabIndex = 1
        '
        ' lblFrom
        '
        Me.lblFrom.AutoSize = True
        Me.lblFrom.Font = UiTheme.FontBody
        Me.lblFrom.ForeColor = UiTheme.SecondaryText
        Me.lblFrom.Location = New Point(292, 19)
        Me.lblFrom.Name = "lblFrom"
        Me.lblFrom.Size = New Size(31, 17)
        Me.lblFrom.Text = "Dari"
        '
        ' dtpFrom
        '
        Me.dtpFrom.Font = UiTheme.FontBody
        Me.dtpFrom.Format = DateTimePickerFormat.Short
        Me.dtpFrom.Location = New Point(330, 15)
        Me.dtpFrom.Name = "dtpFrom"
        Me.dtpFrom.ShowCheckBox = True
        Me.dtpFrom.Size = New Size(130, 25)
        Me.dtpFrom.TabIndex = 2
        Me.dtpFrom.Checked = False
        '
        ' lblTo
        '
        Me.lblTo.AutoSize = True
        Me.lblTo.Font = UiTheme.FontBody
        Me.lblTo.ForeColor = UiTheme.SecondaryText
        Me.lblTo.Location = New Point(472, 19)
        Me.lblTo.Name = "lblTo"
        Me.lblTo.Size = New Size(45, 17)
        Me.lblTo.Text = "Sampai"
        '
        ' dtpTo
        '
        Me.dtpTo.Font = UiTheme.FontBody
        Me.dtpTo.Format = DateTimePickerFormat.Short
        Me.dtpTo.Location = New Point(522, 15)
        Me.dtpTo.Name = "dtpTo"
        Me.dtpTo.ShowCheckBox = True
        Me.dtpTo.Size = New Size(130, 25)
        Me.dtpTo.TabIndex = 3
        Me.dtpTo.Checked = False
        '
        ' btnApply
        '
        Me.btnApply.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnApply.Location = New Point(664, 12)
        Me.btnApply.Name = "btnApply"
        Me.btnApply.Size = New Size(110, 32)
        Me.btnApply.TabIndex = 4
        Me.btnApply.Text = "Terapkan Filter"
        '
        ' btnReset
        '
        Me.btnReset.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnReset.Location = New Point(786, 12)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New Size(94, 32)
        Me.btnReset.TabIndex = 5
        Me.btnReset.Text = "Reset"
        '
        ' dgvHistory
        '
        Me.dgvHistory.AllowUserToAddRows = False
        Me.dgvHistory.AllowUserToDeleteRows = False
        Me.dgvHistory.AllowUserToResizeRows = False
        Me.dgvHistory.AutoGenerateColumns = False
        Me.dgvHistory.BackgroundColor = UiTheme.Surface
        Me.dgvHistory.BorderStyle = BorderStyle.None
        Me.dgvHistory.ColumnHeadersHeight = 36
        Me.dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvHistory.Columns.AddRange(New DataGridViewColumn() {
            Me.colHisNumber, Me.colHisDate, Me.colHisCustomer, Me.colHisPayment, Me.colHisItems, Me.colHisTotal})
        Me.dgvHistory.Dock = DockStyle.Fill
        Me.dgvHistory.MultiSelect = False
        Me.dgvHistory.Name = "dgvHistory"
        Me.dgvHistory.ReadOnly = True
        Me.dgvHistory.RowHeadersVisible = False
        Me.dgvHistory.RowTemplate.Height = 32
        Me.dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        '
        ' colHisNumber
        '
        Me.colHisNumber.HeaderText = "No. Transaksi"
        Me.colHisNumber.Name = "colHisNumber"
        Me.colHisNumber.ReadOnly = True
        Me.colHisNumber.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colHisNumber.Width = 130
        '
        ' colHisDate
        '
        Me.colHisDate.HeaderText = "Tanggal"
        Me.colHisDate.Name = "colHisDate"
        Me.colHisDate.ReadOnly = True
        Me.colHisDate.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colHisDate.Width = 150
        '
        ' colHisCustomer
        '
        Me.colHisCustomer.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Me.colHisCustomer.HeaderText = "Pelanggan"
        Me.colHisCustomer.Name = "colHisCustomer"
        Me.colHisCustomer.ReadOnly = True
        Me.colHisCustomer.SortMode = DataGridViewColumnSortMode.NotSortable
        '
        ' colHisPayment
        '
        Me.colHisPayment.HeaderText = "Metode"
        Me.colHisPayment.Name = "colHisPayment"
        Me.colHisPayment.ReadOnly = True
        Me.colHisPayment.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colHisPayment.Width = 100
        '
        ' colHisItems
        '
        Me.colHisItems.HeaderText = "Item"
        Me.colHisItems.Name = "colHisItems"
        Me.colHisItems.ReadOnly = True
        Me.colHisItems.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colHisItems.Width = 60
        '
        ' colHisTotal
        '
        Me.colHisTotal.HeaderText = "Total"
        Me.colHisTotal.Name = "colHisTotal"
        Me.colHisTotal.ReadOnly = True
        Me.colHisTotal.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colHisTotal.Width = 130
        '
        ' lblHistoryState
        '
        Me.lblHistoryState.BackColor = UiTheme.Surface
        Me.lblHistoryState.Dock = DockStyle.Fill
        Me.lblHistoryState.Font = UiTheme.FontBody
        Me.lblHistoryState.ForeColor = UiTheme.SecondaryText
        Me.lblHistoryState.Name = "lblHistoryState"
        Me.lblHistoryState.Padding = New Padding(0, 24, 0, 0)
        Me.lblHistoryState.Text = ""
        Me.lblHistoryState.TextAlign = ContentAlignment.TopCenter
        Me.lblHistoryState.Visible = False
        '
        ' pnlDetail
        '
        Me.pnlDetail.BackColor = UiTheme.Surface
        Me.pnlDetail.Controls.Add(Me.dgvDetails)
        Me.pnlDetail.Controls.Add(Me.pnlDetailFooter)
        Me.pnlDetail.Controls.Add(Me.pnlDetailHeader)
        Me.pnlDetail.Dock = DockStyle.Bottom
        Me.pnlDetail.Name = "pnlDetail"
        Me.pnlDetail.Size = New Size(900, 270)
        '
        ' pnlDetailHeader
        '
        Me.pnlDetailHeader.BackColor = UiTheme.Surface
        Me.pnlDetailHeader.Controls.Add(Me.lblDetailTitle)
        Me.pnlDetailHeader.Controls.Add(Me.lblDetailMeta)
        Me.pnlDetailHeader.Controls.Add(Me.btnPrintDetail)
        Me.pnlDetailHeader.Dock = DockStyle.Top
        Me.pnlDetailHeader.Name = "pnlDetailHeader"
        Me.pnlDetailHeader.Size = New Size(900, 58)
        '
        ' lblDetailTitle
        '
        Me.lblDetailTitle.AutoSize = True
        Me.lblDetailTitle.Font = UiTheme.FontH2
        Me.lblDetailTitle.ForeColor = UiTheme.PrimaryText
        Me.lblDetailTitle.Location = New Point(0, 8)
        Me.lblDetailTitle.Name = "lblDetailTitle"
        Me.lblDetailTitle.Size = New Size(140, 21)
        Me.lblDetailTitle.Text = "Detail Transaksi"
        '
        ' lblDetailMeta
        '
        Me.lblDetailMeta.AutoEllipsis = True
        Me.lblDetailMeta.Font = UiTheme.FontBody
        Me.lblDetailMeta.ForeColor = UiTheme.SecondaryText
        Me.lblDetailMeta.Location = New Point(2, 34)
        Me.lblDetailMeta.Name = "lblDetailMeta"
        Me.lblDetailMeta.Size = New Size(720, 19)
        Me.lblDetailMeta.Text = "Pilih transaksi untuk melihat detail."
        '
        ' btnPrintDetail
        '
        Me.btnPrintDetail.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnPrintDetail.Enabled = False
        Me.btnPrintDetail.Location = New Point(748, 12)
        Me.btnPrintDetail.Name = "btnPrintDetail"
        Me.btnPrintDetail.Size = New Size(140, 30)
        Me.btnPrintDetail.TabIndex = 0
        Me.btnPrintDetail.Text = "Cetak Detail"
        '
        ' pnlDetailFooter
        '
        Me.pnlDetailFooter.BackColor = UiTheme.AppBackground
        Me.pnlDetailFooter.Controls.Add(Me.lblDetailTotals)
        Me.pnlDetailFooter.Dock = DockStyle.Bottom
        Me.pnlDetailFooter.Name = "pnlDetailFooter"
        Me.pnlDetailFooter.Size = New Size(900, 40)
        '
        ' lblDetailTotals
        '
        Me.lblDetailTotals.Dock = DockStyle.Fill
        Me.lblDetailTotals.Font = UiTheme.FontLabel
        Me.lblDetailTotals.ForeColor = UiTheme.PrimaryText
        Me.lblDetailTotals.Name = "lblDetailTotals"
        Me.lblDetailTotals.Padding = New Padding(0, 0, 12, 0)
        Me.lblDetailTotals.Text = ""
        Me.lblDetailTotals.TextAlign = ContentAlignment.MiddleRight
        '
        ' dgvDetails
        '
        Me.dgvDetails.AllowUserToAddRows = False
        Me.dgvDetails.AllowUserToDeleteRows = False
        Me.dgvDetails.AllowUserToResizeRows = False
        Me.dgvDetails.AutoGenerateColumns = False
        Me.dgvDetails.BackgroundColor = UiTheme.Surface
        Me.dgvDetails.BorderStyle = BorderStyle.None
        Me.dgvDetails.ColumnHeadersHeight = 32
        Me.dgvDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDetails.Columns.AddRange(New DataGridViewColumn() {
            Me.colDetType, Me.colDetTitle, Me.colDetPrice, Me.colDetQty, Me.colDetSubtotal})
        Me.dgvDetails.Dock = DockStyle.Fill
        Me.dgvDetails.MultiSelect = False
        Me.dgvDetails.Name = "dgvDetails"
        Me.dgvDetails.ReadOnly = True
        Me.dgvDetails.RowHeadersVisible = False
        Me.dgvDetails.RowTemplate.Height = 30
        Me.dgvDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        '
        ' colDetType
        '
        Me.colDetType.HeaderText = "Tipe"
        Me.colDetType.Name = "colDetType"
        Me.colDetType.ReadOnly = True
        Me.colDetType.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colDetType.Width = 80
        '
        ' colDetTitle
        '
        Me.colDetTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Me.colDetTitle.HeaderText = "Produk"
        Me.colDetTitle.Name = "colDetTitle"
        Me.colDetTitle.ReadOnly = True
        Me.colDetTitle.SortMode = DataGridViewColumnSortMode.NotSortable
        '
        ' colDetPrice
        '
        Me.colDetPrice.HeaderText = "Harga"
        Me.colDetPrice.Name = "colDetPrice"
        Me.colDetPrice.ReadOnly = True
        Me.colDetPrice.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colDetPrice.Width = 110
        '
        ' colDetQty
        '
        Me.colDetQty.HeaderText = "Qty"
        Me.colDetQty.Name = "colDetQty"
        Me.colDetQty.ReadOnly = True
        Me.colDetQty.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colDetQty.Width = 60
        '
        ' colDetSubtotal
        '
        Me.colDetSubtotal.HeaderText = "Subtotal"
        Me.colDetSubtotal.Name = "colDetSubtotal"
        Me.colDetSubtotal.ReadOnly = True
        Me.colDetSubtotal.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colDetSubtotal.Width = 130
        '
        ' CtlHistory
        '
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiTheme.AppBackground
        Me.Controls.Add(Me.dgvHistory)
        Me.Controls.Add(Me.lblHistoryState)
        Me.Controls.Add(Me.pnlDetail)
        Me.Controls.Add(Me.pnlFilters)
        Me.Controls.Add(Me.pnlHeader)
        Me.Name = "CtlHistory"
        Me.Size = New Size(900, 600)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlFilters.ResumeLayout(False)
        CType(Me.dgvHistory, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDetail.ResumeLayout(False)
        Me.pnlDetailHeader.ResumeLayout(False)
        Me.pnlDetailFooter.ResumeLayout(False)
        CType(Me.dgvDetails, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub
End Class
