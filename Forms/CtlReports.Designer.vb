Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class CtlReports
    Inherits UserControl

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblHeading As Label
    Friend WithEvents lblDescription As Label
    Friend WithEvents btnReload As Button
    Friend WithEvents pnlFilters As Panel
    Friend WithEvents lblKind As Label
    Friend WithEvents cboKind As ComboBox
    Friend WithEvents lblAnchor As Label
    Friend WithEvents dtpAnchor As DateTimePicker
    Friend WithEvents btnShow As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents lblPeriod As Label
    Friend WithEvents pnlSummary As Panel
    Friend WithEvents pnlCardCount As Panel
    Friend WithEvents lblCountCaption As Label
    Friend WithEvents lblCountValue As Label
    Friend WithEvents pnlCardSubtotal As Panel
    Friend WithEvents lblSubtotalCaption As Label
    Friend WithEvents lblSubtotalValue As Label
    Friend WithEvents pnlCardTax As Panel
    Friend WithEvents lblTaxCaption As Label
    Friend WithEvents lblTaxValue As Label
    Friend WithEvents pnlCardTotal As Panel
    Friend WithEvents lblTotalCaption As Label
    Friend WithEvents lblTotalValue As Label
    Friend WithEvents dgvReport As DataGridView
    Friend WithEvents colRepNo As DataGridViewTextBoxColumn
    Friend WithEvents colRepDate As DataGridViewTextBoxColumn
    Friend WithEvents colRepNumber As DataGridViewTextBoxColumn
    Friend WithEvents colRepCustomer As DataGridViewTextBoxColumn
    Friend WithEvents colRepPayment As DataGridViewTextBoxColumn
    Friend WithEvents colRepItems As DataGridViewTextBoxColumn
    Friend WithEvents colRepSubtotal As DataGridViewTextBoxColumn
    Friend WithEvents colRepTax As DataGridViewTextBoxColumn
    Friend WithEvents colRepTotal As DataGridViewTextBoxColumn
    Friend WithEvents lblReportState As Label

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
        Me.pnlFilters = New Panel()
        Me.lblKind = New Label()
        Me.cboKind = New ComboBox()
        Me.lblAnchor = New Label()
        Me.dtpAnchor = New DateTimePicker()
        Me.btnShow = New Button()
        Me.btnPrint = New Button()
        Me.lblPeriod = New Label()
        Me.pnlSummary = New Panel()
        Me.pnlCardCount = New Panel()
        Me.lblCountCaption = New Label()
        Me.lblCountValue = New Label()
        Me.pnlCardSubtotal = New Panel()
        Me.lblSubtotalCaption = New Label()
        Me.lblSubtotalValue = New Label()
        Me.pnlCardTax = New Panel()
        Me.lblTaxCaption = New Label()
        Me.lblTaxValue = New Label()
        Me.pnlCardTotal = New Panel()
        Me.lblTotalCaption = New Label()
        Me.lblTotalValue = New Label()
        Me.dgvReport = New DataGridView()
        Me.colRepNo = New DataGridViewTextBoxColumn()
        Me.colRepDate = New DataGridViewTextBoxColumn()
        Me.colRepNumber = New DataGridViewTextBoxColumn()
        Me.colRepCustomer = New DataGridViewTextBoxColumn()
        Me.colRepPayment = New DataGridViewTextBoxColumn()
        Me.colRepItems = New DataGridViewTextBoxColumn()
        Me.colRepSubtotal = New DataGridViewTextBoxColumn()
        Me.colRepTax = New DataGridViewTextBoxColumn()
        Me.colRepTotal = New DataGridViewTextBoxColumn()
        Me.lblReportState = New Label()
        Me.pnlHeader.SuspendLayout()
        Me.pnlFilters.SuspendLayout()
        Me.pnlSummary.SuspendLayout()
        Me.pnlCardCount.SuspendLayout()
        Me.pnlCardSubtotal.SuspendLayout()
        Me.pnlCardTax.SuspendLayout()
        Me.pnlCardTotal.SuspendLayout()
        CType(Me.dgvReport, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' pnlHeader
        '
        Me.pnlHeader.BackColor = UiTheme.AppBackground
        Me.pnlHeader.Controls.Add(Me.lblHeading)
        Me.pnlHeader.Controls.Add(Me.lblDescription)
        Me.pnlHeader.Controls.Add(Me.btnReload)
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
        Me.lblHeading.Text = "Laporan Penjualan"
        '
        ' lblDescription
        '
        Me.lblDescription.AutoSize = True
        Me.lblDescription.Font = UiTheme.FontBody
        Me.lblDescription.ForeColor = UiTheme.SecondaryText
        Me.lblDescription.Location = New Point(2, 44)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New Size(640, 17)
        Me.lblDescription.Text = "Laporan harian, bulanan, dan tahunan dari transaksi tersimpan beserta ringkasan penjualan."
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
        ' pnlFilters
        '
        Me.pnlFilters.BackColor = UiTheme.Surface
        Me.pnlFilters.Controls.Add(Me.lblKind)
        Me.pnlFilters.Controls.Add(Me.cboKind)
        Me.pnlFilters.Controls.Add(Me.lblAnchor)
        Me.pnlFilters.Controls.Add(Me.dtpAnchor)
        Me.pnlFilters.Controls.Add(Me.btnShow)
        Me.pnlFilters.Controls.Add(Me.btnPrint)
        Me.pnlFilters.Controls.Add(Me.lblPeriod)
        Me.pnlFilters.Dock = DockStyle.Top
        Me.pnlFilters.Name = "pnlFilters"
        Me.pnlFilters.Size = New Size(900, 84)
        '
        ' lblKind
        '
        Me.lblKind.AutoSize = True
        Me.lblKind.Font = UiTheme.FontBody
        Me.lblKind.ForeColor = UiTheme.SecondaryText
        Me.lblKind.Location = New Point(0, 19)
        Me.lblKind.Name = "lblKind"
        Me.lblKind.Size = New Size(90, 17)
        Me.lblKind.Text = "Jenis Laporan"
        '
        ' cboKind
        '
        Me.cboKind.DropDownStyle = ComboBoxStyle.DropDownList
        Me.cboKind.Font = UiTheme.FontBody
        Me.cboKind.Location = New Point(96, 15)
        Me.cboKind.Name = "cboKind"
        Me.cboKind.Size = New Size(130, 25)
        Me.cboKind.TabIndex = 1
        '
        ' lblAnchor
        '
        Me.lblAnchor.AutoSize = True
        Me.lblAnchor.Font = UiTheme.FontBody
        Me.lblAnchor.ForeColor = UiTheme.SecondaryText
        Me.lblAnchor.Location = New Point(246, 19)
        Me.lblAnchor.Name = "lblAnchor"
        Me.lblAnchor.Size = New Size(50, 17)
        Me.lblAnchor.Text = "Tanggal"
        '
        ' dtpAnchor
        '
        Me.dtpAnchor.Font = UiTheme.FontBody
        Me.dtpAnchor.Format = DateTimePickerFormat.Short
        Me.dtpAnchor.Location = New Point(300, 15)
        Me.dtpAnchor.Name = "dtpAnchor"
        Me.dtpAnchor.Size = New Size(150, 25)
        Me.dtpAnchor.TabIndex = 2
        '
        ' btnShow
        '
        Me.btnShow.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnShow.Location = New Point(640, 12)
        Me.btnShow.Name = "btnShow"
        Me.btnShow.Size = New Size(110, 32)
        Me.btnShow.TabIndex = 3
        Me.btnShow.Text = "Tampilkan"
        '
        ' btnPrint
        '
        Me.btnPrint.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnPrint.Location = New Point(760, 12)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New Size(120, 32)
        Me.btnPrint.TabIndex = 4
        Me.btnPrint.Text = "Cetak"
        '
        ' lblPeriod
        '
        Me.lblPeriod.AutoSize = True
        Me.lblPeriod.Font = UiTheme.FontBody
        Me.lblPeriod.ForeColor = UiTheme.PrimaryText
        Me.lblPeriod.Location = New Point(0, 52)
        Me.lblPeriod.Name = "lblPeriod"
        Me.lblPeriod.Size = New Size(120, 17)
        Me.lblPeriod.Text = "Periode: —"
        '
        ' pnlSummary
        '
        Me.pnlSummary.BackColor = UiTheme.AppBackground
        Me.pnlSummary.Controls.Add(Me.pnlCardCount)
        Me.pnlSummary.Controls.Add(Me.pnlCardSubtotal)
        Me.pnlSummary.Controls.Add(Me.pnlCardTax)
        Me.pnlSummary.Controls.Add(Me.pnlCardTotal)
        Me.pnlSummary.Dock = DockStyle.Top
        Me.pnlSummary.Name = "pnlSummary"
        Me.pnlSummary.Size = New Size(900, 96)
        '
        ' pnlCardCount
        '
        Me.pnlCardCount.BackColor = UiTheme.Surface
        Me.pnlCardCount.Controls.Add(Me.lblCountCaption)
        Me.pnlCardCount.Controls.Add(Me.lblCountValue)
        Me.pnlCardCount.Location = New Point(0, 12)
        Me.pnlCardCount.Name = "pnlCardCount"
        Me.pnlCardCount.Size = New Size(200, 72)
        '
        ' lblCountCaption
        '
        Me.lblCountCaption.AutoSize = True
        Me.lblCountCaption.Font = UiTheme.FontSmall
        Me.lblCountCaption.ForeColor = UiTheme.SecondaryText
        Me.lblCountCaption.Location = New Point(14, 9)
        Me.lblCountCaption.Name = "lblCountCaption"
        Me.lblCountCaption.Size = New Size(80, 15)
        Me.lblCountCaption.Text = "Jumlah Transaksi"
        '
        ' lblCountValue
        '
        Me.lblCountValue.AutoSize = True
        Me.lblCountValue.Font = UiTheme.FontH2
        Me.lblCountValue.ForeColor = UiTheme.PrimaryText
        Me.lblCountValue.Location = New Point(14, 30)
        Me.lblCountValue.Name = "lblCountValue"
        Me.lblCountValue.Size = New Size(20, 21)
        Me.lblCountValue.Text = "0"
        '
        ' pnlCardSubtotal
        '
        Me.pnlCardSubtotal.BackColor = UiTheme.Surface
        Me.pnlCardSubtotal.Controls.Add(Me.lblSubtotalCaption)
        Me.pnlCardSubtotal.Controls.Add(Me.lblSubtotalValue)
        Me.pnlCardSubtotal.Location = New Point(212, 12)
        Me.pnlCardSubtotal.Name = "pnlCardSubtotal"
        Me.pnlCardSubtotal.Size = New Size(200, 72)
        '
        ' lblSubtotalCaption
        '
        Me.lblSubtotalCaption.AutoSize = True
        Me.lblSubtotalCaption.Font = UiTheme.FontSmall
        Me.lblSubtotalCaption.ForeColor = UiTheme.SecondaryText
        Me.lblSubtotalCaption.Location = New Point(14, 9)
        Me.lblSubtotalCaption.Name = "lblSubtotalCaption"
        Me.lblSubtotalCaption.Size = New Size(80, 15)
        Me.lblSubtotalCaption.Text = "Total Subtotal"
        '
        ' lblSubtotalValue
        '
        Me.lblSubtotalValue.AutoSize = True
        Me.lblSubtotalValue.Font = UiTheme.FontH2
        Me.lblSubtotalValue.ForeColor = UiTheme.PrimaryText
        Me.lblSubtotalValue.Location = New Point(14, 30)
        Me.lblSubtotalValue.Name = "lblSubtotalValue"
        Me.lblSubtotalValue.Size = New Size(40, 21)
        Me.lblSubtotalValue.Text = "Rp 0"
        '
        ' pnlCardTax
        '
        Me.pnlCardTax.BackColor = UiTheme.Surface
        Me.pnlCardTax.Controls.Add(Me.lblTaxCaption)
        Me.pnlCardTax.Controls.Add(Me.lblTaxValue)
        Me.pnlCardTax.Location = New Point(424, 12)
        Me.pnlCardTax.Name = "pnlCardTax"
        Me.pnlCardTax.Size = New Size(200, 72)
        '
        ' lblTaxCaption
        '
        Me.lblTaxCaption.AutoSize = True
        Me.lblTaxCaption.Font = UiTheme.FontSmall
        Me.lblTaxCaption.ForeColor = UiTheme.SecondaryText
        Me.lblTaxCaption.Location = New Point(14, 9)
        Me.lblTaxCaption.Name = "lblTaxCaption"
        Me.lblTaxCaption.Size = New Size(60, 15)
        Me.lblTaxCaption.Text = "Total PPN"
        '
        ' lblTaxValue
        '
        Me.lblTaxValue.AutoSize = True
        Me.lblTaxValue.Font = UiTheme.FontH2
        Me.lblTaxValue.ForeColor = UiTheme.PrimaryText
        Me.lblTaxValue.Location = New Point(14, 30)
        Me.lblTaxValue.Name = "lblTaxValue"
        Me.lblTaxValue.Size = New Size(40, 21)
        Me.lblTaxValue.Text = "Rp 0"
        '
        ' pnlCardTotal
        '
        Me.pnlCardTotal.BackColor = UiTheme.Surface
        Me.pnlCardTotal.Controls.Add(Me.lblTotalCaption)
        Me.pnlCardTotal.Controls.Add(Me.lblTotalValue)
        Me.pnlCardTotal.Location = New Point(636, 12)
        Me.pnlCardTotal.Name = "pnlCardTotal"
        Me.pnlCardTotal.Size = New Size(220, 72)
        '
        ' lblTotalCaption
        '
        Me.lblTotalCaption.AutoSize = True
        Me.lblTotalCaption.Font = UiTheme.FontSmall
        Me.lblTotalCaption.ForeColor = UiTheme.SecondaryText
        Me.lblTotalCaption.Location = New Point(14, 9)
        Me.lblTotalCaption.Name = "lblTotalCaption"
        Me.lblTotalCaption.Size = New Size(70, 15)
        Me.lblTotalCaption.Text = "Grand Total"
        '
        ' lblTotalValue
        '
        Me.lblTotalValue.AutoSize = True
        Me.lblTotalValue.Font = UiTheme.FontH2
        Me.lblTotalValue.ForeColor = UiTheme.PrimaryAccent
        Me.lblTotalValue.Location = New Point(14, 30)
        Me.lblTotalValue.Name = "lblTotalValue"
        Me.lblTotalValue.Size = New Size(40, 21)
        Me.lblTotalValue.Text = "Rp 0"
        '
        ' dgvReport
        '
        Me.dgvReport.AllowUserToAddRows = False
        Me.dgvReport.AllowUserToDeleteRows = False
        Me.dgvReport.AllowUserToResizeRows = False
        Me.dgvReport.AutoGenerateColumns = False
        Me.dgvReport.BackgroundColor = UiTheme.Surface
        Me.dgvReport.BorderStyle = BorderStyle.None
        Me.dgvReport.ColumnHeadersHeight = 36
        Me.dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvReport.Columns.AddRange(New DataGridViewColumn() {
            Me.colRepNo, Me.colRepDate, Me.colRepNumber, Me.colRepCustomer, Me.colRepPayment,
            Me.colRepItems, Me.colRepSubtotal, Me.colRepTax, Me.colRepTotal})
        Me.dgvReport.Dock = DockStyle.Fill
        Me.dgvReport.MultiSelect = False
        Me.dgvReport.Name = "dgvReport"
        Me.dgvReport.ReadOnly = True
        Me.dgvReport.RowHeadersVisible = False
        Me.dgvReport.RowTemplate.Height = 32
        Me.dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        '
        ' colRepNo
        '
        Me.colRepNo.HeaderText = "No"
        Me.colRepNo.Name = "colRepNo"
        Me.colRepNo.ReadOnly = True
        Me.colRepNo.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colRepNo.Width = 40
        '
        ' colRepDate
        '
        Me.colRepDate.HeaderText = "Tanggal"
        Me.colRepDate.Name = "colRepDate"
        Me.colRepDate.ReadOnly = True
        Me.colRepDate.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colRepDate.Width = 130
        '
        ' colRepNumber
        '
        Me.colRepNumber.HeaderText = "No. Transaksi"
        Me.colRepNumber.Name = "colRepNumber"
        Me.colRepNumber.ReadOnly = True
        Me.colRepNumber.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colRepNumber.Width = 110
        '
        ' colRepCustomer
        '
        Me.colRepCustomer.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Me.colRepCustomer.HeaderText = "Pelanggan"
        Me.colRepCustomer.Name = "colRepCustomer"
        Me.colRepCustomer.ReadOnly = True
        Me.colRepCustomer.SortMode = DataGridViewColumnSortMode.NotSortable
        '
        ' colRepPayment
        '
        Me.colRepPayment.HeaderText = "Metode"
        Me.colRepPayment.Name = "colRepPayment"
        Me.colRepPayment.ReadOnly = True
        Me.colRepPayment.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colRepPayment.Width = 90
        '
        ' colRepItems
        '
        Me.colRepItems.HeaderText = "Item"
        Me.colRepItems.Name = "colRepItems"
        Me.colRepItems.ReadOnly = True
        Me.colRepItems.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colRepItems.Width = 55
        '
        ' colRepSubtotal
        '
        Me.colRepSubtotal.HeaderText = "Subtotal"
        Me.colRepSubtotal.Name = "colRepSubtotal"
        Me.colRepSubtotal.ReadOnly = True
        Me.colRepSubtotal.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colRepSubtotal.Width = 110
        '
        ' colRepTax
        '
        Me.colRepTax.HeaderText = "PPN"
        Me.colRepTax.Name = "colRepTax"
        Me.colRepTax.ReadOnly = True
        Me.colRepTax.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colRepTax.Width = 100
        '
        ' colRepTotal
        '
        Me.colRepTotal.HeaderText = "Total"
        Me.colRepTotal.Name = "colRepTotal"
        Me.colRepTotal.ReadOnly = True
        Me.colRepTotal.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.colRepTotal.Width = 120
        '
        ' lblReportState
        '
        Me.lblReportState.BackColor = UiTheme.Surface
        Me.lblReportState.Dock = DockStyle.Fill
        Me.lblReportState.Font = UiTheme.FontBody
        Me.lblReportState.ForeColor = UiTheme.SecondaryText
        Me.lblReportState.Name = "lblReportState"
        Me.lblReportState.Padding = New Padding(0, 24, 0, 0)
        Me.lblReportState.Text = ""
        Me.lblReportState.TextAlign = ContentAlignment.TopCenter
        Me.lblReportState.Visible = False
        '
        ' CtlReports
        '
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiTheme.AppBackground
        Me.Controls.Add(Me.dgvReport)
        Me.Controls.Add(Me.lblReportState)
        Me.Controls.Add(Me.pnlSummary)
        Me.Controls.Add(Me.pnlFilters)
        Me.Controls.Add(Me.pnlHeader)
        Me.Name = "CtlReports"
        Me.Size = New Size(900, 600)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlFilters.ResumeLayout(False)
        Me.pnlSummary.ResumeLayout(False)
        Me.pnlCardCount.ResumeLayout(False)
        Me.pnlCardSubtotal.ResumeLayout(False)
        Me.pnlCardTax.ResumeLayout(False)
        Me.pnlCardTotal.ResumeLayout(False)
        CType(Me.dgvReport, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub
End Class
