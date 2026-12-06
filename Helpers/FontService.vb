Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Text
Imports System.Globalization
Imports System.IO

Namespace Helpers

    Public NotInheritable Class FontService

        Private Shared ReadOnly _privateFonts As New PrivateFontCollection()
        Private Shared ReadOnly _sharedFonts As New Dictionary(Of String, Font)(StringComparer.Ordinal)
        Private Shared ReadOnly _sharedFontLock As New Object()
        Private Shared _family As FontFamily
        Private Shared _loraLoaded As Boolean
        Private Shared _statusText As String

        Shared Sub New()
            Try
                Dim fontDirectory As String =
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", "fonts")
                Dim fontFiles As String() = {
                    "Lora-Regular.ttf",
                    "Lora-Bold.ttf",
                    "Lora-Italic.ttf",
                    "Lora-BoldItalic.ttf"
                }

                For Each fileName As String In fontFiles
                    Dim fontPath As String = Path.Combine(fontDirectory, fileName)
                    If Not File.Exists(fontPath) Then
                        Throw New FileNotFoundException("A required Lora face is unavailable.")
                    End If
                    _privateFonts.AddFontFile(fontPath)
                Next

                For Each family As FontFamily In _privateFonts.Families
                    If String.Equals(family.Name, "Lora", StringComparison.OrdinalIgnoreCase) Then
                        _family = family
                        Exit For
                    End If
                Next

                If _family Is Nothing OrElse
                   Not _family.IsStyleAvailable(FontStyle.Regular) OrElse
                   Not _family.IsStyleAvailable(FontStyle.Bold) OrElse
                   Not _family.IsStyleAvailable(FontStyle.Italic) OrElse
                   Not _family.IsStyleAvailable(FontStyle.Bold Or FontStyle.Italic) Then
                    Throw New InvalidDataException("Required Lora styles are unavailable.")
                End If

                _loraLoaded = True
                _statusText = "Lora"
            Catch ex As Exception
                _family = SystemFonts.MessageBoxFont.FontFamily
                _loraLoaded = False
                _statusText = "Fallback sistem aktif (Lora tidak tersedia)."
                Trace.TraceError(
                    "FONT_LOAD_FAILED: using system fallback. ErrorType=" &
                    ex.GetType().FullName)
            End Try
        End Sub

        Private Sub New()
        End Sub

        Public Shared ReadOnly Property IsLoraLoaded As Boolean
            Get
                Return _loraLoaded
            End Get
        End Property

        Public Shared ReadOnly Property StatusText As String
            Get
                Return _statusText
            End Get
        End Property

        Public Shared Function GetSharedFont(sizeInPoints As Single, style As FontStyle) As Font
            ValidateSize(sizeInPoints)
            Dim key As String =
                sizeInPoints.ToString("R", CultureInfo.InvariantCulture) & ":" &
                CInt(style).ToString(CultureInfo.InvariantCulture)

            SyncLock _sharedFontLock
                Dim font As Font = Nothing
                If Not _sharedFonts.TryGetValue(key, font) Then
                    font = New Font(_family, sizeInPoints, style, GraphicsUnit.Point)
                    _sharedFonts.Add(key, font)
                End If
                Return font
            End SyncLock
        End Function

        Public Shared Function CreateOwnedFont(sizeInPoints As Single, style As FontStyle) As Font
            ValidateSize(sizeInPoints)
            Return New Font(_family, sizeInPoints, style, GraphicsUnit.Point)
        End Function

        Private Shared Sub ValidateSize(sizeInPoints As Single)
            If Single.IsNaN(sizeInPoints) OrElse
               Single.IsInfinity(sizeInPoints) OrElse
               sizeInPoints <= 0.0F Then
                Throw New ArgumentOutOfRangeException("sizeInPoints")
            End If
        End Sub

    End Class

End Namespace
