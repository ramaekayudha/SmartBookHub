Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports SmartBookHub.Data

Namespace Helpers.Printing

    ''' <summary>
    ''' Mesin tata letak dokumen cetak. Semua koordinat memakai satuan 1/100 inci
    ''' (satuan bawaan GDI untuk printer), sehingga hasil di layar pratinjau dan
    ''' di kertas konsisten. Paginasi dihitung sekali, judul/tabel header diulang
    ''' pada setiap halaman, dan nomor halaman memakai total halaman final.
    ''' </summary>
    Public NotInheritable Class PrintLayoutEngine

        Public Const FooterReserve As Integer = 34
        Private Const BrandBlockHeight As Integer = 56
        Private Const BrandSize As Integer = 52
        Private Const CellPadding As Integer = 3
        Private Const RowPadding As Integer = 6

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Tinggi teks dalam 1/100 inci. Memakai metrik font 96 DPI dan tidak
        ''' membagi dengan DpiY graphics: pada Graphics metafile pratinjau/print
        ''' controller DpiY bisa 600 padahal GetHeight tetap 96 DPI, sehingga
        ''' pembagian DpiY membuat tinggi terpotong dan teks terklip.
        ''' </summary>
        Public Shared Function TextHeight100(graphics As Graphics, font As Font) As Integer
            If graphics Is Nothing Then
                Throw New ArgumentNullException("graphics")
            End If
            If font Is Nothing Then
                Throw New ArgumentNullException("font")
            End If
            Return CInt(Math.Ceiling(font.GetHeight() * 100.0F / 96.0F))
        End Function

        ''' <summary>Lebar kolom proporsional yang selalu mengisi lebar tabel penuh.</summary>
        Public Shared Function ComputeColumnWidths(totalWidth As Integer, weights As Single()) As Integer()
            If weights Is Nothing OrElse weights.Length = 0 Then
                Throw New ArgumentException("Bobot kolom kosong.", "weights")
            End If
            Dim totalWeight As Single = 0.0F
            For Each weight As Single In weights
                If weight <= 0.0F Then
                    Throw New ArgumentException("Bobot kolom harus positif.", "weights")
                End If
                totalWeight += weight
            Next

            Dim widths(weights.Length - 1) As Integer
            Dim used As Integer = 0
            For i As Integer = 0 To weights.Length - 1
                widths(i) = CInt(Math.Floor(totalWidth * weights(i) / totalWeight))
                used += widths(i)
            Next
            widths(weights.Length - 1) += totalWidth - used
            Return widths
        End Function

        ''' <summary>Menyusun rencana halaman: baris mana dicetak pada halaman mana.</summary>
        Public Shared Function Plan(graphics As Graphics, bounds As Rectangle, model As PrintDocumentModel, fonts As PrintFontSet) As PrintPagesPlan
            If graphics Is Nothing Then
                Throw New ArgumentNullException("graphics")
            End If
            If model Is Nothing Then
                Throw New ArgumentNullException("model")
            End If
            If fonts Is Nothing Then
                Throw New ArgumentNullException("fonts")
            End If

            Dim headerBottom As Integer = MeasureHeaderBottom(graphics, bounds, model, fonts)
            Dim tableHeaderHeight As Integer = TextHeight100(graphics, fonts.TableHeader) + 8
            Dim rowHeight As Integer = TextHeight100(graphics, fonts.Table) + RowPadding
            Dim summaryHeight As Integer = MeasureSummaryHeight(graphics, model, fonts)
            Dim pageBottom As Integer = bounds.Bottom - FooterReserve

            Dim available As Integer = pageBottom - headerBottom - tableHeaderHeight - summaryHeight - 4
            Dim rowsPerPage As Integer = Math.Max(1, available \ rowHeight)

            Dim result As New PrintPagesPlan()
            result.RowsPerPage = rowsPerPage
            result.RowHeight = rowHeight

            Dim totalRows As Integer = model.Rows.Count
            If totalRows = 0 Then
                result.Pages.Add(New PrintPagePlan() With {.PageIndex = 0, .RowStart = 0, .RowCount = 0})
                Return result
            End If

            Dim start As Integer = 0
            While start < totalRows
                Dim count As Integer = Math.Min(rowsPerPage, totalRows - start)
                result.Pages.Add(New PrintPagePlan() With {
                    .PageIndex = result.Pages.Count,
                    .RowStart = start,
                    .RowCount = count
                })
                start += count
            End While
            Return result
        End Function

        ''' <summary>Menggambar satu halaman sesuai rencana pada Graphics target.</summary>
        Public Shared Sub RenderPage(graphics As Graphics, bounds As Rectangle, model As PrintDocumentModel,
                                     plan As PrintPagesPlan, pageIndex As Integer, fonts As PrintFontSet, brandMark As Image)
            If graphics Is Nothing Then
                Throw New ArgumentNullException("graphics")
            End If
            If model Is Nothing Then
                Throw New ArgumentNullException("model")
            End If
            If plan Is Nothing Then
                Throw New ArgumentNullException("plan")
            End If
            If fonts Is Nothing Then
                Throw New ArgumentNullException("fonts")
            End If
            If pageIndex < 0 OrElse pageIndex >= plan.Pages.Count Then
                Throw New ArgumentOutOfRangeException("pageIndex")
            End If

            Dim page As PrintPagePlan = plan.Pages(pageIndex)
            Dim left As Integer = bounds.Left
            Dim width As Integer = bounds.Width
            Dim right As Integer = bounds.Right

            Dim y As Integer = bounds.Top
            If brandMark IsNot Nothing Then
                graphics.DrawImage(brandMark, New Rectangle(left, y, BrandSize, BrandSize))
            End If

            Dim textLeft As Integer = left + BrandSize + 10
            Dim textWidth As Integer = right - textLeft
            Dim appHeight As Integer = TextHeight100(graphics, fonts.AppName)
            Dim subtitleHeight As Integer = TextHeight100(graphics, fonts.Subtitle)
            DrawText(graphics, AppConfig.ApplicationName, fonts.AppName, UiTheme.PrimaryText,
                     New Rectangle(textLeft, y + 1, textWidth, appHeight), StringAlignment.Near)
            DrawText(graphics, "Sistem Manajemen Buku & Ebook", fonts.Subtitle, UiTheme.SecondaryText,
                     New Rectangle(textLeft, y + 1 + appHeight + 2, textWidth, subtitleHeight), StringAlignment.Near)
            y += BrandBlockHeight

            Dim titleHeight As Integer = TextHeight100(graphics, fonts.Title)
            DrawText(graphics, model.Title, fonts.Title, UiTheme.PrimaryText,
                     New Rectangle(left, y, width, titleHeight), StringAlignment.Near)
            y += titleHeight + 4

            Using accentPen As New Pen(UiTheme.PrimaryAccent, 2.0F)
                graphics.DrawLine(accentPen, left, y + 1, right, y + 1)
            End Using
            y += 8

            Dim infoHeight As Integer = TextHeight100(graphics, fonts.Body)
            For Each line As String In model.InfoLines
                DrawText(graphics, line, fonts.Body, UiTheme.SecondaryText,
                         New Rectangle(left, y, width, infoHeight), StringAlignment.Near)
                y += infoHeight + 2
            Next
            y += 8

            Dim tableHeaderHeight As Integer = TextHeight100(graphics, fonts.TableHeader) + 8
            Dim columnWidths As Integer() = ComputeColumnWidths(width, model.ColumnWeights)

            Using headerBrush As New SolidBrush(UiTheme.AppBackground)
                graphics.FillRectangle(headerBrush, New Rectangle(left, y, width, tableHeaderHeight))
            End Using
            DrawTableRow(graphics, model.TableHeaders, columnWidths, model.ColumnAlignments, fonts.TableHeader,
                         UiTheme.PrimaryText, left, y, tableHeaderHeight, True)
            Using borderPen As New Pen(UiTheme.BorderColor, 1.0F)
                graphics.DrawLine(borderPen, left, y + tableHeaderHeight, right, y + tableHeaderHeight)
            End Using
            y += tableHeaderHeight

            Dim rowTop As Integer = y
            If page.RowCount = 0 Then
                DrawText(graphics, model.EmptyText, fonts.Body, UiTheme.SecondaryText,
                         New Rectangle(left + CellPadding, y + CellPadding, width - CellPadding * 2, plan.RowHeight), StringAlignment.Near)
                y += plan.RowHeight
            Else
                For offset As Integer = 0 To page.RowCount - 1
                    Dim rowIndex As Integer = page.RowStart + offset
                    If rowIndex Mod 2 = 1 Then
                        Using stripeBrush As New SolidBrush(Color.FromArgb(250, 251, 254))
                            graphics.FillRectangle(stripeBrush, New Rectangle(left, y, width, plan.RowHeight))
                        End Using
                    End If
                    DrawTableRow(graphics, model.Rows(rowIndex), columnWidths, model.ColumnAlignments, fonts.Table,
                                 UiTheme.PrimaryText, left, y, plan.RowHeight, False)
                    y += plan.RowHeight
                Next
            End If

            Dim isLastPage As Boolean = (pageIndex = plan.Pages.Count - 1)
            If isLastPage AndAlso model.SummaryLines.Count > 0 Then
                y = rowTop + page.RowCount * plan.RowHeight + 10
                If page.RowCount = 0 Then
                    y = rowTop + plan.RowHeight + 10
                End If
                Dim summaryHeight As Integer = TextHeight100(graphics, fonts.Summary)
                For Each line As String In model.SummaryLines
                    DrawText(graphics, line, fonts.Summary, UiTheme.PrimaryText,
                             New Rectangle(left, y, width, summaryHeight), StringAlignment.Far)
                    y += summaryHeight + 2
                Next
            End If

            Dim footerTop As Integer = bounds.Bottom - 26
            Using footerPen As New Pen(UiTheme.BorderColor, 1.0F)
                graphics.DrawLine(footerPen, left, footerTop, right, footerTop)
            End Using
            Dim footerHeight As Integer = TextHeight100(graphics, fonts.Footer)
            DrawText(graphics, AppConfig.ApplicationName & " · " & model.Title, fonts.Footer, UiTheme.SecondaryText,
                     New Rectangle(left, footerTop + 5, CInt(width * 0.7R), footerHeight), StringAlignment.Near)
            DrawText(graphics, "Halaman " & (pageIndex + 1).ToString() & " dari " & plan.Pages.Count.ToString(),
                     fonts.Footer, UiTheme.SecondaryText,
                     New Rectangle(left, footerTop + 5, width, footerHeight), StringAlignment.Far)
        End Sub

        Private Shared Function MeasureHeaderBottom(graphics As Graphics, bounds As Rectangle,
                                                    model As PrintDocumentModel, fonts As PrintFontSet) As Integer
            Dim y As Integer = bounds.Top + BrandBlockHeight
            y += TextHeight100(graphics, fonts.Title) + 4
            y += 8
            Dim infoHeight As Integer = TextHeight100(graphics, fonts.Body)
            y += model.InfoLines.Count * (infoHeight + 2)
            y += 8
            Return y
        End Function

        Private Shared Function MeasureSummaryHeight(graphics As Graphics, model As PrintDocumentModel, fonts As PrintFontSet) As Integer
            If model.SummaryLines.Count = 0 Then
                Return 0
            End If
            Return 10 + model.SummaryLines.Count * (TextHeight100(graphics, fonts.Summary) + 2)
        End Function

        Private Shared Sub DrawTableRow(graphics As Graphics, cells As String(), columnWidths As Integer(),
                                        alignments As StringAlignment(), font As Font, color As Color,
                                        left As Integer, top As Integer, rowHeight As Integer, verticalCenter As Boolean)
            Dim x As Integer = left
            For i As Integer = 0 To cells.Length - 1
                If i >= columnWidths.Length Then
                    Exit For
                End If
                Dim alignment As StringAlignment = StringAlignment.Near
                If alignments IsNot Nothing AndAlso i < alignments.Length Then
                    alignment = alignments(i)
                End If
                Dim rect As New Rectangle(x + CellPadding, top + If(verticalCenter, 0, CellPadding),
                                          columnWidths(i) - CellPadding * 2, rowHeight - If(verticalCenter, 0, CellPadding))
                DrawText(graphics, cells(i), font, color, rect, alignment, verticalCenter)
                x += columnWidths(i)
            Next
        End Sub

        Private Shared Sub DrawText(graphics As Graphics, text As String, font As Font, color As Color,
                                    rect As Rectangle, alignment As StringAlignment,
                                    Optional verticalCenter As Boolean = False)
            If rect.Width <= 0 OrElse rect.Height <= 0 Then
                Return
            End If
            Using format As New StringFormat()
                format.Alignment = alignment
                format.Trimming = StringTrimming.EllipsisCharacter
                format.FormatFlags = StringFormatFlags.NoWrap
                If verticalCenter Then
                    format.LineAlignment = StringAlignment.Center
                End If
                Using brush As New SolidBrush(color)
                    graphics.DrawString(If(text, String.Empty), font, brush, rect, format)
                End Using
            End Using
        End Sub

    End Class

End Namespace
