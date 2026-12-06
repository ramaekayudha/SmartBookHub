Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports SmartBookHub.Enums

Namespace Models

    ''' <summary>Representasi satu baris tabel dbo.Books (buku fisik).</summary>
    Public Class BookModel
        Public Property BookID As Integer
        Public Property BookCode As String
        Public Property Title As String
        Public Property Author As String
        Public Property ISBN As String
        Public Property CategoryID As Integer?
        ''' <summary>Nama kategori hasil join, hanya untuk tampilan.</summary>
        Public Property CategoryName As String
        Public Property Price As Decimal
        Public Property Stock As Integer
        Public Property CoverPath As String
        Public Property ProductType As ProductType
    End Class

End Namespace
