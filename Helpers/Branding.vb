Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices

Namespace Helpers

    ''' <summary>
    ''' Identitas visual SMARTBOOK HUB digambar dengan GDI+ sehingga tidak
    ''' memerlukan file logo eksternal atau dependency baru.
    ''' </summary>
    Public NotInheritable Class Branding

        <DllImport("user32.dll")>
        Private Shared Function DestroyIcon(handle As IntPtr) As Boolean
        End Function

        Private Shared ReadOnly SharedIconSync As New Object()
        Private Shared _sharedAppIcon As Icon

        Private Sub New()
        End Sub

        ''' <summary>Marka aplikasi: buku terbuka dengan simpul hub.</summary>
        Public Shared Function CreateBrandMark(size As Integer, onDark As Boolean) As Bitmap
            If size < 16 Then
                size = 16
            End If

            Dim bitmap As New Bitmap(size, size)
            Using graphics As Graphics = Graphics.FromImage(bitmap)
                graphics.SmoothingMode = SmoothingMode.AntiAlias
                graphics.Clear(Color.Transparent)

                Dim tile As New Rectangle(0, 0, size - 1, size - 1)
                Using path As GraphicsPath = RoundedRectangle(tile, size \ 5)
                    Using fill As New SolidBrush(UiTheme.PrimaryAccent)
                        graphics.FillPath(fill, path)
                    End Using
                End Using

                Dim ink As Color = Color.White
                Dim scale As Single = size / 64.0F
                Using pen As New Pen(ink, Math.Max(1.6F, 3.4F * scale))
                    pen.StartCap = LineCap.Round
                    pen.EndCap = LineCap.Round
                    pen.LineJoin = LineJoin.Round

                    Using spine As New Pen(Color.FromArgb(190, 255, 255, 255), Math.Max(1.2F, 2.4F * scale))
                        graphics.DrawLine(spine, 32 * scale, 22 * scale, 32 * scale, 46 * scale)
                    End Using

                    Using leftPage As GraphicsPath = New GraphicsPath()
                        leftPage.AddBezier(32 * scale, 24 * scale, 26 * scale, 20 * scale, 18 * scale, 20 * scale, 12 * scale, 24 * scale)
                        leftPage.AddLine(12 * scale, 24 * scale, 12 * scale, 44 * scale)
                        leftPage.AddBezier(12 * scale, 44 * scale, 18 * scale, 40 * scale, 26 * scale, 40 * scale, 32 * scale, 44 * scale)
                        leftPage.AddLine(32 * scale, 44 * scale, 32 * scale, 24 * scale)
                        graphics.DrawPath(pen, leftPage)
                    End Using

                    Using rightPage As GraphicsPath = New GraphicsPath()
                        rightPage.AddBezier(32 * scale, 24 * scale, 38 * scale, 20 * scale, 46 * scale, 20 * scale, 52 * scale, 24 * scale)
                        rightPage.AddLine(52 * scale, 24 * scale, 52 * scale, 44 * scale)
                        rightPage.AddBezier(52 * scale, 44 * scale, 46 * scale, 40 * scale, 38 * scale, 40 * scale, 32 * scale, 44 * scale)
                        rightPage.AddLine(32 * scale, 44 * scale, 32 * scale, 24 * scale)
                        graphics.DrawPath(pen, rightPage)
                    End Using
                End Using

                Using dot As New SolidBrush(ink)
                    graphics.FillEllipse(dot, 8 * scale, 12 * scale, 7 * scale, 7 * scale)
                    graphics.FillEllipse(dot, 50 * scale, 10 * scale, 6 * scale, 6 * scale)
                    graphics.FillEllipse(dot, 47 * scale, 47 * scale, 7 * scale, 7 * scale)
                End Using
                Using line As New Pen(Color.FromArgb(150, 255, 255, 255), Math.Max(1.0F, 1.6F * scale))
                    graphics.DrawLine(line, 14 * scale, 16 * scale, 24 * scale, 21 * scale)
                    graphics.DrawLine(line, 52 * scale, 15 * scale, 42 * scale, 21 * scale)
                    graphics.DrawLine(line, 50 * scale, 49 * scale, 40 * scale, 42 * scale)
                End Using
            End Using

            Return bitmap
        End Function

        ''' <summary>Ikon aplikasi jendela/executable dari marka yang sama.</summary>
        Public Shared Function CreateAppIcon() As Icon
            Using bitmap As New Bitmap(32, 32)
                Using mark As Bitmap = CreateBrandMark(32, False)
                    Using graphics As Graphics = Graphics.FromImage(bitmap)
                        graphics.Clear(Color.Transparent)
                        graphics.DrawImageUnscaled(mark, 0, 0)
                    End Using
                End Using
                Dim handle As IntPtr = bitmap.GetHicon()
                Try
                    Using temporary As Icon = Icon.FromHandle(handle)
                        Return CType(temporary.Clone(), Icon)
                    End Using
                Finally
                    DestroyIcon(handle)
                End Try
            End Using
        End Function

        ''' <summary>
        ''' Ikon jendela bersama untuk seluruh form. Ikon dimiliki Branding
        ''' selama proses aplikasi hidup dan tidak boleh di-dispose oleh form,
        ''' sehingga tidak ada dispose ganda atau ikon dipakai setelah dispose.
        ''' </summary>
        Public Shared Function GetSharedAppIcon() As Icon
            SyncLock SharedIconSync
                If _sharedAppIcon Is Nothing Then
                    _sharedAppIcon = CreateAppIcon()
                End If
                Return _sharedAppIcon
            End SyncLock
        End Function

        ''' <summary>Ikon navigasi sederhana 18x18 dengan label teks tetap.</summary>
        Public Shared Function CreateNavIcon(key As String, color As Color) As Bitmap
            Dim bitmap As New Bitmap(18, 18)
            Using graphics As Graphics = Graphics.FromImage(bitmap)
                graphics.SmoothingMode = SmoothingMode.AntiAlias
                graphics.Clear(Color.Transparent)
                Using pen As New Pen(color, 1.6F)
                    pen.StartCap = LineCap.Round
                    pen.EndCap = LineCap.Round
                    pen.LineJoin = LineJoin.Round
                    DrawGlyph(graphics, pen, key)
                End Using
            End Using
            Return bitmap
        End Function

        Private Shared Sub DrawGlyph(graphics As Graphics, pen As Pen, key As String)
            Select Case If(key, String.Empty).ToLowerInvariant()
                Case "dashboard"
                    graphics.DrawRectangle(pen, 2.5F, 2.5F, 5.5F, 5.5F)
                    graphics.DrawRectangle(pen, 10F, 2.5F, 5.5F, 5.5F)
                    graphics.DrawRectangle(pen, 2.5F, 10F, 5.5F, 5.5F)
                    graphics.DrawRectangle(pen, 10F, 10F, 5.5F, 5.5F)
                Case "buku"
                    graphics.DrawRectangle(pen, 3.5F, 2.5F, 11F, 13F)
                    graphics.DrawLine(pen, 6.5F, 2.5F, 6.5F, 15.5F)
                    graphics.DrawLine(pen, 9F, 6F, 12F, 6F)
                    graphics.DrawLine(pen, 9F, 9F, 12F, 9F)
                Case "ebook"
                    graphics.DrawRectangle(pen, 4F, 2.5F, 9F, 13F)
                    graphics.DrawLine(pen, 10F, 2.5F, 13F, 5.5F)
                    graphics.DrawLine(pen, 10F, 2.5F, 10F, 5.5F)
                    graphics.DrawLine(pen, 10F, 5.5F, 13F, 5.5F)
                    graphics.DrawLine(pen, 6F, 9F, 11F, 9F)
                    graphics.DrawLine(pen, 6F, 12F, 11F, 12F)
                Case "kategori"
                    graphics.DrawRectangle(pen, 2.5F, 5.5F, 13F, 9F)
                    graphics.DrawEllipse(pen, 5F, 8F, 3F, 3F)
                    graphics.DrawLine(pen, 2.5F, 5.5F, 5.5F, 2.5F)
                    graphics.DrawLine(pen, 5.5F, 2.5F, 11.5F, 2.5F)
                Case "pelanggan"
                    graphics.DrawEllipse(pen, 6F, 2.5F, 6F, 6F)
                    graphics.DrawArc(pen, 3F, 10F, 12F, 9F, 190, 160)
                Case "pengguna"
                    graphics.DrawEllipse(pen, 9.5F, 2.5F, 4.5F, 4.5F)
                    graphics.DrawArc(pen, 8F, 9F, 8.5F, 7F, 190, 150)
                    graphics.DrawEllipse(pen, 3F, 3.5F, 5F, 5F)
                    graphics.DrawArc(pen, 0.5F, 10.5F, 9.5F, 7.5F, 190, 160)
                Case "transaksi"
                    graphics.DrawLines(pen, New PointF() {
                        New PointF(2F, 3F), New PointF(4.5F, 3F), New PointF(6.5F, 12F), New PointF(14F, 12F)})
                    graphics.DrawLine(pen, 5F, 6F, 14.5F, 6F)
                    graphics.DrawEllipse(pen, 6F, 13.5F, 2F, 2F)
                    graphics.DrawEllipse(pen, 12F, 13.5F, 2F, 2F)
                Case "riwayat"
                    graphics.DrawEllipse(pen, 2.5F, 2.5F, 13F, 13F)
                    graphics.DrawLine(pen, 9F, 5F, 9F, 9.5F)
                    graphics.DrawLine(pen, 9F, 9.5F, 12F, 11F)
                Case "laporan"
                    graphics.DrawLine(pen, 2.5F, 15.5F, 15.5F, 15.5F)
                    graphics.DrawLine(pen, 5F, 15.5F, 5F, 10F)
                    graphics.DrawLine(pen, 9F, 15.5F, 9F, 6F)
                    graphics.DrawLine(pen, 13F, 15.5F, 13F, 8F)
                Case "pengaturan"
                    graphics.DrawEllipse(pen, 6.5F, 6.5F, 5F, 5F)
                    graphics.DrawEllipse(pen, 2.5F, 2.5F, 13F, 13F)
                Case "tentang"
                    graphics.DrawEllipse(pen, 2.5F, 2.5F, 13F, 13F)
                    graphics.DrawLine(pen, 9F, 8F, 9F, 12.5F)
                    graphics.DrawLine(pen, 9F, 5.2F, 9F, 5.4F)
                Case "keluar"
                    graphics.DrawRectangle(pen, 3F, 2.5F, 8F, 13F)
                    graphics.DrawLine(pen, 9F, 9F, 15.5F, 9F)
                    graphics.DrawLines(pen, New PointF() {
                        New PointF(13F, 6.5F), New PointF(15.5F, 9F), New PointF(13F, 11.5F)})
                Case Else
                    graphics.DrawEllipse(pen, 3F, 3F, 12F, 12F)
            End Select
        End Sub

        ''' <summary>Kotak kecil berikon untuk kartu dashboard.</summary>
        Public Shared Function CreateCardGlyph(key As String, background As Color, foreground As Color) As Bitmap
            Dim bitmap As New Bitmap(32, 32)
            Using graphics As Graphics = Graphics.FromImage(bitmap)
                graphics.SmoothingMode = SmoothingMode.AntiAlias
                graphics.Clear(Color.Transparent)
                Using path As GraphicsPath = RoundedRectangle(New Rectangle(0, 0, 31, 31), 8)
                    Using fill As New SolidBrush(background)
                        graphics.FillPath(fill, path)
                    End Using
                End Using
                Using icon As Bitmap = CreateNavIcon(key, foreground)
                    graphics.DrawImageUnscaled(icon, 7, 7)
                End Using
            End Using
            Return bitmap
        End Function

        Public Shared Function RoundedRectangle(rect As Rectangle, radius As Integer) As GraphicsPath
            Dim path As New GraphicsPath()
            Dim diameter As Integer = Math.Max(2, Math.Min(radius * 2, Math.Min(rect.Width, rect.Height)))
            Dim arc As New Rectangle(rect.Location, New Size(diameter, diameter))
            path.AddArc(arc, 180, 90)
            arc.X = rect.Right - diameter
            path.AddArc(arc, 270, 90)
            arc.Y = rect.Bottom - diameter
            path.AddArc(arc, 0, 90)
            arc.X = rect.Left
            path.AddArc(arc, 90, 90)
            path.CloseFigure()
            Return path
        End Function

    End Class

End Namespace
