Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class FrmLogin
    Inherits Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlRoot As Panel
    Friend WithEvents pnlCard As Panel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents btnFirstRun As Button
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblFooter As Label

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlRoot = New Panel()
        Me.pnlCard = New Panel()
        Me.picLogo = New PictureBox()
        Me.lblTitle = New Label()
        Me.lblSubtitle = New Label()
        Me.lblUsername = New Label()
        Me.txtUsername = New TextBox()
        Me.lblPassword = New Label()
        Me.txtPassword = New TextBox()
        Me.btnLogin = New Button()
        Me.btnFirstRun = New Button()
        Me.lblStatus = New Label()
        Me.lblFooter = New Label()
        Me.pnlRoot.SuspendLayout()
        Me.pnlCard.SuspendLayout()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' pnlRoot
        '
        Me.pnlRoot.BackColor = UiTheme.AppBackground
        Me.pnlRoot.Dock = DockStyle.Fill
        Me.pnlRoot.Name = "pnlRoot"
        '
        ' pnlCard
        '
        Me.pnlCard.BackColor = UiTheme.Surface
        Me.pnlCard.Name = "pnlCard"
        Me.pnlCard.Size = New Size(420, 548)
        '
        ' picLogo
        '
        Me.picLogo.BackColor = Color.Transparent
        Me.picLogo.Location = New Point(40, 32)
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Size = New Size(48, 48)
        Me.picLogo.SizeMode = PictureBoxSizeMode.Zoom
        Me.picLogo.TabStop = False
        '
        ' lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = UiTheme.FontTitle
        Me.lblTitle.ForeColor = UiTheme.PrimaryText
        Me.lblTitle.Location = New Point(102, 38)
        Me.lblTitle.Text = "SMARTBOOK HUB"
        '
        ' lblSubtitle
        '
        Me.lblSubtitle.AutoSize = False
        Me.lblSubtitle.Font = UiTheme.FontBody
        Me.lblSubtitle.ForeColor = UiTheme.SecondaryText
        Me.lblSubtitle.Location = New Point(40, 96)
        Me.lblSubtitle.Size = New Size(340, 54)
        Me.lblSubtitle.Text = "Portal Manajemen dan Penjualan Buku & Ebook Berbasis Desktop (Windows Forms)"
        '
        ' lblUsername
        '
        Me.lblUsername.AutoSize = True
        Me.lblUsername.Font = UiTheme.FontLabel
        Me.lblUsername.ForeColor = UiTheme.SecondaryText
        Me.lblUsername.Location = New Point(40, 162)
        Me.lblUsername.Text = "Username"
        '
        ' txtUsername
        '
        Me.txtUsername.Font = UiTheme.FontBody
        Me.txtUsername.Location = New Point(40, 186)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New Size(340, 27)
        '
        ' lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Font = UiTheme.FontLabel
        Me.lblPassword.ForeColor = UiTheme.SecondaryText
        Me.lblPassword.Location = New Point(40, 228)
        Me.lblPassword.Text = "Password"
        '
        ' txtPassword
        '
        Me.txtPassword.Font = UiTheme.FontBody
        Me.txtPassword.Location = New Point(40, 252)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New Size(340, 27)
        Me.txtPassword.UseSystemPasswordChar = True
        '
        ' btnLogin
        '
        Me.btnLogin.Location = New Point(40, 302)
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Size = New Size(340, 44)
        Me.btnLogin.Text = "MASUK"
        '
        ' btnFirstRun
        '
        Me.btnFirstRun.Cursor = Cursors.Hand
        Me.btnFirstRun.FlatStyle = FlatStyle.Flat
        Me.btnFirstRun.Location = New Point(40, 356)
        Me.btnFirstRun.Name = "btnFirstRun"
        Me.btnFirstRun.Size = New Size(340, 38)
        Me.btnFirstRun.Text = "Buat Administrator Awal"
        Me.btnFirstRun.Visible = False
        '
        ' lblStatus
        '
        Me.lblStatus.AutoSize = False
        Me.lblStatus.Font = UiTheme.FontSmall
        Me.lblStatus.ForeColor = UiTheme.Danger
        Me.lblStatus.Location = New Point(40, 402)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New Size(340, 40)
        Me.lblStatus.Text = ""
        '
        ' lblFooter
        '
        Me.lblFooter.AutoSize = False
        Me.lblFooter.Font = UiTheme.FontSmall
        Me.lblFooter.ForeColor = UiTheme.SecondaryText
        Me.lblFooter.Location = New Point(40, 498)
        Me.lblFooter.Name = "lblFooter"
        Me.lblFooter.Size = New Size(340, 38)
        Me.lblFooter.Text = "(c) 2026 SMARTBOOK HUB" & Environment.NewLine & "E-Business - UTS Pemrograman Visual IF103"
        Me.lblFooter.TextAlign = ContentAlignment.MiddleCenter
        '
        ' pnlCard
        '
        Me.pnlCard.Controls.Add(Me.picLogo)
        Me.pnlCard.Controls.Add(Me.lblTitle)
        Me.pnlCard.Controls.Add(Me.lblSubtitle)
        Me.pnlCard.Controls.Add(Me.lblUsername)
        Me.pnlCard.Controls.Add(Me.txtUsername)
        Me.pnlCard.Controls.Add(Me.lblPassword)
        Me.pnlCard.Controls.Add(Me.txtPassword)
        Me.pnlCard.Controls.Add(Me.btnLogin)
        Me.pnlCard.Controls.Add(Me.btnFirstRun)
        Me.pnlCard.Controls.Add(Me.lblStatus)
        Me.pnlCard.Controls.Add(Me.lblFooter)
        '
        ' pnlRoot
        '
        Me.pnlRoot.Controls.Add(Me.pnlCard)
        '
        ' FrmLogin
        '
        Me.AcceptButton = Me.btnLogin
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.ClientSize = New Size(900, 660)
        Me.Controls.Add(Me.pnlRoot)
        Me.Font = UiTheme.FontBody
        Me.MinimumSize = New Size(780, 600)
        Me.Name = "FrmLogin"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "SMARTBOOK HUB - Login"
        Me.pnlRoot.ResumeLayout(False)
        Me.pnlCard.ResumeLayout(False)
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub
End Class
