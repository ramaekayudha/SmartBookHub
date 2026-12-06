Option Strict On
Option Explicit On
Option Infer On

Imports SmartBookHub.Enums

Namespace Models

    Public Class UserSummaryModel
        Public Property UserID As Integer
        Public Property Username As String
        Public Property Role As UserRole
    End Class

End Namespace
