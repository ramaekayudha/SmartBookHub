Option Strict On
Option Explicit On
Option Infer On

Namespace Models

    ''' <summary>Representasi satu baris tabel dbo.Customers.</summary>
    Public Class CustomerModel
        Public Property CustomerID As Integer
        Public Property CustomerName As String
        Public Property Phone As String
        Public Property Email As String
        Public Property Address As String
    End Class

End Namespace
