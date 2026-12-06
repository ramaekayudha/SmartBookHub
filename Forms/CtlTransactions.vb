Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Enums
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Services

''' <summary>
''' Halaman transaksi penjualan (FR-07 keranjang, FR-08 metode pembayaran).
''' Seluruh perhitungan dan validasi berada di TransactionService; halaman ini
''' hanya mengatur interaksi UI dan menampilkan hasil.
''' </summary>
Public Class CtlTransactions

    Private ReadOnly _service As New TransactionService()
    Private _products As New List(Of CartItemModel)()
    Private _cart As New List(Of CartItemModel)()
    Private _customers As New List(Of CustomerModel)()
    Private _checkoutAllowed As Boolean
    Private _cartTotalsValid As Boolean = True

    ''' <summary>Seam pengujian: mengganti refresh produk pasca-checkout.</summary>
    Private Shared _checkoutRefreshOverride As Action

    Public Sub New()
        InitializeComponent()
        ApplyTheme()
    End Sub

    Private Sub ApplyTheme()
        UiTheme.StylePrimaryButton(Me.btnCheckout)
        UiTheme.StyleSecondaryButton(Me.btnReload)
        UiTheme.StyleSecondaryButton(Me.btnProductSearch)
        UiTheme.StyleSecondaryButton(Me.btnAddToCart)
        UiTheme.StyleSecondaryButton(Me.btnUpdateQty)
        UiTheme.StyleSecondaryButton(Me.btnRemoveItem)

        StyleGrid(Me.dgvProducts)
        StyleGrid(Me.dgvCart)

        Me.btnUpdateQty.Enabled = False
        Me.btnRemoveItem.Enabled = False
        Me.numCartQty.Enabled = False
        Me.btnAddToCart.Enabled = False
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

    Private Sub CtlTransactions_Load(sender As Object, e As EventArgs) Handles Me.Load
        If DesignMode Then
            Return
        End If
        Me.cboPayment.SelectedIndex = 0
        LoadReferenceData()
    End Sub

    Private Sub LoadReferenceData()
        Try
            LoadProducts()
            LoadCustomers()
            _checkoutAllowed = True
            Me.btnAddToCart.Enabled = True
            SetCartTotalsValid(True)
            UpdateCartState()
        Catch ex As UnauthorizedAccessException
            ShowState("Anda tidak memiliki akses ke modul transaksi.", UiTheme.Danger)
            DisableOperations()
        Catch ex As Exception
            ShowState("Gagal memuat data transaksi. Periksa koneksi database lalu coba lagi.", UiTheme.Danger)
            DisableOperations()
        End Try
    End Sub

    Private Sub DisableOperations()
        _checkoutAllowed = False
        Me.btnAddToCart.Enabled = False
        Me.btnReload.Enabled = False
        Me.btnProductSearch.Enabled = False
        UpdateCheckoutButtonState()
    End Sub

    Private Sub LoadProducts()
        _products = _service.GetProducts(Me.txtProductSearch.Text)
        FillProductGrid()
    End Sub

    Private Sub LoadCustomers()
        Dim previousId As Integer? = SelectedCustomerId()
        _customers = _service.GetCustomers()

        Me.cboCustomer.BeginUpdate()
        Try
            Me.cboCustomer.Items.Clear()
            Me.cboCustomer.Items.Add("— Tanpa pelanggan (Umum) —")
            For Each customer As CustomerModel In _customers
                Dim label As String = customer.CustomerName
                If Not String.IsNullOrWhiteSpace(customer.Phone) Then
                    label &= "  ·  " & customer.Phone
                End If
                Me.cboCustomer.Items.Add(label)
            Next

            Dim restoreIndex As Integer = 0
            If previousId.HasValue Then
                For i As Integer = 0 To _customers.Count - 1
                    If _customers(i).CustomerID = previousId.Value Then
                        restoreIndex = i + 1
                        Exit For
                    End If
                Next
            End If
            Me.cboCustomer.SelectedIndex = restoreIndex
        Finally
            Me.cboCustomer.EndUpdate()
        End Try
    End Sub

    Private Function SelectedCustomerId() As Integer?
        Dim index As Integer = Me.cboCustomer.SelectedIndex
        If index <= 0 OrElse index - 1 >= _customers.Count Then
            Return Nothing
        End If
        Return _customers(index - 1).CustomerID
    End Function

    Private Function SelectedCustomerName(customerId As Integer) As String
        For Each customer As CustomerModel In _customers
            If customer.CustomerID = customerId Then
                Return customer.CustomerName
            End If
        Next
        Return "Pelanggan"
    End Function

    Private Sub FillProductGrid()
        Me.dgvProducts.Rows.Clear()
        For Each product As CartItemModel In _products
            Dim stockText As String = If(product.ProductType = ProductType.Buku AndAlso product.AvailableStock.HasValue,
                                         product.AvailableStock.Value.ToString(), "—")
            Dim index As Integer = Me.dgvProducts.Rows.Add(
                ProductTypeLabel(product.ProductType),
                product.ProductCode,
                product.Title,
                Formatter.Rupiah(product.UnitPrice),
                stockText)
            Me.dgvProducts.Rows(index).Tag = product
        Next
        Me.dgvProducts.ClearSelection()
    End Sub

    Private Shared Function ProductTypeLabel(productType As ProductType) As String
        Return If(productType = ProductType.Ebook, "Ebook", "Buku")
    End Function

    Private Sub dgvProducts_SelectionChanged(sender As Object, e As EventArgs) Handles dgvProducts.SelectionChanged
        Dim product As CartItemModel = GetSelectedProduct()
        If product Is Nothing Then
            Return
        End If

        Dim maxQuantity As Decimal = TransactionService.MaxQuantityPerLine
        If product.ProductType = ProductType.Buku AndAlso product.AvailableStock.HasValue AndAlso product.AvailableStock.Value > 0 Then
            maxQuantity = Math.Min(product.AvailableStock.Value, TransactionService.MaxQuantityPerLine)
        End If
        Me.numQty.Maximum = maxQuantity
        If Me.numQty.Value > maxQuantity Then
            Me.numQty.Value = maxQuantity
        End If
    End Sub

    Private Sub dgvProducts_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProducts.CellDoubleClick
        If e.RowIndex >= 0 Then
            btnAddToCart.PerformClick()
        End If
    End Sub

    Private Sub btnProductSearch_Click(sender As Object, e As EventArgs) Handles btnProductSearch.Click
        SearchProducts()
    End Sub

    Private Sub txtProductSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtProductSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            SearchProducts()
        End If
    End Sub

    Private Sub SearchProducts()
        Try
            LoadProducts()
        Catch ex As ArgumentException
            MessageBox.Show(Me, ex.Message, "Pencarian", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show(Me, "Gagal memuat daftar produk. Periksa koneksi database.", "Kesalahan",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        Me.txtProductSearch.Clear()
        LoadReferenceData()
    End Sub

    Private Sub btnAddToCart_Click(sender As Object, e As EventArgs) Handles btnAddToCart.Click
        Dim product As CartItemModel = GetSelectedProduct()
        If product Is Nothing Then
            MessageBox.Show(Me, "Pilih produk terlebih dahulu pada daftar produk.", "Keranjang",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.dgvProducts.Focus()
            Return
        End If

        Dim quantity As Integer = Convert.ToInt32(Me.numQty.Value)
        Dim newItem As CartItemModel = CloneItem(product)
        newItem.Quantity = quantity

        Dim prospective As List(Of CartItemModel) = CloneCart(_cart)
        prospective.Add(newItem)

        Dim totals As CartTotalsModel
        Try
            totals = _service.CalculateTotals(prospective)
        Catch ex As InvalidOperationException
            MessageBox.Show(Me, ex.Message, "Keranjang", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        Catch ex As ArgumentException
            MessageBox.Show(Me, ex.Message, "Keranjang", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End Try

        _cart = prospective
        FillCart()
        UpdateSummary(totals)
        UpdateCartState()
    End Sub

    Private Sub dgvCart_SelectionChanged(sender As Object, e As EventArgs) Handles dgvCart.SelectionChanged
        Dim item As CartItemModel = GetSelectedCartItem()
        Dim hasSelection As Boolean = item IsNot Nothing
        Me.btnUpdateQty.Enabled = hasSelection
        Me.btnRemoveItem.Enabled = hasSelection
        Me.numCartQty.Enabled = hasSelection

        If hasSelection Then
            Dim maxQuantity As Decimal = TransactionService.MaxQuantityPerLine
            If item.ProductType = ProductType.Buku AndAlso item.AvailableStock.HasValue AndAlso item.AvailableStock.Value > 0 Then
                maxQuantity = Math.Min(item.AvailableStock.Value, TransactionService.MaxQuantityPerLine)
            End If
            Me.numCartQty.Maximum = maxQuantity
            Me.numCartQty.Value = Math.Min(Math.Max(item.Quantity, 1), CInt(maxQuantity))
        End If
    End Sub

    Private Sub btnUpdateQty_Click(sender As Object, e As EventArgs) Handles btnUpdateQty.Click
        Dim selected As CartItemModel = GetSelectedCartItem()
        If selected Is Nothing Then
            Return
        End If

        Dim quantity As Integer = Convert.ToInt32(Me.numCartQty.Value)
        Dim prospective As New List(Of CartItemModel)()
        For Each item As CartItemModel In _cart
            Dim copy As CartItemModel = CloneItem(item)
            If ReferenceEquals(item, selected) Then
                copy.Quantity = quantity
            End If
            prospective.Add(copy)
        Next

        Dim totals As CartTotalsModel
        Try
            totals = _service.CalculateTotals(prospective)
        Catch ex As InvalidOperationException
            MessageBox.Show(Me, ex.Message, "Keranjang", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        Catch ex As ArgumentException
            MessageBox.Show(Me, ex.Message, "Keranjang", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End Try

        _cart = prospective
        FillCart()
        UpdateSummary(totals)
        UpdateCartState()
    End Sub

    Private Sub btnRemoveItem_Click(sender As Object, e As EventArgs) Handles btnRemoveItem.Click
        Dim selected As CartItemModel = GetSelectedCartItem()
        If selected Is Nothing Then
            Return
        End If

        Dim prospective As New List(Of CartItemModel)()
        For Each item As CartItemModel In _cart
            If Not ReferenceEquals(item, selected) Then
                prospective.Add(CloneItem(item))
            End If
        Next

        _cart = prospective
        FillCart()
        UpdateSummaryForCart()
        UpdateCartState()
    End Sub

    Private Sub btnCheckout_Click(sender As Object, e As EventArgs) Handles btnCheckout.Click
        If _cart.Count = 0 Then
            MessageBox.Show(Me, "Keranjang masih kosong. Tambahkan produk sebelum checkout.", "Keranjang",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If Not _cartTotalsValid Then
            MessageBox.Show(Me, "Ringkasan keranjang tidak valid. Perbaiki item keranjang lalu coba lagi.", "Keranjang",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Me.cboPayment.SelectedIndex < 0 Then
            MessageBox.Show(Me, "Pilih metode pembayaran terlebih dahulu.", "Pembayaran",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim payment As PaymentMethod = CType(Me.cboPayment.SelectedIndex + 1, PaymentMethod)
        Dim customerId As Integer? = SelectedCustomerId()
        Dim customerLabel As String = If(customerId.HasValue, SelectedCustomerName(customerId.Value), "Tanpa pelanggan (Umum)")

        Dim totals As CartTotalsModel
        Try
            totals = _service.CalculateTotals(_cart)
        Catch ex As Exception
            SetSummaryUnavailable()
            ShowState("Total keranjang tidak dapat dihitung. Periksa item lalu coba lagi.", UiTheme.Danger)
            SetCartTotalsValid(False)
            MessageBox.Show(Me, ex.Message, "Keranjang", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End Try

        Dim confirmation As String =
            "Pelanggan: " & customerLabel & Environment.NewLine &
            "Metode pembayaran: " & Convert.ToString(Me.cboPayment.SelectedItem) & Environment.NewLine &
            "Jumlah baris: " & _cart.Count.ToString() & Environment.NewLine & Environment.NewLine &
            "Subtotal: " & Formatter.Rupiah(totals.Subtotal) & Environment.NewLine &
            "PPN (11%): " & Formatter.Rupiah(totals.Tax) & Environment.NewLine &
            "Total: " & Formatter.Rupiah(totals.Total) & Environment.NewLine & Environment.NewLine &
            "Simpan transaksi ini?"

        Me.btnCheckout.Enabled = False
        Try
            Dim answer As DialogResult = MessageBox.Show(Me, confirmation, "Konfirmasi Pembayaran",
                                                         MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                                                         MessageBoxDefaultButton.Button2)
            If answer <> DialogResult.Yes Then
                Return
            End If

            Me.UseWaitCursor = True

            Dim saved As TransactionModel
            Try
                saved = _service.Checkout(customerId, payment, _cart)
            Catch ex As InvalidOperationException
                MessageBox.Show(Me, ex.Message, "Checkout Tidak Dapat Diproses", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            Catch ex As ArgumentException
                MessageBox.Show(Me, ex.Message, "Checkout Tidak Dapat Diproses", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            Catch ex As UnauthorizedAccessException
                MessageBox.Show(Me, "Anda tidak memiliki akses untuk melakukan transaksi.", "Akses Ditolak",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            Catch ex As Exception
                MessageBox.Show(Me, "Transaksi gagal disimpan. Periksa koneksi database lalu coba lagi.", "Kesalahan",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End Try

            ResetUiAfterSuccessfulCheckout()

            MessageBox.Show(Me, CheckoutCompletion.SuccessMessage(saved), "Pembayaran Berhasil",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

            Dim refreshSucceeded As Boolean = CheckoutCompletion.TryRefresh(AddressOf RefreshProductsAfterCheckout)
            If Not refreshSucceeded Then
                MessageBox.Show(Me, CheckoutCompletion.RefreshFailureMessage, "Peringatan",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                ShowState("Transaksi tersimpan, tetapi daftar produk gagal dimuat ulang. " &
                          "Klik ""Muat Ulang"" untuk mencoba lagi.", UiTheme.Warning)
            End If
        Finally
            Me.UseWaitCursor = False
            UpdateCheckoutButtonState()
        End Try
    End Sub

    ''' <summary>
    ''' Membersihkan tampilan setelah transaksi terkonfirmasi tersimpan.
    ''' Kegagalan UI di tahap ini tidak boleh dilaporkan sebagai transaksi gagal.
    ''' </summary>
    Private Sub ResetUiAfterSuccessfulCheckout()
        Try
            _cart.Clear()
            FillCart()
            SetSummaryValues(0D, 0D, 0D)
            SetCartTotalsValid(True)
            UpdateCartState()
            If Me.cboCustomer.Items.Count > 0 Then
                Me.cboCustomer.SelectedIndex = 0
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub RefreshProductsAfterCheckout()
        If _checkoutRefreshOverride IsNot Nothing Then
            _checkoutRefreshOverride()
            Return
        End If
        If CheckoutCompletion.IsRefreshFailureInjected() Then
            Throw New InvalidOperationException("Simulasi kegagalan pemuatan ulang daftar produk (H1).")
        End If
        LoadProducts()
    End Sub

    Private Sub FillCart()
        Me.dgvCart.Rows.Clear()
        For Each item As CartItemModel In _cart
            Dim lineSubtotal As Decimal = Decimal.Round(item.UnitPrice * item.Quantity, 2, MidpointRounding.AwayFromZero)
            Dim index As Integer = Me.dgvCart.Rows.Add(
                ProductTypeLabel(item.ProductType),
                item.Title,
                Formatter.Rupiah(item.UnitPrice),
                item.Quantity.ToString(),
                Formatter.Rupiah(lineSubtotal))
            Me.dgvCart.Rows(index).Tag = item
        Next
        Me.dgvCart.ClearSelection()
        Me.btnUpdateQty.Enabled = False
        Me.btnRemoveItem.Enabled = False
        Me.numCartQty.Enabled = False
    End Sub

    Private Sub UpdateSummaryForCart()
        If _cart.Count = 0 Then
            SetSummaryValues(0D, 0D, 0D)
            SetCartTotalsValid(True)
            Return
        End If
        Try
            UpdateSummary(_service.CalculateTotals(_cart))
        Catch ex As Exception
            SetSummaryUnavailable()
            ShowState("Total keranjang tidak dapat dihitung. Periksa item keranjang lalu coba lagi.", UiTheme.Danger)
            SetCartTotalsValid(False)
        End Try
    End Sub

    Private Sub UpdateSummary(totals As CartTotalsModel)
        SetSummaryValues(totals.Subtotal, totals.Tax, totals.Total)
        SetCartTotalsValid(True)
    End Sub

    Private Sub SetSummaryValues(subtotal As Decimal, tax As Decimal, total As Decimal)
        Me.lblSubtotalValue.Text = Formatter.Rupiah(subtotal)
        Me.lblTaxValue.Text = Formatter.Rupiah(tax)
        Me.lblTotalValue.Text = Formatter.Rupiah(total)
    End Sub

    ''' <summary>
    ''' Kondisi gagal dihitung: jangan tampilkan angka nol yang tampak valid,
    ''' dan blokir checkout sampai ringkasan berhasil dihitung kembali.
    ''' </summary>
    Private Sub SetSummaryUnavailable()
        Me.lblSubtotalValue.Text = "—"
        Me.lblTaxValue.Text = "—"
        Me.lblTotalValue.Text = "—"
    End Sub

    Private Sub SetCartTotalsValid(valid As Boolean)
        _cartTotalsValid = valid
        If valid AndAlso _cart.Count > 0 Then
            Me.lblCartState.Visible = False
        End If
        UpdateCheckoutButtonState()
    End Sub

    Private Sub UpdateCheckoutButtonState()
        Me.btnCheckout.Enabled = _checkoutAllowed AndAlso _cartTotalsValid
    End Sub

    Private Sub UpdateCartState()
        If _cart.Count = 0 Then
            ShowState("Keranjang kosong. Pilih produk di atas lalu klik ""Tambah ke Keranjang"".",
                      UiTheme.SecondaryText)
        ElseIf _cartTotalsValid Then
            Me.lblCartState.Visible = False
        End If
    End Sub

    Private Sub ShowState(message As String, color As Color)
        Me.lblCartState.ForeColor = color
        Me.lblCartState.Text = message
        Me.lblCartState.Visible = True
        Me.lblCartState.BringToFront()
    End Sub

    Private Function GetSelectedProduct() As CartItemModel
        If Me.dgvProducts.SelectedRows.Count = 0 Then
            Return Nothing
        End If
        Return TryCast(Me.dgvProducts.SelectedRows(0).Tag, CartItemModel)
    End Function

    Private Function GetSelectedCartItem() As CartItemModel
        If Me.dgvCart.SelectedRows.Count = 0 Then
            Return Nothing
        End If
        Return TryCast(Me.dgvCart.SelectedRows(0).Tag, CartItemModel)
    End Function

    Private Shared Function CloneItem(item As CartItemModel) As CartItemModel
        Return New CartItemModel() With {
            .ProductType = item.ProductType,
            .ProductID = item.ProductID,
            .ProductCode = item.ProductCode,
            .Title = item.Title,
            .UnitPrice = item.UnitPrice,
            .Quantity = item.Quantity,
            .AvailableStock = item.AvailableStock
        }
    End Function

    Private Shared Function CloneCart(items As List(Of CartItemModel)) As List(Of CartItemModel)
        Dim copy As New List(Of CartItemModel)()
        For Each item As CartItemModel In items
            copy.Add(CloneItem(item))
        Next
        Return copy
    End Function

End Class
