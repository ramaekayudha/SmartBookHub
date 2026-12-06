Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports SmartBookHub.Data
Imports SmartBookHub.Enums
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Repositories

Namespace Services

    ''' <summary>
    ''' Aturan bisnis keranjang belanja (FR-07) dan pencatatan pembayaran
    ''' (FR-08). Seluruh perhitungan uang memakai Decimal dan PPN 11% dari
    ''' AppConfig.TAX_RATE (lihat docs/DECISIONS.md D-40).
    ''' </summary>
    Public Class TransactionService

        Public Const MaxQuantityPerLine As Integer = 1000000
        Private Const MaxSearchLength As Integer = 100

        Private Shared ReadOnly _checkoutGate As New Object()
        Private Shared _checkoutInProgress As Boolean

        Private ReadOnly _transactions As TransactionRepository
        Private ReadOnly _books As BookRepository
        Private ReadOnly _ebooks As EbookRepository
        Private ReadOnly _customers As CustomerRepository

        Public Sub New()
            Me.New(New TransactionRepository(), New BookRepository(), New EbookRepository(), New CustomerRepository())
        End Sub

        Public Sub New(transactions As TransactionRepository, books As BookRepository, ebooks As EbookRepository, customers As CustomerRepository)
            If transactions Is Nothing Then
                Throw New ArgumentNullException("transactions")
            End If
            If books Is Nothing Then
                Throw New ArgumentNullException("books")
            End If
            If ebooks Is Nothing Then
                Throw New ArgumentNullException("ebooks")
            End If
            If customers Is Nothing Then
                Throw New ArgumentNullException("customers")
            End If
            _transactions = transactions
            _books = books
            _ebooks = ebooks
            _customers = customers
        End Sub

        ''' <summary>
        ''' Produk yang dapat dijual (buku fisik dan ebook) untuk dipilih ke
        ''' keranjang. Akses transaksi terbuka untuk Administrator dan Operator.
        ''' </summary>
        Public Function GetProducts(searchTerm As String) As List(Of CartItemModel)
            EnsureTransactionAccess()
            Dim term As String = If(searchTerm, String.Empty).Trim()
            If term.Length > MaxSearchLength Then
                Throw New ArgumentException("Kata kunci pencarian maksimal " & MaxSearchLength & " karakter.", "searchTerm")
            End If

            Dim result As New List(Of CartItemModel)()
            Dim books As List(Of BookModel) = If(term.Length = 0, _books.GetAll(), _books.Search(term))
            For Each book As BookModel In books
                result.Add(New CartItemModel() With {
                    .ProductType = ProductType.Buku,
                    .ProductID = book.BookID,
                    .ProductCode = book.BookCode,
                    .Title = book.Title,
                    .UnitPrice = book.Price,
                    .AvailableStock = book.Stock
                })
            Next

            Dim ebooks As List(Of EbookModel) = If(term.Length = 0, _ebooks.GetAll(), _ebooks.Search(term))
            For Each ebook As EbookModel In ebooks
                result.Add(New CartItemModel() With {
                    .ProductType = ProductType.Ebook,
                    .ProductID = ebook.EbookID,
                    .ProductCode = ebook.EbookCode,
                    .Title = ebook.Title,
                    .UnitPrice = ebook.Price,
                    .AvailableStock = Nothing
                })
            Next

            result.Sort(AddressOf CompareCartItems)
            Return result
        End Function

        ''' <summary>
        ''' Daftar pelanggan untuk dipilih pada transaksi. Berbeda dengan
        ''' pengelolaan pelanggan (khusus Administrator), pemilihan pelanggan
        ''' pada transaksi tersedia bagi Administrator dan Operator.
        ''' </summary>
        Public Function GetCustomers() As List(Of CustomerModel)
            EnsureTransactionAccess()
            Return _customers.GetAll()
        End Function

        ''' <summary>
        ''' Menghitung subtotal, PPN, dan total keranjang. Dipakai UI setiap
        ''' kali isi keranjang berubah sehingga tampilan dan penyimpanan
        ''' memakai aturan yang sama.
        ''' </summary>
        Public Function CalculateTotals(items As List(Of CartItemModel)) As CartTotalsModel
            EnsureTransactionAccess()
            ValidateCart(items)
            Return ComputeTotals(items)
        End Function

        ''' <summary>
        ''' Menyimpan transaksi dan seluruh detail secara atomik. Harga, stok,
        ''' dan pelanggan divalidasi ulang dari database di TransactionRepository;
        ''' keranjang masih kosong atau metode tidak valid ditolak sebelum simpan.
        ''' </summary>
        Public Function Checkout(customerId As Integer?, paymentMethod As PaymentMethod, items As List(Of CartItemModel)) As TransactionModel
            EnsureTransactionAccess()

            If Not [Enum].IsDefined(GetType(PaymentMethod), paymentMethod) Then
                Throw New ArgumentException("Metode pembayaran tidak valid. Pilih Tunai, Transfer, atau QRIS.", "paymentMethod")
            End If

            If customerId.HasValue Then
                If customerId.Value <= 0 Then
                    Throw New ArgumentException("Pelanggan yang dipilih tidak valid.", "customerId")
                End If
                If _customers.GetByID(customerId.Value) Is Nothing Then
                    Throw New InvalidOperationException("Pelanggan yang dipilih tidak ditemukan atau sudah dihapus.")
                End If
            End If

            ValidateCart(items)
            Dim totals As CartTotalsModel = ComputeTotals(items)
            Dim snapshot As List(Of CartItemModel) = SnapshotItems(items)

            If Not TryBeginCheckout() Then
                Throw New InvalidOperationException("Checkout sedang diproses. Tunggu hingga selesai sebelum menekan tombol lagi.")
            End If
            Try
                Dim header As New TransactionModel() With {
                    .TransactionDate = DateTime.Now,
                    .CustomerID = customerId,
                    .PaymentMethod = paymentMethod,
                    .TotalAmount = totals.Total
                }
                Return _transactions.Create(header, snapshot)
            Finally
                EndCheckout()
            End Try
        End Function

        Private Function ComputeTotals(items As List(Of CartItemModel)) As CartTotalsModel
            Dim subtotal As Decimal = 0D
            For Each item As CartItemModel In items
                Dim lineSubtotal As Decimal = Decimal.Round(item.UnitPrice * item.Quantity, 2, MidpointRounding.AwayFromZero)
                If lineSubtotal > TransactionRepository.MaxStorableAmount Then
                    Throw New ArgumentException("Nilai item """ & item.Title & """ melebihi batas yang dapat disimpan.")
                End If
                subtotal += lineSubtotal
            Next

            If subtotal > TransactionRepository.MaxStorableAmount Then
                Throw New InvalidOperationException("Nilai transaksi melebihi batas yang dapat disimpan.")
            End If

            Dim tax As Decimal = Decimal.Round(subtotal * AppConfig.TAX_RATE, 0, MidpointRounding.AwayFromZero)
            Dim total As Decimal = subtotal + tax
            If total > TransactionRepository.MaxStorableAmount Then
                Throw New InvalidOperationException("Total transaksi melebihi batas yang dapat disimpan.")
            End If

            Return New CartTotalsModel() With {
                .Subtotal = subtotal,
                .Tax = tax,
                .Total = total
            }
        End Function

        Private Shared Sub ValidateCart(items As List(Of CartItemModel))
            If items Is Nothing OrElse items.Count = 0 Then
                Throw New InvalidOperationException("Keranjang masih kosong. Tambahkan minimal satu produk sebelum checkout.")
            End If

            Dim seen As New HashSet(Of String)(StringComparer.Ordinal)
            For Each item As CartItemModel In items
                If item Is Nothing Then
                    Throw New ArgumentException("Keranjang berisi item yang tidak valid.")
                End If
                If item.ProductType <> ProductType.Buku AndAlso item.ProductType <> ProductType.Ebook Then
                    Throw New ArgumentException("Jenis produk tidak dikenal.")
                End If
                If item.ProductID <= 0 Then
                    Throw New ArgumentException("Produk pada keranjang tidak valid.")
                End If
                If item.Quantity <= 0 Then
                    Throw New ArgumentException("Kuantitas setiap item harus lebih dari nol.")
                End If
                If item.Quantity > MaxQuantityPerLine Then
                    Throw New ArgumentException("Kuantitas maksimal per item adalah " & MaxQuantityPerLine & ".")
                End If
                If item.UnitPrice < 0D OrElse item.UnitPrice > TransactionRepository.MaxStorableAmount Then
                    Throw New ArgumentException("Harga produk """ & If(item.Title, "") & """ tidak valid.")
                End If

                Dim key As String = item.ProductType.ToString() & ":" & item.ProductID.ToString()
                If Not seen.Add(key) Then
                    Throw New InvalidOperationException(
                        "Produk """ & item.Title & """ sudah ada di keranjang. Ubah kuantitasnya saja.")
                End If

                If item.ProductType = ProductType.Buku AndAlso item.AvailableStock.HasValue AndAlso item.Quantity > item.AvailableStock.Value Then
                    Throw New InvalidOperationException(
                        "Kuantitas buku """ & item.Title & """ melebihi stok tersedia (" & item.AvailableStock.Value & ").")
                End If
            Next
        End Sub

        Private Shared Function SnapshotItems(items As List(Of CartItemModel)) As List(Of CartItemModel)
            Dim snapshot As New List(Of CartItemModel)()
            For Each item As CartItemModel In items
                snapshot.Add(New CartItemModel() With {
                    .ProductType = item.ProductType,
                    .ProductID = item.ProductID,
                    .ProductCode = item.ProductCode,
                    .Title = item.Title,
                    .UnitPrice = item.UnitPrice,
                    .Quantity = item.Quantity,
                    .AvailableStock = item.AvailableStock
                })
            Next
            Return snapshot
        End Function

        Private Shared Function CompareCartItems(left As CartItemModel, right As CartItemModel) As Integer
            Dim byType As Integer = left.ProductType.CompareTo(right.ProductType)
            If byType <> 0 Then
                Return byType
            End If
            Return String.Compare(If(left.Title, String.Empty), If(right.Title, String.Empty), StringComparison.CurrentCultureIgnoreCase)
        End Function

        Private Shared Function TryBeginCheckout() As Boolean
            SyncLock _checkoutGate
                If _checkoutInProgress Then
                    Return False
                End If
                _checkoutInProgress = True
                Return True
            End SyncLock
        End Function

        Private Shared Sub EndCheckout()
            SyncLock _checkoutGate
                _checkoutInProgress = False
            End SyncLock
        End Sub

        Private Shared Sub EnsureTransactionAccess()
            If Not (SessionContext.HasRole(UserRole.Administrator) OrElse SessionContext.HasRole(UserRole.[Operator])) Then
                Throw New UnauthorizedAccessException("Modul transaksi hanya dapat diakses Administrator atau Operator.")
            End If
        End Sub

    End Class

End Namespace
