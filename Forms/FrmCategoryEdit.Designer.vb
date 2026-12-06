Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class FrmCategoryEdit
    Inherits Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblName As Label
    Friend WithEvents txtName As TextBox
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
        Me.lblTitle.Location = New Point(24, 20)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New Size(180, 21)
        Me.lblTitle.Text = "Tambah Kategori"
        '
        ' lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Font = UiTheme.FontLabel
        Me.lblName.ForeColor = UiTheme.SecondaryText
        Me.lblName.Location = New Point(24, 64)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New Size(96, 17)
        Me.lblName.Text = "Nama Kategori"
        '
        ' txtName
        '
        Me.txtName.Font = UiTheme.FontBody
        Me.txtName.Location = New Point(24, 86)
        Me.txtName.MaxLength = 100
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New Size(392, 25)
        '
        ' lblError
        '
        Me.lblError.Font = UiTheme.FontSmall
        Me.lblError.ForeColor = UiTheme.Danger
        Me.lblError.Location = New Point(24, 120)
        Me.lblError.Name = "lblError"
        Me.lblError.Size = New Size(392, 38)
        Me.lblError.Text = ""
        '
        ' btnSave
        '
        Me.btnSave.Location = New Point(232, 168)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New Size(88, 34)
        Me.btnSave.Text = "Simpan"
        '
        ' btnCancel
        '
        Me.btnCancel.DialogResult = DialogResult.Cancel
        Me.btnCancel.Location = New Point(328, 168)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New Size(88, 34)
        Me.btnCancel.Text = "Batal"
        '
        ' FrmCategoryEdit
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiTheme.Surface
        Me.CancelButton = Me.btnCancel
        Me.ClientSize = New Size(440, 224)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.lblError)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnCancel)
        Me.Font = UiTheme.FontBody
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCategoryEdit"
        Me.ShowInTaskbar = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Text = "SMARTBOOK HUB - Kategori"
        Me.ResumeLayout(False)
    End Sub
End Class