Option Strict On
Option Explicit On
Option Infer On

Imports System

Namespace Models

    ''' <summary>Ringkasan angka untuk halaman Dashboard (dihitung dari database).</summary>
    Public Class DashboardStats
        Public Property TotalBooks As Integer
        Public Property TotalEbooks As Integer
        Public Property TotalCategories As Integer
        Public Property TotalCustomers As Integer
        Public Property TotalTransactions As Integer
        Public Property MonthlyRevenue As Decimal
    End Class

End Namespace
