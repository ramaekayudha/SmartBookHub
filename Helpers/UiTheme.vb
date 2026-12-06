Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms

Namespace Helpers

    ''' <summary>
    ''' Design token visual (mengacu SKILL.md 4.3) dan helper styling dasar
    ''' agar seluruh form konsisten.
    ''' </summary>
    Public NotInheritable Class UiTheme

        Private Sub New()
        End Sub

        ' Warna dasar
        Public Shared ReadOnly AppBackground As Color = Color.FromArgb(245, 247, 251)
        Public Shared ReadOnly Surface As Color = Color.FromArgb(255, 255, 255)
        Public Shared ReadOnly PrimaryText As Color = Color.FromArgb(23, 32, 51)
        Public Shared ReadOnly SecondaryText As Color = Color.FromArgb(102, 112, 133)
        Public Shared ReadOnly PrimaryAccent As Color = Color.FromArgb(66, 99, 235)
        Public Shared ReadOnly AccentHover As Color = Color.FromArgb(52, 81, 209)
        Public Shared ReadOnly BorderColor As Color = Color.FromArgb(230, 234, 240)
        Public Shared ReadOnly Success As Color = Color.FromArgb(22, 134, 91)
        Public Shared ReadOnly Warning As Color = Color.FromArgb(194, 122, 22)
        Public Shared ReadOnly Danger As Color = Color.FromArgb(214, 69, 69)

        ' Sidebar (gelap)
        Public Shared ReadOnly Sidebar As Color = Color.FromArgb(23, 32, 51)
        Public Shared ReadOnly SidebarHover As Color = Color.FromArgb(41, 53, 80)
        Public Shared ReadOnly SidebarText As Color = Color.FromArgb(226, 232, 240)

        ' Tipografi
        Public Shared ReadOnly FontBody As Font =
            FontService.GetSharedFont(9.0F, FontStyle.Regular)
        Public Shared ReadOnly FontSmall As Font =
            FontService.GetSharedFont(8.25F, FontStyle.Regular)
        Public Shared ReadOnly FontLabel As Font =
            FontService.GetSharedFont(9.5F, FontStyle.Regular)
        Public Shared ReadOnly FontH2 As Font =
            FontService.GetSharedFont(12.0F, FontStyle.Bold)
        Public Shared ReadOnly FontTitle As Font =
            FontService.GetSharedFont(20.0F, FontStyle.Bold)
        Public Shared ReadOnly FontCardValue As Font =
            FontService.GetSharedFont(22.0F, FontStyle.Bold)
        Public Shared ReadOnly FontBrand As Font =
            FontService.GetSharedFont(11.25F, FontStyle.Bold)
        Public Shared ReadOnly FontBrandSubtitle As Font =
            FontService.GetSharedFont(7.75F, FontStyle.Regular)
        Public Shared ReadOnly FontCategory As Font =
            FontService.GetSharedFont(7.5F, FontStyle.Regular)

        ''' <summary>Menata tombol sebagai aksi utama (accent).</summary>
        Public Shared Sub StylePrimaryButton(button As Button)
            button.FlatStyle = FlatStyle.Flat
            button.FlatAppearance.BorderSize = 0
            button.FlatAppearance.MouseOverBackColor = AccentHover
            button.BackColor = PrimaryAccent
            button.ForeColor = Color.White
            button.Font = FontBody
            button.Cursor = Cursors.Hand
        End Sub

        ''' <summary>Menata tombol sebagai aksi sekunder (outline).</summary>
        Public Shared Sub StyleSecondaryButton(button As Button)
            button.FlatStyle = FlatStyle.Flat
            button.FlatAppearance.BorderColor = BorderColor
            button.FlatAppearance.BorderSize = 1
            button.FlatAppearance.MouseOverBackColor = AppBackground
            button.BackColor = Surface
            button.ForeColor = PrimaryText
            button.Font = FontBody
            button.Cursor = Cursors.Hand
        End Sub

    End Class

End Namespace
