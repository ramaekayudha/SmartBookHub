Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.IO

Namespace Storage

    ''' <summary>
    ''' Aturan keamanan path relatif bersama untuk penyimpanan D-23:
    ''' menolak path absolut, UNC, campuran pemisah, dan segmen . / ..,
    ''' lalu memastikan hasil resolve tetap di dalam folder yang diizinkan.
    ''' </summary>
    Public NotInheritable Class StoragePathGuard

        Private Sub New()
        End Sub

        Public Shared Function ResolveUnder(rootPath As String, allowedFolderPath As String, _
                                            relativePath As String, itemLabel As String) As String
            If String.IsNullOrWhiteSpace(relativePath) Then
                Throw New ArgumentException("Path " & itemLabel & " tidak valid.", "relativePath")
            End If

            If relativePath.IndexOf("/"c) >= 0 AndAlso relativePath.IndexOf("\"c) >= 0 Then
                Throw New ArgumentException(
                    "Path " & itemLabel & " tidak boleh mencampur pemisah folder.", "relativePath")
            End If

            Dim normalized As String = relativePath.Replace("/"c, "\"c)
            If Path.IsPathRooted(normalized) Then
                Throw New ArgumentException("Path " & itemLabel & " tidak boleh absolut.", "relativePath")
            End If

            For Each segment As String In normalized.Split("\"c)
                If segment = "." OrElse segment = ".." Then
                    Throw New ArgumentException(
                        "Path " & itemLabel & " tidak boleh memakai segmen . atau ...", "relativePath")
                End If
            Next

            Dim fullPath As String
            Try
                fullPath = Path.GetFullPath(Path.Combine(rootPath, normalized))
            Catch ex As Exception When TypeOf ex Is ArgumentException OrElse
                                       TypeOf ex Is NotSupportedException OrElse
                                       TypeOf ex Is PathTooLongException
                Throw New ArgumentException("Path " & itemLabel & " tidak valid.", "relativePath", ex)
            End Try

            Dim allowedPrefix As String = allowedFolderPath.TrimEnd("\"c) & "\"
            If Not fullPath.StartsWith(allowedPrefix, StringComparison.OrdinalIgnoreCase) Then
                Throw New ArgumentException(
                    "Path " & itemLabel & " berada di luar folder penyimpanan aplikasi.", "relativePath")
            End If

            Return fullPath
        End Function

    End Class

End Namespace
