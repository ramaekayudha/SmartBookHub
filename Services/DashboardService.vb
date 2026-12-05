Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports SmartBookHub.Enums
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Repositories

Namespace Services

    ''' <summary>Service ringkasan dashboard (khusus role Administrator).</summary>
    Public Class DashboardService

        Private ReadOnly _repository As DashboardRepository

        Public Sub New()
            _repository = New DashboardRepository()
        End Sub

        Public Function GetStats() As DashboardStats
            If Not SessionContext.HasRole(UserRole.Administrator) Then
                Throw New UnauthorizedAccessException("Akses dashboard hanya untuk Administrator.")
            End If
            Return _repository.GetStats()
        End Function

    End Class

End Namespace
