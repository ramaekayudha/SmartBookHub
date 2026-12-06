Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class FrmCustomerEdit
    Inherits Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblName As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents lblPhone As Label
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblAddress As Label
    Friend WithEvents txtAddress As TextBox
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
        Me.lblName = New Label()
        Me.txtName = New TextBox()
        Me.lblPhone = New Label()
        Me.txtPhone = New TextBox()
        Me.lblEmail = New Label()
        Me.txtEmail = New TextBox()
        Me.lblAddress = New Label()
        Me.txtAddress = New TextBox()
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
        Me.lblTitle.Location = New Point(24, 18)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New Size(180, 21)
        Me.lblTitle.Text = "Tambah Pelanggan"
        '
        ' lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Font = UiTheme.FontLabel
        Me.lblName.ForeColor = UiTheme.SecondaryText
        Me.lblName.Location = New Point(24, 58)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New Size(110, 17)
        Me.lblName.Text = "Nama Pelanggan"
        '
        ' txtName
        '
        Me.txtName.Font = UiTheme.FontBody
        Me.txtName.Location = New Point(24, 80)
        Me.txtName.MaxLength = 150
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New Size(452, 25)
        Me.txtName.TabIndex = 0
        '
        ' lblPhone
        '
        Me.lblPhone.AutoSize = True
        Me.lblPhone.Font = UiTheme.FontLabel
        Me.lblPhone.ForeColor = UiTheme.SecondaryText
        Me.lblPhone.Location = New Point(24, 118)
        Me.lblPhone.Name = "lblPhone"
        Me.lblPhone.Size = New Size(100, 17)
        Me.lblPhone.Text = "Nomor Telepon"
        '
        ' txtPhone
        '
        Me.txtPhone.Font = UiTheme.FontBody
        Me.txtPhone.Location = New Point(24, 140)
        Me.txtPhone.MaxLength = 30
        Me.txtPhone.Name = "txtPhone"
        Me.txtPhone.Size = New Size(452, 25)
        Me.txtPhone.TabIndex = 1
        '
        ' lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Font = UiTheme.FontLabel
        Me.lblEmail.ForeColor = UiTheme.SecondaryText
        Me.lblEmail.Location = New Point(24, 178)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New Size(41, 17)
        Me.lblEmail.Text = "Email"
        '
        ' txtEmail
        '
        Me.txtEmail.Font = UiTheme.FontBody
        Me.txtEmail.Location = New Point(24, 200)
        Me.txtEmail.MaxLength = 150
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New Size(452, 25)
        Me.txtEmail.TabIndex = 2
        '
        ' lblAddress
        '
        Me.lblAddress.AutoSize = True
        Me.lblAddress.Font = UiTheme.FontLabel
        Me.lblAddress.ForeColor = UiTheme.SecondaryText
        Me.lblAddress.Location = New Point(24, 238)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New Size(45, 17)
        Me.lblAddress.Text = "Alamat"
        '
        ' txtAddress
        '
        Me.txtAddress.AcceptsReturn = True
        Me.txtAddress.Font = UiTheme.FontBody
        Me.txtAddress.Location = New Point(24, 260)
        Me.txtAddress.MaxLength = 300
        Me.txtAddress.Multiline = True
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.ScrollBars = ScrollBars.Vertical
        Me.txtAddress.Size = New Size(452, 72)
        Me.txtAddress.TabIndex = 3
        '
        ' lblError
        '
        Me.lblError.Font = UiTheme.FontSmall
        Me.lblError.ForeColor = UiTheme.Danger
        Me.lblError.Location = New Point(24, 342)
        Me.lblError.Name = "lblError"
        Me.lblError.Size = New Size(452, 44)
        Me.lblError.Text = ""
        '
        ' btnSave
        '
        Me.btnSave.Location = New Point(292, 398)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New Size(88, 34)
        Me.btnSave.TabIndex = 4
        Me.btnSave.Text = "Simpan"
        '
        ' btnCancel
        '
        Me.btnCancel.DialogResult = DialogResult.Cancel
        Me.btnCancel.Location = New Point(388, 398)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New Size(88, 34)
        Me.btnCancel.TabIndex = 5
        Me.btnCancel.Text = "Batal"
        '
        ' FrmCustomerEdit
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiTheme.Surface
        Me.CancelButton = Me.btnCancel
        Me.ClientSize = New Size(500, 452)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.lblPhone)
        Me.Controls.Add(Me.txtPhone)
        Me.Controls.Add(Me.lblEmail)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.lblAddress)
        Me.Controls.Add(Me.txtAddress)
        Me.Controls.Add(Me.lblError)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnCancel)
        Me.Font = UiTheme.FontBody
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCustomerEdit"
        Me.ShowInTaskbar = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Text = "SMARTBOOK HUB - Pelanggan"
        Me.ResumeLayout(False)
    End Sub
End Class
