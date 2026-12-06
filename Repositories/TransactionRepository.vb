Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports SmartBookHub.Data
Imports SmartBookHub.Enums
Imports SmartBookHub.Models

Namespace Repositories

    ''' <summary>
    ''' Akses data transaksi penjualan. Penyimpanan header, detail, dan
    ''' pengurangan stok dilakukan dalam satu transaksi database dengan lock
    ''' baris (UPDLOCK) agar harga/stok tervalidasi ulang dari database dan
    ''' dua checkout bersamaan tidak menyebabkan overselling.
    ''' </summary>
    Public Class TransactionRepository

        ''' <summary>Batas nilai DECIMAL(18,2) agar tidak terjadi overflow SQL.</summary>
        Public Const MaxStorableAmount As Decimal = 9999999999999999.99D

        ''' <summary>
        ''' Menyimpan transaksi secara atomik. Harga satuan diambil dari database
        ''' (snapshot saat checkout) dan harus sama dengan harga yang diharapkan
        ''' keranjang; stok buku dikurangi dengan syarat tidak menjadi negatif.
        ''' Mengembalikan header dengan TransactionID dan TotalAmount final.
        ''' </summary>
        Public Overridable Function Create(header As TransactionModel, expectedItems As List(Of CartItemModel)) As TransactionModel
            If header Is Nothing Then
                Throw New ArgumentNullException("header")
            End If
            If expectedItems Is Nothing OrElse expectedItems.Count = 0 Then
                Throw New ArgumentException("Keranjang tidak boleh kosong.", "expectedItems")
            End If

            Using connection As SqlConnection = Database.OpenConnection()
                Using transaction As SqlTransaction = connection.BeginTransaction(IsolationLevel.ReadCommitted)
                    Try
                        If header.CustomerID.HasValue Then
                            EnsureCustomerExists(connection, transaction, header.CustomerID.Value)
                        End If

                        Dim subtotal As Decimal = 0D
                        Dim details As New List(Of TransactionDetailModel)()

                        For Each expected As CartItemModel In expectedItems
                            Dim dbPrice As Decimal
                            If expected.ProductType = ProductType.Buku Then
                                dbPrice = ValidateBookAndDecrementStock(connection, transaction, expected)
                            Else
                                dbPrice = ValidateEbook(connection, transaction, expected)
                            End If

                            If dbPrice <> expected.UnitPrice Then
                                Throw New InvalidOperationException(
                                    "Harga """ & expected.Title & """ telah berubah. Muat ulang produk lalu susun kembali keranjang.")
                            End If

                            Dim lineSubtotal As Decimal = Decimal.Round(dbPrice * expected.Quantity, 2, MidpointRounding.AwayFromZero)
                            subtotal += lineSubtotal
                            If subtotal > MaxStorableAmount Then
                                Throw New InvalidOperationException("Nilai transaksi melebihi batas yang dapat disimpan.")
                            End If

                            details.Add(New TransactionDetailModel() With {
                                .ProductType = expected.ProductType,
                                .ProductID = expected.ProductID,
                                .Quantity = expected.Quantity,
                                .Price = dbPrice,
                                .Subtotal = lineSubtotal
                            })
                        Next

                        Dim tax As Decimal = Decimal.Round(subtotal * AppConfig.TAX_RATE, 0, MidpointRounding.AwayFromZero)
                        Dim total As Decimal = subtotal + tax
                        If total > MaxStorableAmount Then
                            Throw New InvalidOperationException("Total transaksi melebihi batas yang dapat disimpan.")
                        End If

                        header.TransactionID = InsertHeader(connection, transaction, header, total)
                        For Each detail As TransactionDetailModel In details
                            detail.TransactionID = header.TransactionID
                            InsertDetail(connection, transaction, detail)
                        Next

                        transaction.Commit()

                        header.TotalAmount = total
                        Return header
                    Catch ex As Exception
                        Try
                            transaction.Rollback()
                        Catch rollbackError As Exception
                            Throw New InvalidOperationException(
                                "Penyimpanan transaksi gagal dan rollback database juga gagal.",
                                New AggregateException(ex, rollbackError))
                        End Try

                        Dim sqlError As SqlException = TryCast(ex, SqlException)
                        If sqlError IsNot Nothing AndAlso sqlError.Number = 547 Then
                            Throw New InvalidOperationException(
                                "Pelanggan atau produk yang dipilih sudah tidak tersedia.", ex)
                        End If
                        Throw
                    End Try
                End Using
            End Using
        End Function

        Private Shared Sub EnsureCustomerExists(connection As SqlConnection, transaction As SqlTransaction, customerId As Integer)
            Const sql As String = "SELECT COUNT(1) FROM dbo.Customers WITH (UPDLOCK, ROWLOCK) WHERE CustomerID = @CustomerID;"
            Using command As New SqlCommand(sql, connection, transaction)
                command.Parameters.Add(New SqlParameter("@CustomerID", SqlDbType.Int) With {.Value = customerId})
                Dim count As Integer = Convert.ToInt32(command.ExecuteScalar())
                If count = 0 Then
                    Throw New InvalidOperationException("Pelanggan yang dipilih tidak ditemukan atau sudah dihapus.")
                End If
            End Using
        End Sub

        ''' <summary>
        ''' Membaca harga dan stok buku dengan lock baris, lalu mengurangi stok
        ''' secara kondisional. Mengembalikan harga database (snapshot).
        ''' </summary>
        Private Shared Function ValidateBookAndDecrementStock(
            connection As SqlConnection,
            transaction As SqlTransaction,
            item As CartItemModel) As Decimal

            Const selectSql As String = _
                "SELECT Price, Stock FROM dbo.Books WITH (UPDLOCK, ROWLOCK) WHERE BookID = @BookID;"
            Dim dbPrice As Decimal
            Dim stock As Integer
            Using command As New SqlCommand(selectSql, connection, transaction)
                command.Parameters.Add(New SqlParameter("@BookID", SqlDbType.Int) With {.Value = item.ProductID})
                Using reader As SqlDataReader = command.ExecuteReader()
                    If Not reader.Read() Then
                        Throw New InvalidOperationException(
                            "Buku """ & item.Title & """ tidak ditemukan atau sudah dihapus. Hapus item lalu muat ulang produk.")
                    End If
                    dbPrice = reader.GetDecimal(0)
                    stock = reader.GetInt32(1)
                End Using
            End Using

            If stock < item.Quantity Then
                Throw New InvalidOperationException(
                    "Stok buku """ & item.Title & """ tidak mencukupi. Tersedia " & stock & ".")
            End If

            Const updateSql As String = _
                "UPDATE dbo.Books SET Stock = Stock - @Quantity WHERE BookID = @BookID AND Stock >= @Quantity;"
            Using command As New SqlCommand(updateSql, connection, transaction)
                command.Parameters.Add(New SqlParameter("@Quantity", SqlDbType.Int) With {.Value = item.Quantity})
                command.Parameters.Add(New SqlParameter("@BookID", SqlDbType.Int) With {.Value = item.ProductID})
                If command.ExecuteNonQuery() <> 1 Then
                    Throw New InvalidOperationException(
                        "Stok buku """ & item.Title & """ tidak mencukupi. Muat ulang produk lalu coba lagi.")
                End If
            End Using

            Return dbPrice
        End Function

        Private Shared Function ValidateEbook(
            connection As SqlConnection,
            transaction As SqlTransaction,
            item As CartItemModel) As Decimal

            Const sql As String = "SELECT Price FROM dbo.Ebooks WITH (UPDLOCK, ROWLOCK) WHERE EbookID = @EbookID;"
            Using command As New SqlCommand(sql, connection, transaction)
                command.Parameters.Add(New SqlParameter("@EbookID", SqlDbType.Int) With {.Value = item.ProductID})
                Dim result As Object = command.ExecuteScalar()
                If result Is Nothing OrElse result Is DBNull.Value Then
                    Throw New InvalidOperationException(
                        "Ebook """ & item.Title & """ tidak ditemukan atau sudah dihapus. Hapus item lalu muat ulang produk.")
                End If
                Return Convert.ToDecimal(result)
            End Using
        End Function

        Private Shared Function InsertHeader(
            connection As SqlConnection,
            transaction As SqlTransaction,
            header As TransactionModel,
            total As Decimal) As Integer

            Const sql As String = _
                "INSERT INTO dbo.Transactions (TransactionDate, CustomerID, PaymentMethod, TotalAmount) " & _
                "VALUES (@TransactionDate, @CustomerID, @PaymentMethod, @TotalAmount); " & _
                "SELECT CAST(SCOPE_IDENTITY() AS INT);"
            Using command As New SqlCommand(sql, connection, transaction)
                command.Parameters.Add(New SqlParameter("@TransactionDate", SqlDbType.DateTime2) With {.Value = header.TransactionDate})
                Dim customerParameter As New SqlParameter("@CustomerID", SqlDbType.Int)
                customerParameter.Value = If(header.CustomerID.HasValue, CObj(header.CustomerID.Value), CObj(DBNull.Value))
                command.Parameters.Add(customerParameter)
                command.Parameters.Add(New SqlParameter("@PaymentMethod", SqlDbType.NVarChar, 20) With {
                    .Value = EnumMap.PaymentToDb(header.PaymentMethod)})
                Dim totalParameter As New SqlParameter("@TotalAmount", SqlDbType.Decimal)
                totalParameter.Precision = 18
                totalParameter.Scale = 2
                totalParameter.Value = total
                command.Parameters.Add(totalParameter)
                Return Convert.ToInt32(command.ExecuteScalar())
            End Using
        End Function

        Private Shared Sub InsertDetail(
            connection As SqlConnection,
            transaction As SqlTransaction,
            detail As TransactionDetailModel)

            Const sql As String = _
                "INSERT INTO dbo.TransactionDetails " & _
                "(TransactionID, ProductType, ProductID, Quantity, Price, Subtotal) " & _
                "VALUES (@TransactionID, @ProductType, @ProductID, @Quantity, @Price, @Subtotal);"
            Using command As New SqlCommand(sql, connection, transaction)
                command.Parameters.Add(New SqlParameter("@TransactionID", SqlDbType.Int) With {.Value = detail.TransactionID})
                command.Parameters.Add(New SqlParameter("@ProductType", SqlDbType.NVarChar, 20) With {
                    .Value = EnumMap.ProductTypeToDb(detail.ProductType)})
                command.Parameters.Add(New SqlParameter("@ProductID", SqlDbType.Int) With {.Value = detail.ProductID})
                command.Parameters.Add(New SqlParameter("@Quantity", SqlDbType.Int) With {.Value = detail.Quantity})
                Dim priceParameter As New SqlParameter("@Price", SqlDbType.Decimal)
                priceParameter.Precision = 18
                priceParameter.Scale = 2
                priceParameter.Value = detail.Price
                command.Parameters.Add(priceParameter)
                Dim subtotalParameter As New SqlParameter("@Subtotal", SqlDbType.Decimal)
                subtotalParameter.Precision = 18
                subtotalParameter.Scale = 2
                subtotalParameter.Value = detail.Subtotal
                command.Parameters.Add(subtotalParameter)
                command.ExecuteNonQuery()
            End Using
        End Sub

    End Class

End Namespace
