Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class FrmPrintPreview
    Inherits Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlToolbar As Panel
    Friend WithEvents lblPreviewTitle As Label
    Friend WithEvents btnPrint As Button
    Friend WithEvents btnPageSetup As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents preview As PrintPreviewControl
    Friend WithEvents lblHint As Label

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlToolbar = New Panel()
        Me.lblPreviewTitle = New Label()
        Me.btnPrint = New Button()
        Me.btnPageSetup = New Button()
        Me.btnClose = New Button()
        Me.preview = New PrintPreviewControl()
        Me.lblHint = New Label()
        Me.pnlToolbar.SuspendLayout()
        Me.SuspendLayout()
        '
        ' pnlToolbar
        '
        Me.pnlToolbar.BackColor = UiTheme.Surface
        Me.pnlToolbar.Controls.Add(Me.lblPreviewTitle)
        Me.pnlToolbar.Controls.Add(Me.btnPrint)
        Me.pnlToolbar.Controls.Add(Me.btnPageSetup)
        Me.pnlToolbar.Controls.Add(Me.btnClose)
        Me.pnlToolbar.Dock = DockStyle.Top
        Me.pnlToolbar.Name = "pnlToolbar"
        Me.pnlToolbar.Size = New Size(1100, 56)
        '
        ' lblPreviewTitle
        '
        Me.lblPreviewTitle.Anchor = AnchorStyles.Left Or AnchorStyles.Top
        Me.lblPreviewTitle.AutoSize = True
        Me.lblPreviewTitle.Font = UiTheme.FontH2
        Me.lblPreviewTitle.ForeColor = UiTheme.PrimaryText
        Me.lblPreviewTitle.Location = New Point(16, 16)
        Me.lblPreviewTitle.Name = "lblPreviewTitle"
        Me.lblPreviewTitle.Size = New Size(240, 21)
        Me.lblPreviewTitle.Text = "Pratinjau Cetak"
        '
        ' btnPrint
        '
        Me.btnPrint.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnPrint.Location = New Point(700, 12)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New Size(100, 32)
        Me.btnPrint.TabIndex = 0
        Me.btnPrint.Text = "Cetak"
        '
        ' btnPageSetup
        '
        Me.btnPageSetup.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnPageSetup.Location = New Point(810, 12)
        Me.btnPageSetup.Name = "btnPageSetup"
        Me.btnPageSetup.Size = New Size(156, 32)
        Me.btnPageSetup.TabIndex = 1
        Me.btnPageSetup.Text = "Pengaturan Halaman"
        '
        ' btnClose
        '
        Me.btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnClose.Location = New Point(976, 12)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New Size(108, 32)
        Me.btnClose.TabIndex = 2
        Me.btnClose.Text = "Tutup"
        '
        ' preview
        '
        Me.preview.AutoZoom = True
        Me.preview.BackColor = UiTheme.AppBackground
        Me.preview.Dock = DockStyle.Fill
        Me.preview.Name = "preview"
        Me.preview.TabIndex = 3
        Me.preview.UseAntiAlias = True
        Me.preview.Zoom = 1.0R
        '
        ' lblHint
        '
        Me.lblHint.BackColor = UiTheme.AppBackground
        Me.lblHint.Dock = DockStyle.Bottom
        Me.lblHint.Font = UiTheme.FontSmall
        Me.lblHint.ForeColor = UiTheme.SecondaryText
        Me.lblHint.Name = "lblHint"
        Me.lblHint.Padding = New Padding(16, 0, 16, 0)
        Me.lblHint.Size = New Size(1100, 30)
        Me.lblHint.Text = "Periksa pratinjau, pilih printer dan pengaturan halaman, lalu tekan Cetak. Menutup pratinjau tidak mencetak apa pun."
        Me.lblHint.TextAlign = ContentAlignment.MiddleLeft
        '
        ' FrmPrintPreview
        '
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiTheme.AppBackground
        Me.CancelButton = Me.btnClose
        Me.ClientSize = New Size(1100, 720)
        Me.Controls.Add(Me.preview)
        Me.Controls.Add(Me.lblHint)
        Me.Controls.Add(Me.pnlToolbar)
        Me.Font = UiTheme.FontBody
        Me.MinimizeBox = False
        Me.MinimumSize = New Size(900, 640)
        Me.Name = "FrmPrintPreview"
        Me.ShowInTaskbar = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Text = "Pratinjau Cetak"
        Me.pnlToolbar.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub
End Class
