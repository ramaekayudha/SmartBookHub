Option Strict On
Option Explicit On
Option Infer On

Imports System

Namespace Enums

    ''' <summary>Role pengguna sesuai SRS (Administrator / Operator).</summary>
    Public Enum UserRole
        Administrator = 1
        [Operator] = 2
    End Enum

    ''' <summary>Metode pembayaran sesuai SRS (Bab XIII).</summary>
    Public Enum PaymentMethod
        Tunai = 1
        Transfer = 2
        QRIS = 3
    End Enum

    ''' <summary>Jenis produk yang dipakai pada transaksi dan detail.</summary>
    Public Enum ProductType
        Buku = 1
        Ebook = 2
    End Enum

    ''' <summary>
    ''' Pemetaan enum ke string database yang stabil. Nilai enum TIDAK disimpan
    ''' sebagai ordinal agar aman ketika urutan enum berubah (lihat SKILL.md 11).
    ''' </summary>
    Public Module EnumMap

        Public Function RoleToDb(value As UserRole) As String
            Select Case value
                Case UserRole.Administrator
                    Return "Administrator"
                Case UserRole.[Operator]
                    Return "Operator"
                Case Else
                    Throw New ArgumentOutOfRangeException("value")
            End Select
        End Function

        Public Function RoleFromDb(value As String) As UserRole
            If String.Equals(value, "Administrator", StringComparison.OrdinalIgnoreCase) Then
                Return UserRole.Administrator
            End If
            If String.Equals(value, "Operator", StringComparison.OrdinalIgnoreCase) Then
                Return UserRole.[Operator]
            End If
            Throw New ArgumentException("Role tidak dikenal: " & If(value Is Nothing, "", value), "value")
        End Function

        Public Function PaymentToDb(value As PaymentMethod) As String
            Select Case value
                Case PaymentMethod.Tunai
                    Return "Tunai"
                Case PaymentMethod.Transfer
                    Return "Transfer"
                Case PaymentMethod.QRIS
                    Return "QRIS"
                Case Else
                    Throw New ArgumentOutOfRangeException("value")
            End Select
        End Function

        Public Function PaymentFromDb(value As String) As PaymentMethod
            If String.Equals(value, "Tunai", StringComparison.OrdinalIgnoreCase) Then
                Return PaymentMethod.Tunai
            End If
            If String.Equals(value, "Transfer", StringComparison.OrdinalIgnoreCase) Then
                Return PaymentMethod.Transfer
            End If
            If String.Equals(value, "QRIS", StringComparison.OrdinalIgnoreCase) Then
                Return PaymentMethod.QRIS
            End If
            Throw New ArgumentException("Metode pembayaran tidak dikenal: " & If(value Is Nothing, "", value), "value")
        End Function

        Public Function ProductTypeToDb(value As ProductType) As String
            Select Case value
                Case ProductType.Buku
                    Return "Buku"
                Case ProductType.Ebook
                    Return "Ebook"
                Case Else
                    Throw New ArgumentOutOfRangeException("value")
            End Select
        End Function

        Public Function ProductTypeFromDb(value As String) As ProductType
            If String.Equals(value, "Buku", StringComparison.OrdinalIgnoreCase) Then
                Return ProductType.Buku
            End If
            If String.Equals(value, "Ebook", StringComparison.OrdinalIgnoreCase) Then
                Return ProductType.Ebook
            End If
            Throw New ArgumentException("Jenis produk tidak dikenal: " & If(value Is Nothing, "", value), "value")
        End Function

    End Module

End Namespace
