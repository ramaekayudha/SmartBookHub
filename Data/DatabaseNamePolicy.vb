Option Strict On
Option Explicit On
Option Infer On

Imports System

Namespace Data

    Public NotInheritable Class DatabaseNamePolicy

        Private Sub New()
        End Sub

        Public Shared Function IsValid(value As String) As Boolean
            If value Is Nothing OrElse value.Length = 0 OrElse value.Length > 60 Then
                Return False
            End If

            Dim first As Char = value(0)
            If Not (Char.IsLetter(first) OrElse first = "_"c) Then
                Return False
            End If

            For i As Integer = 1 To value.Length - 1
                Dim current As Char = value(i)
                If Not (Char.IsLetterOrDigit(current) OrElse current = "_"c) Then
                    Return False
                End If
            Next

            Return True
        End Function

    End Class

End Namespace
