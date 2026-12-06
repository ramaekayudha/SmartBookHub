Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class FrmEbookDetail
    Inherits Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents lblHeading As Label
    Friend WithEvents lblCode As Label
    Friend WithEvents picCover As PictureBox
    Friend WithEvents lblNoCover As Label
    Friend WithEvents lblTitleCaption As Label
    Friend WithEvents lblTitleValue As Label
    Friend WithEvents lblAuthorCaption As Label
    Friend WithEvents lblAuthorValue As Label
    Friend WithEvents lblCategoryCaption As Label
    Friend WithEvents lblCategoryValue As Label
    Friend WithEvents lblPriceCaption As Label
    Friend WithEvents lblPriceValue As Label
    Friend WithEvents lblPdfCaption As Label
    Friend WithEvents lblPdfValue As Label
    Friend WithEvents lblCoverCaption As Label
    Friend WithEvents lblCoverValue As Label
    Friend WithEvents lblHint As Label
    Friend WithEvents btnDownload As Button
    Friend WithEvents btnOpenPdf As Button
    Friend WithEvents btnClose As Button

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblHeading = New Label()
        Me.lblCode = New Label()
        Me.picCover = New PictureBox()
        Me.lblNoCover = New Label()
        Me.lblTitleCaption = New Label()
        Me.lblTitleValue = New Label()
        Me.lblAuthorCaption = New Label()
        Me.lblAuthorValue = New Label()
        Me.lblCategoryCaption = New Label()
        Me.lblCategoryValue = New Label()
        Me.lblPriceCaption = New Label()
        Me.lblPriceValue = New Label()
        Me.lblPdfCaption = New Label()
        Me.lblPdfValue = New Label()
        Me.lblCoverCaption = New Label()
        Me.lblCoverValue = New Label()
        Me.lblHint = New Label()
        Me.btnDownload = New Button()
        Me.btnOpenPdf = New Button()
        Me.btnClose = New Button()
        CType(Me.picCover, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.Font = UiTheme.FontH2
        Me.lblHeading.ForeColor = UiTheme.PrimaryText
        Me.lblHeading.Location = New Point(24, 18)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New Size(150, 21)
        Me.lblHeading.Text = "Detail Ebook"
        '
        ' lblCode
        '
        Me.lblCode.AutoSize = True
        Me.lblCode.Font = UiTheme.FontBody
        Me.lblCode.ForeColor = UiTheme.SecondaryText
        Me.lblCode.Location = New Point(24, 44)
        Me.lblCode.Name = "lblCode"
        Me.lblCode.Size = New Size(80, 17)
        Me.lblCode.Text = "-"
        '
        ' picCover
        '
        Me.picCover.BackColor = UiTheme.AppBackground
        Me.picCover.BorderStyle = BorderStyle.FixedSingle
        Me.picCover.Location = New Point(24, 76)
        Me.picCover.Name = "picCover"
        Me.picCover.Size = New Size(220, 280)
        Me.picCover.SizeMode = PictureBoxSizeMode.Zoom
        Me.picCover.TabStop = False
        '
        ' lblNoCover
        '
        Me.lblNoCover.Font = UiTheme.FontSmall
        Me.lblNoCover.ForeColor = UiTheme.SecondaryText
        Me.lblNoCover.Location = New Point(24, 76)
        Me.lblNoCover.Name = "lblNoCover"
        Me.lblNoCover.Size = New Size(220, 280)
        Me.lblNoCover.Text = "Tidak ada cover"
        Me.lblNoCover.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lblTitleCaption
        '
        Me.lblTitleCaption.AutoSize = True
        Me.lblTitleCaption.Font = UiTheme.FontLabel
        Me.lblTitleCaption.ForeColor = UiTheme.SecondaryText
        Me.lblTitleCaption.Location = New Point(270, 76)
        Me.lblTitleCaption.Name = "lblTitleCaption"
        Me.lblTitleCaption.Size = New Size(40, 17)
        Me.lblTitleCaption.Text = "Judul"
        '
        ' lblTitleValue
        '
        Me.lblTitleValue.Font = UiTheme.FontH2
        Me.lblTitleValue.ForeColor = UiTheme.PrimaryText
        Me.lblTitleValue.Location = New Point(270, 96)
        Me.lblTitleValue.Name = "lblTitleValue"
        Me.lblTitleValue.Size = New Size(420, 50)
        Me.lblTitleValue.Text = "-"
        '
        ' lblAuthorCaption
        '
        Me.lblAuthorCaption.AutoSize = True
        Me.lblAuthorCaption.Font = UiTheme.FontLabel
        Me.lblAuthorCaption.ForeColor = UiTheme.SecondaryText
        Me.lblAuthorCaption.Location = New Point(270, 156)
        Me.lblAuthorCaption.Name = "lblAuthorCaption"
        Me.lblAuthorCaption.Size = New Size(48, 17)
        Me.lblAuthorCaption.Text = "Penulis"
        '
        ' lblAuthorValue
        '
        Me.lblAuthorValue.Font = UiTheme.FontBody
        Me.lblAuthorValue.ForeColor = UiTheme.PrimaryText
        Me.lblAuthorValue.Location = New Point(270, 176)
        Me.lblAuthorValue.Name = "lblAuthorValue"
        Me.lblAuthorValue.Size = New Size(420, 22)
        Me.lblAuthorValue.Text = "-"
        '
        ' lblCategoryCaption
        '
        Me.lblCategoryCaption.AutoSize = True
        Me.lblCategoryCaption.Font = UiTheme.FontLabel
        Me.lblCategoryCaption.ForeColor = UiTheme.SecondaryText
        Me.lblCategoryCaption.Location = New Point(270, 208)
        Me.lblCategoryCaption.Name = "lblCategoryCaption"
        Me.lblCategoryCaption.Size = New Size(62, 17)
        Me.lblCategoryCaption.Text = "Kategori"
        '
        ' lblCategoryValue
        '
        Me.lblCategoryValue.Font = UiTheme.FontBody
        Me.lblCategoryValue.ForeColor = UiTheme.PrimaryText
        Me.lblCategoryValue.Location = New Point(270, 228)
        Me.lblCategoryValue.Name = "lblCategoryValue"
        Me.lblCategoryValue.Size = New Size(420, 22)
        Me.lblCategoryValue.Text = "-"
        '
        ' lblPriceCaption
        '
        Me.lblPriceCaption.AutoSize = True
        Me.lblPriceCaption.Font = UiTheme.FontLabel
        Me.lblPriceCaption.ForeColor = UiTheme.SecondaryText
        Me.lblPriceCaption.Location = New Point(270, 260)
        Me.lblPriceCaption.Name = "lblPriceCaption"
        Me.lblPriceCaption.Size = New Size(66, 17)
        Me.lblPriceCaption.Text = "Harga"
        '
        ' lblPriceValue
        '
        Me.lblPriceValue.Font = UiTheme.FontH2
        Me.lblPriceValue.ForeColor = UiTheme.PrimaryAccent
        Me.lblPriceValue.Location = New Point(270, 280)
        Me.lblPriceValue.Name = "lblPriceValue"
        Me.lblPriceValue.Size = New Size(420, 28)
        Me.lblPriceValue.Text = "-"
        '
        ' lblPdfCaption
        '
        Me.lblPdfCaption.AutoSize = True
        Me.lblPdfCaption.Font = UiTheme.FontLabel
        Me.lblPdfCaption.ForeColor = UiTheme.SecondaryText
        Me.lblPdfCaption.Location = New Point(270, 322)
        Me.lblPdfCaption.Name = "lblPdfCaption"
        Me.lblPdfCaption.Size = New Size(58, 17)
        Me.lblPdfCaption.Text = "File PDF"
        '
        ' lblPdfValue
        '
        Me.lblPdfValue.Font = UiTheme.FontBody
        Me.lblPdfValue.ForeColor = UiTheme.PrimaryText
        Me.lblPdfValue.Location = New Point(270, 342)
        Me.lblPdfValue.Name = "lblPdfValue"
        Me.lblPdfValue.Size = New Size(420, 44)
        Me.lblPdfValue.Text = "-"
        '
        ' lblCoverCaption
        '
        Me.lblCoverCaption.AutoSize = True
        Me.lblCoverCaption.Font = UiTheme.FontLabel
        Me.lblCoverCaption.ForeColor = UiTheme.SecondaryText
        Me.lblCoverCaption.Location = New Point(270, 394)
        Me.lblCoverCaption.Name = "lblCoverCaption"
        Me.lblCoverCaption.Size = New Size(42, 17)
        Me.lblCoverCaption.Text = "Cover"
        '
        ' lblCoverValue
        '
        Me.lblCoverValue.Font = UiTheme.FontBody
        Me.lblCoverValue.ForeColor = UiTheme.PrimaryText
        Me.lblCoverValue.Location = New Point(270, 414)
        Me.lblCoverValue.Name = "lblCoverValue"
        Me.lblCoverValue.Size = New Size(420, 22)
        Me.lblCoverValue.Text = "-"
        '
        ' lblHint
        '
        Me.lblHint.Font = UiTheme.FontSmall
        Me.lblHint.ForeColor = UiTheme.SecondaryText
        Me.lblHint.Location = New Point(24, 372)
        Me.lblHint.Name = "lblHint"
        Me.lblHint.Size = New Size(220, 60)
        Me.lblHint.Text = "Pratinjau ini hanya menampilkan metadata. PDF tidak dibuka di dalam aplikasi."
        '
        ' btnDownload
        '
        Me.btnDownload.Location = New Point(430, 500)
        Me.btnDownload.Name = "btnDownload"
        Me.btnDownload.Size = New Size(124, 34)
        Me.btnDownload.Text = "Unduh PDF"
        '
        ' btnOpenPdf
        '
        Me.btnOpenPdf.Location = New Point(562, 500)
        Me.btnOpenPdf.Name = "btnOpenPdf"
        Me.btnOpenPdf.Size = New Size(112, 34)
        Me.btnOpenPdf.Text = "Buka PDF"
        '
        ' btnClose
        '
        Me.btnClose.DialogResult = DialogResult.OK
        Me.btnClose.Location = New Point(682, 500)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New Size(88, 34)
        Me.btnClose.Text = "Tutup"
        '
        ' FrmEbookDetail
        '
        Me.AcceptButton = Me.btnClose
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiTheme.Surface
        Me.CancelButton = Me.btnClose
        Me.ClientSize = New Size(794, 556)
        Me.Controls.Add(Me.lblHeading)
        Me.Controls.Add(Me.lblCode)
        Me.Controls.Add(Me.picCover)
        Me.Controls.Add(Me.lblNoCover)
        Me.Controls.Add(Me.lblTitleCaption)
        Me.Controls.Add(Me.lblTitleValue)
        Me.Controls.Add(Me.lblAuthorCaption)
        Me.Controls.Add(Me.lblAuthorValue)
        Me.Controls.Add(Me.lblCategoryCaption)
        Me.Controls.Add(Me.lblCategoryValue)
        Me.Controls.Add(Me.lblPriceCaption)
        Me.Controls.Add(Me.lblPriceValue)
        Me.Controls.Add(Me.lblPdfCaption)
        Me.Controls.Add(Me.lblPdfValue)
        Me.Controls.Add(Me.lblCoverCaption)
        Me.Controls.Add(Me.lblCoverValue)
        Me.Controls.Add(Me.lblHint)
        Me.Controls.Add(Me.btnDownload)
        Me.Controls.Add(Me.btnOpenPdf)
        Me.Controls.Add(Me.btnClose)
        Me.Font = UiTheme.FontBody
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmEbookDetail"
        Me.ShowInTaskbar = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Text = "SMARTBOOK HUB - Detail Ebook"
        CType(Me.picCover, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub
End Class
