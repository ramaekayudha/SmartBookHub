Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports SmartBookHub.Helpers

    ''' <summary>Dialog identitas aplikasi dan tim penyusun (informasi resmi UTS).</summary>
    Public Class FrmAbout

        Public Sub New()
            InitializeComponent()
            UiTheme.StyleSecondaryButton(Me.btnClose)
            Me.picLogo.Image = Branding.CreateBrandMark(72, False)
            Me.Icon = Branding.GetSharedAppIcon()
            FormatTeamRows()
        End Sub

        Private Sub FormatTeamRows()
            Me.lblTeamHeader.Text = Pad("No", 8) & Pad("Nama", 34) & "NIM"
            Me.lblMember1.Text = Pad("1", 8) & Pad("Rama Eka Yudha", 34) & "250401010385"
            Me.lblMember2.Text = Pad("2", 8) & Pad("Aditya Nanda", 34) & "250401010388"
            Me.lblMember3.Text = Pad("3", 8) & Pad("Febryadi Artha Diansyah", 34) & "250401010404"
        End Sub

        Private Shared Function Pad(value As String, width As Integer) As String
            Return value.PadRight(width)
        End Function

    End Class
