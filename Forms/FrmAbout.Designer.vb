Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class FrmAbout
    Inherits Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents picLogo As PictureBox
    Friend WithEvents lblAppName As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblCategory As Label
    Friend WithEvents lblCourse As Label
    Friend WithEvents pnlTeam As Panel
    Friend WithEvents lblTeamTitle As Label
    Friend WithEvents lblTeamHeader As Label
    Friend WithEvents lblMember1 As Label
    Friend WithEvents lblMember2 As Label
    Friend WithEvents lblMember3 As Label
    Friend WithEvents lblFooter As Label
    Friend WithEvents btnClose As Button

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.picLogo = New PictureBox()
        Me.lblAppName = New Label()
        Me.lblSubtitle = New Label()
        Me.lblCategory = New Label()
        Me.lblCourse = New Label()
        Me.pnlTeam = New Panel()
        Me.lblTeamTitle = New Label()
        Me.lblTeamHeader = New Label()
        Me.lblMember1 = New Label()
        Me.lblMember2 = New Label()
        Me.lblMember3 = New Label()
        Me.lblFooter = New Label()
        Me.btnClose = New Button()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTeam.SuspendLayout()
        Me.SuspendLayout()
        '
        ' picLogo
        '
        Me.picLogo.Location = New Point(32, 32)
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Size = New Size(72, 72)
        Me.picLogo.SizeMode = PictureBoxSizeMode.Zoom
        Me.picLogo.TabStop = False
        '
        ' lblAppName
        '
        Me.lblAppName.AutoSize = True
        Me.lblAppName.Font = UiTheme.FontTitle
        Me.lblAppName.ForeColor = UiTheme.PrimaryText
        Me.lblAppName.Location = New Point(124, 34)
        Me.lblAppName.Name = "lblAppName"
        Me.lblAppName.Size = New Size(250, 37)
        Me.lblAppName.Text = "SMARTBOOK HUB"
        '
        ' lblSubtitle
        '
        Me.lblSubtitle.Font = UiTheme.FontBody
        Me.lblSubtitle.ForeColor = UiTheme.SecondaryText
        Me.lblSubtitle.Location = New Point(126, 76)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New Size(540, 44)
        Me.lblSubtitle.Text = "Portal Manajemen dan Penjualan Buku & Ebook Berbasis Desktop (Windows Forms)"
        '
        ' lblCategory
        '
        Me.lblCategory.Font = UiTheme.FontLabel
        Me.lblCategory.ForeColor = UiTheme.PrimaryAccent
        Me.lblCategory.Location = New Point(32, 128)
        Me.lblCategory.Name = "lblCategory"
        Me.lblCategory.Size = New Size(300, 22)
        Me.lblCategory.Text = "Kategori: E-Business"
        '
        ' lblCourse
        '
        Me.lblCourse.Font = UiTheme.FontLabel
        Me.lblCourse.ForeColor = UiTheme.SecondaryText
        Me.lblCourse.Location = New Point(32, 152)
        Me.lblCourse.Name = "lblCourse"
        Me.lblCourse.Size = New Size(520, 22)
        Me.lblCourse.Text = "Mata Kuliah: UTS Pemrograman Visual - IF103"
        '
        ' pnlTeam
        '
        Me.pnlTeam.BackColor = UiTheme.AppBackground
        Me.pnlTeam.Controls.Add(Me.lblTeamTitle)
        Me.pnlTeam.Controls.Add(Me.lblTeamHeader)
        Me.pnlTeam.Controls.Add(Me.lblMember1)
        Me.pnlTeam.Controls.Add(Me.lblMember2)
        Me.pnlTeam.Controls.Add(Me.lblMember3)
        Me.pnlTeam.Location = New Point(32, 192)
        Me.pnlTeam.Name = "pnlTeam"
        Me.pnlTeam.Size = New Size(632, 196)
        '
        ' lblTeamTitle
        '
        Me.lblTeamTitle.AutoSize = True
        Me.lblTeamTitle.Font = UiTheme.FontH2
        Me.lblTeamTitle.ForeColor = UiTheme.PrimaryText
        Me.lblTeamTitle.Location = New Point(16, 14)
        Me.lblTeamTitle.Name = "lblTeamTitle"
        Me.lblTeamTitle.Size = New Size(160, 21)
        Me.lblTeamTitle.Text = "Tim Penyusun"
        '
        ' lblTeamHeader
        '
        Me.lblTeamHeader.Font = New Font("Consolas", 10.0F, FontStyle.Regular)
        Me.lblTeamHeader.ForeColor = UiTheme.SecondaryText
        Me.lblTeamHeader.Location = New Point(16, 50)
        Me.lblTeamHeader.Name = "lblTeamHeader"
        Me.lblTeamHeader.Size = New Size(600, 22)
        Me.lblTeamHeader.Text = "No   Nama                             NIM"
        '
        ' lblMember1
        '
        Me.lblMember1.Font = New Font("Consolas", 10.0F, FontStyle.Regular)
        Me.lblMember1.ForeColor = UiTheme.PrimaryText
        Me.lblMember1.Location = New Point(16, 84)
        Me.lblMember1.Name = "lblMember1"
        Me.lblMember1.Size = New Size(600, 24)
        Me.lblMember1.Text = "1        Rama Eka Yudha                        250401010385"
        '
        ' lblMember2
        '
        Me.lblMember2.Font = New Font("Consolas", 10.0F, FontStyle.Regular)
        Me.lblMember2.ForeColor = UiTheme.PrimaryText
        Me.lblMember2.Location = New Point(16, 116)
        Me.lblMember2.Name = "lblMember2"
        Me.lblMember2.Size = New Size(600, 24)
        Me.lblMember2.Text = "2        Aditya Nanda                              250401010388"
        '
        ' lblMember3
        '
        Me.lblMember3.Font = New Font("Consolas", 10.0F, FontStyle.Regular)
        Me.lblMember3.ForeColor = UiTheme.PrimaryText
        Me.lblMember3.Location = New Point(16, 148)
        Me.lblMember3.Name = "lblMember3"
        Me.lblMember3.Size = New Size(600, 24)
        Me.lblMember3.Text = "3        Febryadi Artha Diansyah          250401010404"
        '
        ' lblFooter
        '
        Me.lblFooter.Font = UiTheme.FontSmall
        Me.lblFooter.ForeColor = UiTheme.SecondaryText
        Me.lblFooter.Location = New Point(32, 404)
        Me.lblFooter.Name = "lblFooter"
        Me.lblFooter.Size = New Size(520, 22)
        Me.lblFooter.Text = "(c) 2026 SMARTBOOK HUB - Aplikasi desktop untuk pengelolaan buku dan ebook."
        '
        ' btnClose
        '
        Me.btnClose.DialogResult = DialogResult.OK
        Me.btnClose.Location = New Point(576, 428)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New Size(88, 34)
        Me.btnClose.Text = "Tutup"
        '
        ' FrmAbout
        '
        Me.AcceptButton = Me.btnClose
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiTheme.Surface
        Me.CancelButton = Me.btnClose
        Me.ClientSize = New Size(696, 480)
        Me.Controls.Add(Me.picLogo)
        Me.Controls.Add(Me.lblAppName)
        Me.Controls.Add(Me.lblSubtitle)
        Me.Controls.Add(Me.lblCategory)
        Me.Controls.Add(Me.lblCourse)
        Me.Controls.Add(Me.pnlTeam)
        Me.Controls.Add(Me.lblFooter)
        Me.Controls.Add(Me.btnClose)
        Me.Font = UiTheme.FontBody
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmAbout"
        Me.ShowInTaskbar = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Text = "Tentang SMARTBOOK HUB"
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTeam.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub
End Class
