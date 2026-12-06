Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Data.SqlClient
Imports SmartBookHub.Enums
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Repositories

Namespace Services

    ''' <summary>
    ''' Aturan bisnis pelanggan (FR-06). Otorisasi diperiksa di service, bukan
    ''' hanya di UI. Batas panjang mengikuti schema dbo.Customers; tidak ada
    ''' unique index tambahan karena nama pelanggan boleh sama.
    ''' </summary>
    Public Class CustomerService

        Public Const MaxNameLength As Integer = 150
        Public Const MaxPhoneLength As Integer = 30
        Public Const MaxEmailLength As Integer = 150
        Public Const MaxAddressLength As Integer = 300

        Private ReadOnly _repository As CustomerRepository

        Public Sub New()
            Me.New(New CustomerRepository())
        End Sub

        Public Sub New(repository As CustomerRepository)
            If repository Is Nothing Then
                Throw New ArgumentNullException("repository")
            End If
            _repository = repository
        End Sub

        Public Function GetCustomers(searchTerm As String) As List(Of CustomerModel)
            EnsureAdministrator()
            Dim term As String = If(searchTerm, String.Empty).Trim()
            If term.Length = 0 Then
                Return _repository.GetAll()
            End If
            Return _repository.Search(term)
        End Function

        Public Function GetCustomer(customerId As Integer) As CustomerModel
            EnsureAdministrator()
            If customerId <= 0 Then
                Return Nothing
            End If
            Return _repository.GetByID(customerId)
        End Function

        Public Function Create(customer As CustomerModel) As CustomerModel
            EnsureAdministrator()
            Dim clean As CustomerModel = Validate(customer)
            clean.CustomerID = _repository.Create(clean)
            Return clean
        End Function

        Public Sub Update(customer As CustomerModel)
            EnsureAdministrator()
            If customer Is Nothing Then
                Throw New ArgumentNullException("customer")
            End If
            If customer.CustomerID <= 0 Then
                Throw New ArgumentException("Pelanggan yang akan diubah tidak valid.", "customer")
            End If

            Dim clean As CustomerModel = Validate(customer)
            clean.CustomerID = customer.CustomerID

            If _repository.GetByID(clean.CustomerID) Is Nothing Then
                Throw New InvalidOperationException("Pelanggan tidak ditemukan atau sudah dihapus.")
            End If

            _repository.Update(clean)
        End Sub

        Public Sub Delete(customerId As Integer)
            EnsureAdministrator()
            If customerId <= 0 Then
                Throw New ArgumentException("Pelanggan yang akan dihapus tidak valid.", "customerId")
            End If

            If _repository.GetByID(customerId) Is Nothing Then
                Throw New InvalidOperationException("Pelanggan tidak ditemukan atau sudah dihapus.")
            End If

            Dim transactionCount As Integer = _repository.CountTransactions(customerId)
            If transactionCount > 0 Then
                Throw New InvalidOperationException(
                    "Pelanggan tidak dapat dihapus karena sudah digunakan pada " & transactionCount & " transaksi.")
            End If

            Try
                _repository.Delete(customerId)
            Catch ex As SqlException When ex.Number = 547
                Throw New InvalidOperationException(
                    "Pelanggan tidak dapat dihapus karena masih direferensikan data lain.", ex)
            End Try
        End Sub

        Private Shared Sub EnsureAdministrator()
            If Not SessionContext.HasRole(UserRole.Administrator) Then
                Throw New UnauthorizedAccessException("Modul pelanggan hanya dapat diakses Administrator.")
            End If
        End Sub

        Private Shared Function Validate(customer As CustomerModel) As CustomerModel
            If customer Is Nothing Then
                Throw New ArgumentNullException("customer")
            End If

            Dim clean As New CustomerModel()
            clean.CustomerName = RequireText(customer.CustomerName, "Nama pelanggan", MaxNameLength)
            clean.Phone = OptionalText(customer.Phone, "Nomor telepon", MaxPhoneLength)
            clean.Email = OptionalText(customer.Email, "Email", MaxEmailLength)
            clean.Address = OptionalText(customer.Address, "Alamat", MaxAddressLength)

            If clean.Phone IsNot Nothing AndAlso Not IsValidPhone(clean.Phone) Then
                Throw New ArgumentException(
                    "Nomor telepon hanya boleh berisi angka, spasi, tanda +, -, titik, dan kurung.", "customer")
            End If

            If clean.Email IsNot Nothing AndAlso Not IsValidEmail(clean.Email) Then
                Throw New ArgumentException(
                    "Format email tidak valid, contoh: nama@contoh.com.", "customer")
            End If

            Return clean
        End Function

        Private Shared Function RequireText(value As String, fieldName As String, maxLength As Integer) As String
            Dim clean As String = If(value, String.Empty).Trim()
            If clean.Length = 0 Then
                Throw New ArgumentException(fieldName & " wajib diisi.")
            End If
            If clean.Length > maxLength Then
                Throw New ArgumentException(fieldName & " maksimal " & maxLength & " karakter.")
            End If
            Return clean
        End Function

        Private Shared Function OptionalText(value As String, fieldName As String, maxLength As Integer) As String
            Dim clean As String = If(value, String.Empty).Trim()
            If clean.Length = 0 Then
                Return Nothing
            End If
            If clean.Length > maxLength Then
                Throw New ArgumentException(fieldName & " maksimal " & maxLength & " karakter.")
            End If
            Return clean
        End Function

        ''' <summary>
        ''' Format telepon internasional-safe: digit ASCII, spasi, -, titik,
        ''' kurung, dan satu tanda + di awal; wajib memuat minimal satu digit.
        ''' </summary>
        Private Shared Function IsValidPhone(value As String) As Boolean
            Dim hasDigit As Boolean = False
            For index As Integer = 0 To value.Length - 1
                Dim current As Char = value(index)
                If current >= "0"c AndAlso current <= "9"c Then
                    hasDigit = True
                ElseIf current = "+"c Then
                    If index <> 0 Then
                        Return False
                    End If
                ElseIf current <> " "c AndAlso current <> "-"c AndAlso current <> "("c AndAlso current <> ")"c AndAlso current <> "."c Then
                    Return False
                End If
            Next
            Return hasDigit
        End Function

        ''' <summary>Validasi email dasar tanpa regex: satu @, tanpa spasi, domain berlabel.</summary>
        Private Shared Function IsValidEmail(value As String) As Boolean
            For Each character As Char In value
                If Char.IsWhiteSpace(character) Then
                    Return False
                End If
            Next

            Dim atIndex As Integer = value.IndexOf("@"c)
            If atIndex <= 0 OrElse atIndex <> value.LastIndexOf("@"c) Then
                Return False
            End If

            Dim domain As String = value.Substring(atIndex + 1)
            If domain.Length < 3 OrElse domain.IndexOf("."c) < 0 Then
                Return False
            End If

            For Each label As String In domain.Split("."c)
                If label.Length = 0 Then
                    Return False
                End If
            Next

            Return True
        End Function

    End Class

End Namespace
