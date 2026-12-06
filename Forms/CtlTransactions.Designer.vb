Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class CtlTransactions
    Inherits UserControl

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblHeading As Label
    Friend WithEvents lblDescription As Label
    Friend WithEvents btnReload As Button
    Friend WithEvents pnlSummary As Panel
    Friend WithEvents lblSummaryTitle As Label
    Friend WithEvents lblCustomerCaption As Label
    Friend WithEvents cboCustomer As ComboBox
    Friend WithEvents lblPaymentCaption As Label
    Friend WithEvents cboPayment As ComboBox
    Friend WithEvents lblSubtotalCaption As Label
    Friend WithEvents lblSubtotalValue As Label
    Friend WithEvents lblTaxCaption As Label
    Friend WithEvents lblTaxValue As Label
    Friend WithEvents lblTotalCaption As Label
    Friend WithEvents lblTotalValue As Label
    Friend WithEvents lblSummaryHint As Label
    Friend WithEvents btnCheckout As Button
    Friend WithEvents pnlProducts As Panel
    Friend WithEvents pnlProductToolbar As Panel
    Friend WithEvents lblProductSearch As Label
    Friend WithEvents txtProductSearch As TextBox
    Friend WithEvents btnProductSearch As Button
    Friend WithEvents lblQty As Label
    Friend WithEvents numQty As NumericUpDown
    Friend WithEvents btnAddToCart As Button
    Friend WithEvents dgvProducts As DataGridView
    Friend WithEvents colProdType As DataGridViewTextBoxColumn
    Friend WithEvents colProdCode As DataGridViewTextBoxColumn
    Friend WithEvents colProdTitle As DataGridViewTextBoxColumn
    Friend WithEvents colProdPrice As DataGridViewTextBoxColumn
    Friend WithEvents colProdStock As DataGridViewTextBoxColumn
    Friend WithEvents pnlCartToolbar As Panel
    Friend WithEvents lblCartTitle As Label
    Friend WithEvents numCartQty As NumericUpDown
    Friend WithEvents btnUpdateQty As Button
    Friend WithEvents btnRemoveItem As Button
    Friend WithEvents dgvCart As DataGridView
    Friend WithEvents colCartType As DataGridViewTextBoxColumn
    Friend WithEvents colCartTitle As DataGridViewTextBoxColumn
    Friend WithEvents colCartPrice As DataGridViewTextBoxColumn
    Friend WithEvents colCartQty As DataGridViewTextBoxColumn
    Friend WithEvents colCartSubtotal As DataGridViewTextBoxColumn
    Friend WithEvents lblCartState As Label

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
        Me.pnlSummary = New Panel()
        Me.lblSummaryTitle = New Label()
        Me.lblCustomerCaption = New Label()
        Me.cboCustomer = New ComboBox()
        Me.lblPaymentCaption = New Label()
        Me.cboPayment = New ComboBox()
        Me.lblSubtotalCaption = New Label()
        Me.lblSubtotalValue = New Label()
        Me.lblTaxCaption = New Label()
        Me.lblTaxValue = New Label()
        Me.lblTotalCaption = New Label()
        Me.lblTotalValue = New Label()
        Me.lblSummaryHint = New Label()
        Me.btnCheckout = New Button()
        Me.pnlProducts = New Panel()
        Me.pnlProductToolbar = New Panel()
        Me.lblProductSearch = New Label()
        Me.txtProductSearch = New TextBox()
        Me.btnProductSearch = New Button()
        Me.lblQty = New Label()
        Me.numQty = New NumericUpDown()
        Me.btnAddToCart = New Button()
        Me.dgvProducts = New DataGridView()
        Me.colProdType = New DataGridViewTextBoxColumn()
        Me.colProdCode = New DataGridViewTextBoxColumn()
        Me.colProdTitle = New DataGridViewTextBoxColumn()
        Me.colProdPrice = New DataGridViewTextBoxColumn()
        Me.colProdStock = New DataGridViewTextBoxColumn()
        Me.pnlCartToolbar = New Panel()
        Me.lblCartTitle = New Label()
        Me.numCartQty = New NumericUpDown()
        Me.btnUpdateQty = New Button()
        Me.btnRemoveItem = New Button()
        Me.dgvCart = New DataGridView()
        Me.colCartType = New DataGridViewTextBoxColumn()
        Me.colCartTitle = New DataGridViewTextBoxColumn()
        Me.colCartPrice = New DataGridViewTextBoxColumn()
        Me.colCartQty = New DataGridViewTextBoxColumn()
        Me.colCartSubtotal = New DataGridViewTextBoxColumn()
        Me.lblCartState = New Label()
        Me.pnlHeader.SuspendLayout()
        Me.pnlSummary.SuspendLayout()
        Me.pnlProducts.SuspendLayout()
        Me.pnlProductToolbar.SuspendLayout()
        Me.pnlCartToolbar.SuspendLayout()
        CType(Me.numQty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numCartQty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvProducts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvCart, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.pnlHeader.Size = New Size(900, 72)
        '
        ' lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.Font = UiTheme.FontTitle
        Me.lblHeading.ForeColor = UiTheme.PrimaryText
        Me.lblHeading.Location = New Point(0, 0)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New Size(260, 37)
        Me.lblHeading.Text = "Transaksi Penjualan"
        '
        ' lblDescription
        '
        Me.lblDescription.AutoSize = True
        Me.lblDescription.Font = UiTheme.FontBody
        Me.lblDescription.ForeColor = UiTheme.SecondaryText
        Me.lblDescription.Location = New Point(2, 44)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New Size(620, 17)
        Me.lblDescription.Text = "Susun keranjang dari buku dan ebook, pilih pelanggan, lalu catat metode pembayaran."
        '
        ' btnReload
        '
        Me.btnReload.Anchor = CType(AnchorStyles.Top Or AnchorStyles.Right, AnchorStyles)
        Me.btnReload.Location = New Point(732, 8)
        Me.btnReload.Name = "btnReload"
        Me.btnReload.Size = New Size(168, 40)
        Me.btnReload.Text = "Muat Ulang Produk"
        '
        ' pnlSummary
        '
        Me.pnlSummary.BackColor = UiTheme.Surface
        Me.pnlSummary.Controls.Add(Me.lblSummaryTitle)
        Me.pnlSummary.Controls.Add(Me.lblCustomerCaption)
        Me.pnlSummary.Controls.Add(Me.cboCustomer)
        Me.pnlSummary.Controls.Add(Me.lblPaymentCaption)
        Me.pnlSummary.Controls.Add(Me.cboPayment)
        Me.pnlSummary.Controls.Add(Me.lblSubtotalCaption)
        Me.pnlSummary.Controls.Add(Me.lblSubtotalValue)
        Me.pnlSummary.Controls.Add(Me.lblTaxCaption)
        Me.pnlSummary.Controls.Add(Me.lblTaxValue)
        Me.pnlSummary.Controls.Add(Me.lblTotalCaption)
        Me.pnlSummary.Controls.Add(Me.lblTotalValue)
        Me.pnlSummary.Controls.Add(Me.lblSummaryHint)
        Me.pnlSummary.Controls.Add(Me.btnCheckout)
        Me.pnlSummary.Dock = DockStyle.Right
        Me.pnlSummary.Name = "pnlSummary"
        Me.pnlSummary.Padding = New Padding(16)
        Me.pnlSummary.Size = New Size(310, 528)
        '
        ' lblSummaryTitle
        '
        Me.lblSummaryTitle.AutoSize = True
        Me.lblSummaryTitle.Font = UiTheme.FontH2
        Me.lblSummaryTitle.ForeColor = UiTheme.PrimaryText
        Me.lblSummaryTitle.Location = New Point(16, 16)
        Me.lblSummaryTitle.Name = "lblSummaryTitle"
        Me.lblSummaryTitle.Size = New Size(200, 21)
        Me.lblSummaryTitle.Text = "Ringkasan Pembayaran"
        '
        ' lblCustomerCaption
        '
        Me.lblCustomerCaption.AutoSize = True
        Me.lblCustomerCaption.Font = UiTheme.FontLabel
        Me.lblCustomerCaption.ForeColor = UiTheme.SecondaryText
        Me.lblCustomerCaption.Location = New Point(16, 56)
        Me.lblCustomerCaption.Name = "lblCustomerCaption"
        Me.lblCustomerCaption.Size = New Size(62, 17)
        Me.lblCustomerCaption.Text = "Pelanggan"
        '
        ' cboCustomer
        '
        Me.cboCustomer.Anchor = CType(AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right, AnchorStyles)
        Me.cboCustomer.DropDownHeight = 240
        Me.cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList
        Me.cboCustomer.FlatStyle = FlatStyle.Flat
        Me.cboCustomer.Font = UiTheme.FontBody
        Me.cboCustomer.IntegralHeight = False
        Me.cboCustomer.Location = New Point(16, 76)
        Me.cboCustomer.Name = "cboCustomer"
        Me.cboCustomer.Size = New Size(278, 25)
        '
        ' lblPaymentCaption
        '
        Me.lblPaymentCaption.AutoSize = True
        Me.lblPaymentCaption.Font = UiTheme.FontLabel
        Me.lblPaymentCaption.ForeColor = UiTheme.SecondaryText
        Me.lblPaymentCaption.Location = New Point(16, 116)
        Me.lblPaymentCaption.Name = "lblPaymentCaption"
        Me.lblPaymentCaption.Size = New Size(120, 17)
        Me.lblPaymentCaption.Text = "Metode Pembayaran"
        '
        ' cboPayment
        '
        Me.cboPayment.Anchor = CType(AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right, AnchorStyles)
        Me.cboPayment.DropDownStyle = ComboBoxStyle.DropDownList
        Me.cboPayment.FlatStyle = FlatStyle.Flat
        Me.cboPayment.Font = UiTheme.FontBody
        Me.cboPayment.Items.AddRange(New Object() {"Tunai", "Transfer", "QRIS"})
        Me.cboPayment.Location = New Point(16, 136)
        Me.cboPayment.Name = "cboPayment"
        Me.cboPayment.Size = New Size(278, 25)
        '
        ' lblSubtotalCaption
        '
        Me.lblSubtotalCaption.AutoSize = True
        Me.lblSubtotalCaption.Font = UiTheme.FontBody
        Me.lblSubtotalCaption.ForeColor = UiTheme.SecondaryText
        Me.lblSubtotalCaption.Location = New Point(16, 196)
        Me.lblSubtotalCaption.Name = "lblSubtotalCaption"
        Me.lblSubtotalCaption.Size = New Size(54, 17)
        Me.lblSubtotalCaption.Text = "Subtotal"
        '
        ' lblSubtotalValue
        '
        Me.lblSubtotalValue.Anchor = CType(AnchorStyles.Top Or AnchorStyles.Right, AnchorStyles)
        Me.lblSubtotalValue.Font = UiTheme.FontBody
        Me.lblSubtotalValue.ForeColor = UiTheme.PrimaryText
        Me.lblSubtotalValue.Location = New Point(134, 196)
        Me.lblSubtotalValue.Name = "lblSubtotalValue"
        Me.lblSubtotalValue.Size = New Size(160, 17)
        Me.lblSubtotalValue.Text = "Rp 0"
        Me.lblSubtotalValue.TextAlign = ContentAlignment.TopRight
        '
        ' lblTaxCaption
        '
        Me.lblTaxCaption.AutoSize = True
        Me.lblTaxCaption.Font = UiTheme.FontBody
        Me.lblTaxCaption.ForeColor = UiTheme.SecondaryText
        Me.lblTaxCaption.Location = New Point(16, 224)
        Me.lblTaxCaption.Name = "lblTaxCaption"
        Me.lblTaxCaption.Size = New Size(72, 17)
        Me.lblTaxCaption.Text = "PPN (11%)"
        '
        ' lblTaxValue
        '
        Me.lblTaxValue.Anchor = CType(AnchorStyles.Top Or AnchorStyles.Right, AnchorStyles)
        Me.lblTaxValue.Font = UiTheme.FontBody
        Me.lblTaxValue.ForeColor = UiTheme.PrimaryText
        Me.lblTaxValue.Location = New Point(134, 224)
        Me.lblTaxValue.Name = "lblTaxValue"
        Me.lblTaxValue.Size = New Size(160, 17)
        Me.lblTaxValue.Text = "Rp 0"
        Me.lblTaxValue.TextAlign = ContentAlignment.TopRight
        '
        ' lblTotalCaption
        '
        Me.lblTotalCaption.AutoSize = True
        Me.lblTotalCaption.Font = UiTheme.FontH2
        Me.lblTotalCaption.ForeColor = UiTheme.PrimaryText
        Me.lblTotalCaption.Location = New Point(16, 264)
        Me.lblTotalCaption.Name = "lblTotalCaption"
        Me.lblTotalCaption.Size = New Size(48, 21)
        Me.lblTotalCaption.Text = "Total"
        '
        ' lblTotalValue
        '
        Me.lblTotalValue.Anchor = CType(AnchorStyles.Top Or AnchorStyles.Right, AnchorStyles)
        Me.lblTotalValue.Font = UiTheme.FontH2
        Me.lblTotalValue.ForeColor = UiTheme.PrimaryAccent
        Me.lblTotalValue.Location = New Point(94, 264)
        Me.lblTotalValue.Name = "lblTotalValue"
        Me.lblTotalValue.Size = New Size(200, 21)
        Me.lblTotalValue.Text = "Rp 0"
        Me.lblTotalValue.TextAlign = ContentAlignment.TopRight
        '
        ' lblSummaryHint
        '
        Me.lblSummaryHint.Anchor = CType(AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right, AnchorStyles)
        Me.lblSummaryHint.Font = UiTheme.FontSmall
        Me.lblSummaryHint.ForeColor = UiTheme.SecondaryText
        Me.lblSummaryHint.Location = New Point(16, 304)
        Me.lblSummaryHint.Name = "lblSummaryHint"
        Me.lblSummaryHint.Size = New Size(278, 48)
        Me.lblSummaryHint.Text = "Harga, stok, dan pelanggan divalidasi ulang dari database saat checkout. Pembayaran dicatat sebagai pilihan metode, bukan integrasi gateway."
        '
        ' btnCheckout
        '
        Me.btnCheckout.Anchor = CType(AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right, AnchorStyles)
        Me.btnCheckout.Location = New Point(16, 468)
        Me.btnCheckout.Name = "btnCheckout"
        Me.btnCheckout.Size = New Size(278, 44)
        Me.btnCheckout.Text = "Bayar / Checkout"
        '
        ' pnlProducts
        '
        Me.pnlProducts.Controls.Add(Me.dgvProducts)
        Me.pnlProducts.Controls.Add(Me.pnlProductToolbar)
        Me.pnlProducts.Dock = DockStyle.Top
        Me.pnlProducts.Name = "pnlProducts"
        Me.pnlProducts.Padding = New Padding(0, 0, 12, 0)
        Me.pnlProducts.Size = New Size(590, 250)
        '
        ' pnlProductToolbar
        '
        Me.pnlProductToolbar.Controls.Add(Me.lblProductSearch)
        Me.pnlProductToolbar.Controls.Add(Me.txtProductSearch)
        Me.pnlProductToolbar.Controls.Add(Me.btnProductSearch)
        Me.pnlProductToolbar.Controls.Add(Me.lblQty)
        Me.pnlProductToolbar.Controls.Add(Me.numQty)
        Me.pnlProductToolbar.Controls.Add(Me.btnAddToCart)
        Me.pnlProductToolbar.Dock = DockStyle.Top
        Me.pnlProductToolbar.Name = "pnlProductToolbar"
        Me.pnlProductToolbar.Size = New Size(578, 48)
        '
        ' lblProductSearch
        '
        Me.lblProductSearch.AutoSize = True
        Me.lblProductSearch.Font = UiTheme.FontBody
        Me.lblProductSearch.ForeColor = UiTheme.SecondaryText
        Me.lblProductSearch.Location = New Point(0, 15)
        Me.lblProductSearch.Name = "lblProductSearch"
        Me.lblProductSearch.Size = New Size(33, 17)
        Me.lblProductSearch.Text = "Cari"
        '
        ' txtProductSearch
        '
        Me.txtProductSearch.Font = UiTheme.FontBody
        Me.txtProductSearch.Location = New Point(38, 11)
        Me.txtProductSearch.MaxLength = 100
        Me.txtProductSearch.Name = "txtProductSearch"
        Me.txtProductSearch.Size = New Size(210, 25)
        '
        ' btnProductSearch
        '
        Me.btnProductSearch.Location = New Point(254, 10)
        Me.btnProductSearch.Name = "btnProductSearch"
        Me.btnProductSearch.Size = New Size(70, 28)
        Me.btnProductSearch.Text = "Cari"
        '
        ' lblQty
        '
        Me.lblQty.AutoSize = True
        Me.lblQty.Font = UiTheme.FontBody
        Me.lblQty.ForeColor = UiTheme.SecondaryText
        Me.lblQty.Location = New Point(338, 15)
        Me.lblQty.Name = "lblQty"
        Me.lblQty.Size = New Size(47, 17)
        Me.lblQty.Text = "Jumlah"
        '
        ' numQty
        '
        Me.numQty.Font = UiTheme.FontBody
        Me.numQty.Location = New Point(389, 11)
        Me.numQty.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.numQty.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numQty.Name = "numQty"
        Me.numQty.Size = New Size(60, 25)
        Me.numQty.TextAlign = HorizontalAlignment.Right
        Me.numQty.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        ' btnAddToCart
        '
        Me.btnAddToCart.Anchor = CType(AnchorStyles.Top Or AnchorStyles.Right, AnchorStyles)
        Me.btnAddToCart.Location = New Point(458, 8)
        Me.btnAddToCart.Name = "btnAddToCart"
        Me.btnAddToCart.Size = New Size(120, 32)
        Me.btnAddToCart.Text = "Tambah ke Keranjang"
        '
        ' dgvProducts
        '
        Me.dgvProducts.AllowUserToAddRows = False
        Me.dgvProducts.AllowUserToDeleteRows = False
        Me.dgvProducts.AllowUserToResizeRows = False
        Me.dgvProducts.AutoGenerateColumns = False
        Me.dgvProducts.BackgroundColor = UiTheme.Surface
        Me.dgvProducts.BorderStyle = BorderStyle.None
        Me.dgvProducts.ColumnHeadersHeight = 36
        Me.dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvProducts.Columns.AddRange(New DataGridViewColumn() {
            Me.colProdType, Me.colProdCode, Me.colProdTitle, Me.colProdPrice, Me.colProdStock})
        Me.dgvProducts.Dock = DockStyle.Fill
        Me.dgvProducts.MultiSelect = False
        Me.dgvProducts.Name = "dgvProducts"
        Me.dgvProducts.ReadOnly = True
        Me.dgvProducts.RowHeadersVisible = False
        Me.dgvProducts.RowTemplate.Height = 32
        Me.dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        '
        ' colProdType
        '
        Me.colProdType.HeaderText = "Tipe"
        Me.colProdType.Name = "colProdType"
        Me.colProdType.ReadOnly = True
        Me.colProdType.Width = 64
        '
        ' colProdCode
        '
        Me.colProdCode.HeaderText = "Kode"
        Me.colProdCode.Name = "colProdCode"
        Me.colProdCode.ReadOnly = True
        Me.colProdCode.Width = 110
        '
        ' colProdTitle
        '
        Me.colProdTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Me.colProdTitle.HeaderText = "Judul"
        Me.colProdTitle.Name = "colProdTitle"
        Me.colProdTitle.ReadOnly = True
        '
        ' colProdPrice
        '
        Me.colProdPrice.HeaderText = "Harga"
        Me.colProdPrice.Name = "colProdPrice"
        Me.colProdPrice.ReadOnly = True
        Me.colProdPrice.Width = 110
        '
        ' colProdStock
        '
        Me.colProdStock.HeaderText = "Stok"
        Me.colProdStock.Name = "colProdStock"
        Me.colProdStock.ReadOnly = True
        Me.colProdStock.Width = 60
        '
        ' pnlCartToolbar
        '
        Me.pnlCartToolbar.Controls.Add(Me.lblCartTitle)
        Me.pnlCartToolbar.Controls.Add(Me.numCartQty)
        Me.pnlCartToolbar.Controls.Add(Me.btnUpdateQty)
        Me.pnlCartToolbar.Controls.Add(Me.btnRemoveItem)
        Me.pnlCartToolbar.Dock = DockStyle.Top
        Me.pnlCartToolbar.Name = "pnlCartToolbar"
        Me.pnlCartToolbar.Size = New Size(578, 48)
        '
        ' lblCartTitle
        '
        Me.lblCartTitle.AutoSize = True
        Me.lblCartTitle.Font = UiTheme.FontH2
        Me.lblCartTitle.ForeColor = UiTheme.PrimaryText
        Me.lblCartTitle.Location = New Point(0, 12)
        Me.lblCartTitle.Name = "lblCartTitle"
        Me.lblCartTitle.Size = New Size(91, 21)
        Me.lblCartTitle.Text = "Keranjang"
        '
        ' numCartQty
        '
        Me.numCartQty.Enabled = False
        Me.numCartQty.Font = UiTheme.FontBody
        Me.numCartQty.Location = New Point(150, 10)
        Me.numCartQty.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.numCartQty.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numCartQty.Name = "numCartQty"
        Me.numCartQty.Size = New Size(70, 25)
        Me.numCartQty.TextAlign = HorizontalAlignment.Right
        Me.numCartQty.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        ' btnUpdateQty
        '
        Me.btnUpdateQty.Enabled = False
        Me.btnUpdateQty.Location = New Point(228, 9)
        Me.btnUpdateQty.Name = "btnUpdateQty"
        Me.btnUpdateQty.Size = New Size(110, 28)
        Me.btnUpdateQty.Text = "Ubah Jumlah"
        '
        ' btnRemoveItem
        '
        Me.btnRemoveItem.Enabled = False
        Me.btnRemoveItem.Location = New Point(346, 9)
        Me.btnRemoveItem.Name = "btnRemoveItem"
        Me.btnRemoveItem.Size = New Size(90, 28)
        Me.btnRemoveItem.Text = "Hapus Item"
        '
        ' dgvCart
        '
        Me.dgvCart.AllowUserToAddRows = False
        Me.dgvCart.AllowUserToDeleteRows = False
        Me.dgvCart.AllowUserToResizeRows = False
        Me.dgvCart.AutoGenerateColumns = False
        Me.dgvCart.BackgroundColor = UiTheme.Surface
        Me.dgvCart.BorderStyle = BorderStyle.None
        Me.dgvCart.ColumnHeadersHeight = 36
        Me.dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvCart.Columns.AddRange(New DataGridViewColumn() {
            Me.colCartType, Me.colCartTitle, Me.colCartPrice, Me.colCartQty, Me.colCartSubtotal})
        Me.dgvCart.Dock = DockStyle.Fill
        Me.dgvCart.MultiSelect = False
        Me.dgvCart.Name = "dgvCart"
        Me.dgvCart.ReadOnly = True
        Me.dgvCart.RowHeadersVisible = False
        Me.dgvCart.RowTemplate.Height = 32
        Me.dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        '
        ' colCartType
        '
        Me.colCartType.HeaderText = "Tipe"
        Me.colCartType.Name = "colCartType"
        Me.colCartType.ReadOnly = True
        Me.colCartType.Width = 70
        '
        ' colCartTitle
        '
        Me.colCartTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Me.colCartTitle.HeaderText = "Produk"
        Me.colCartTitle.Name = "colCartTitle"
        Me.colCartTitle.ReadOnly = True
        '
        ' colCartPrice
        '
        Me.colCartPrice.HeaderText = "Harga"
        Me.colCartPrice.Name = "colCartPrice"
        Me.colCartPrice.ReadOnly = True
        Me.colCartPrice.Width = 105
        '
        ' colCartQty
        '
        Me.colCartQty.HeaderText = "Qty"
        Me.colCartQty.Name = "colCartQty"
        Me.colCartQty.ReadOnly = True
        Me.colCartQty.Width = 55
        '
        ' colCartSubtotal
        '
        Me.colCartSubtotal.HeaderText = "Subtotal"
        Me.colCartSubtotal.Name = "colCartSubtotal"
        Me.colCartSubtotal.ReadOnly = True
        Me.colCartSubtotal.Width = 120
        '
        ' lblCartState
        '
        Me.lblCartState.BackColor = UiTheme.Surface
        Me.lblCartState.Dock = DockStyle.Fill
        Me.lblCartState.Font = UiTheme.FontBody
        Me.lblCartState.ForeColor = UiTheme.SecondaryText
        Me.lblCartState.Name = "lblCartState"
        Me.lblCartState.Padding = New Padding(0, 24, 0, 0)
        Me.lblCartState.Text = ""
        Me.lblCartState.TextAlign = ContentAlignment.TopCenter
        Me.lblCartState.Visible = False
        '
        ' CtlTransactions
        '
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiTheme.AppBackground
        Me.Controls.Add(Me.lblCartState)
        Me.Controls.Add(Me.dgvCart)
        Me.Controls.Add(Me.pnlCartToolbar)
        Me.Controls.Add(Me.pnlProducts)
        Me.Controls.Add(Me.pnlSummary)
        Me.Controls.Add(Me.pnlHeader)
        Me.Name = "CtlTransactions"
        Me.Size = New Size(900, 600)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlSummary.ResumeLayout(False)
        Me.pnlProducts.ResumeLayout(False)
        Me.pnlProductToolbar.ResumeLayout(False)
        Me.pnlCartToolbar.ResumeLayout(False)
        CType(Me.numQty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numCartQty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvProducts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvCart, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub
End Class
