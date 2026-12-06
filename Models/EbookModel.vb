Option Strict On
Option Explicit On
Option Infer On

Imports System

Namespace Models

    ''' <summary>Representasi satu baris tabel dbo.Ebooks.</summary>
    Public Class EbookModel
        Public Property EbookID As Integer
        Public Property EbookCode As String
        Public Property Title As String
        Public Property Author As String
        Public Property CategoryID As Integer?
        ''' <summary>Nama kategori hasil join, hanya untuk tampilan.</summary>
        Public Property CategoryName As String
        Public Property Price As Decimal
        Public Property CoverPath As String
        Public Property PdfPath As String
    End Class

End Namespace
