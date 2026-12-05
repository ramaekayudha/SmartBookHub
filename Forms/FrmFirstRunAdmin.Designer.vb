Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class FrmFirstRunAdmin
    Inherits Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblDesc As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lblConfirm As Label
    Friend WithEvents txtConfirm As TextBox
    Friend WithEvents lblError As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblTitle = New Label()
        Me.lblDesc = New Label()
        Me.lblUsername = New Label()
        Me.txtUsername = New TextBox()
        Me.lblPassword = New Label()
        Me.txtPassword = New TextBox()
        Me.lblConfirm = New Label()
        Me.txtConfirm = New TextBox()
        Me.lblError = New Label()
        Me.btnSave = New Button()
        Me.btnCancel = New Button()
        Me.SuspendLayout()
        '
        ' lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = UiTheme.FontH2
        Me.lblTitle.ForeColor = UiTheme.PrimaryText
        Me.lblTitle.Location = New Point(28, 22)
        Me.lblTitle.Text = "Buat Administrator Awal"
        '
        ' lblDesc
        '
        Me.lblDesc.AutoSize = False
        Me.lblDesc.Size = New Size(384, 36)
        Me.lblDesc.Font = UiTheme.FontSmall
        Me.lblDesc.ForeColor = UiTheme.SecondaryText
        Me.lblDesc.Location = New Point(28, 54)
        Me.lblDesc.Text = "Akun ini dibuat sekali saat sistem belum memiliki pengguna. Simpan kredensial dengan aman."
        '
        ' lblUsername
        '
        Me.lblUsername.AutoSize = True
        Me.lblUsername.Font = UiTheme.FontLabel
        Me.lblUsername.ForeColor = UiTheme.SecondaryText
        Me.lblUsername.Location = New Point(28, 100)
        Me.lblUsername.Text = "Username"
        '
        ' txtUsername
        '
        Me.txtUsername.Font = UiTheme.FontBody
        Me.txtUsername.Location = New Point(28, 122)
        Me.txtUsername.Size = New Size(384, 27)
        Me.txtUsername.Name = "txtUsername"
        '
        ' lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Font = UiTheme.FontLabel
        Me.lblPassword.ForeColor = UiTheme.SecondaryText
        Me.lblPassword.Location = New Point(28, 160)
        Me.lblPassword.Text = "Password (min. 6 karakter)"
        '
        ' txtPassword
        '
        Me.txtPassword.Font = UiTheme.FontBody
        Me.txtPassword.Location = New Point(28, 182)
        Me.txtPassword.Size = New Size(384, 27)
        Me.txtPassword.UseSystemPasswordChar = True
        Me.txtPassword.Name = "txtPassword"
        '
        ' lblConfirm
        '
        Me.lblConfirm.AutoSize = True
        Me.lblConfirm.Font = UiTheme.FontLabel
        Me.lblConfirm.ForeColor = UiTheme.SecondaryText
        Me.lblConfirm.Location = New Point(28, 220)
        Me.lblConfirm.Text = "Konfirmasi Password"
        '
        ' txtConfirm
        '
        Me.txtConfirm.Font = UiTheme.FontBody
        Me.txtConfirm.Location = New Point(28, 242)
        Me.txtConfirm.Size = New Size(384, 27)
        Me.txtConfirm.UseSystemPasswordChar = True
        Me.txtConfirm.Name = "txtConfirm"
        '
        ' lblError
        '
        Me.lblError.AutoSize = False
        Me.lblError.Size = New Size(384, 34)
        Me.lblError.Font = UiTheme.FontSmall
        Me.lblError.ForeColor = UiTheme.Danger
        Me.lblError.Location = New Point(28, 276)
        Me.lblError.Text = ""
        '
        ' btnSave
        '
        Me.btnSave.Location = New Point(216, 320)
        Me.btnSave.Size = New Size(96, 36)
        Me.btnSave.Text = "Simpan"
        Me.btnSave.Name = "btnSave"
        '
        ' btnCancel
        '
        Me.btnCancel.Location = New Point(320, 320)
        Me.btnCancel.Size = New Size(96, 36)
        Me.btnCancel.Text = "Batal"
        Me.btnCancel.Name = "btnCancel"
        '
        ' FrmFirstRunAdmin
        '
        Me.AcceptButton = Me.btnSave
        Me.CancelButton = Me.btnCancel
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiTheme.Surface
        Me.ClientSize = New Size(440, 380)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblDesc)
        Me.Controls.Add(Me.lblUsername)
        Me.Controls.Add(Me.txtUsername)
        Me.Controls.Add(Me.lblPassword)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.lblConfirm)
        Me.Controls.Add(Me.txtConfirm)
        Me.Controls.Add(Me.lblError)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnCancel)
        Me.Font = UiTheme.FontBody
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmFirstRunAdmin"
        Me.ShowInTaskbar = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Text = "SMARTBOOK HUB - Administrator Awal"
        Me.ResumeLayout(False)
    End Sub
End Class
