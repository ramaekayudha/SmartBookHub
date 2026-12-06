Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Data
Imports SmartBookHub.Data

Namespace Repositories

    ''' <summary>Satu referensi path cover dari tabel Books atau Ebooks.</summary>
    Public Class CoverReferenceInfo

        Public Property RecordType As String
        Public Property RecordID As Integer
        Public Property CoverPath As String

    End Class

    ''' <summary>
    ''' Membaca path cover yang masih dirujuk oleh Books/Ebooks. Dipakai untuk
    ''' migrasi penyimpanan tanpa mengubah data pengguna.
    ''' </summary>
    Public Class CoverReferenceRepository

        Public Overridable Function GetReferencedCoverPaths() As List(Of CoverReferenceInfo)
            Const sql As String = _
                "SELECT N'Buku' AS RecordType, BookID AS RecordID, CoverPath FROM dbo.Books " & _
                "WHERE CoverPath IS NOT NULL AND LTRIM(RTRIM(CoverPath)) <> N'' " & _
                "UNION ALL " & _
                "SELECT N'Ebook' AS RecordType, EbookID AS RecordID, CoverPath FROM dbo.Ebooks " & _
                "WHERE CoverPath IS NOT NULL AND LTRIM(RTRIM(CoverPath)) <> N'' " & _
                "ORDER BY CoverPath, RecordType, RecordID;"

            Dim table As DataTable = Database.ExecuteDataTable(sql)
            Dim items As New List(Of CoverReferenceInfo)()
            For Each row As DataRow In table.Rows
                Dim item As New CoverReferenceInfo()
                item.RecordType = Convert.ToString(row("RecordType"))
                item.RecordID = Convert.ToInt32(row("RecordID"))
                item.CoverPath = Convert.ToString(row("CoverPath"))
                items.Add(item)
            Next
            Return items
        End Function

    End Class

End Namespace
