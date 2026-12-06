Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class FrmBookEdit
    Inherits Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblCode As Label
    Friend WithEvents txtCode As TextBox
    Friend WithEvents lblBookTitle As Label
    Friend WithEvents txtTitle As TextBox
    Friend WithEvents lblAuthor As Label
    Friend WithEvents txtAuthor As TextBox
    Friend WithEvents lblIsbn As Label
    Friend WithEvents txtIsbn As TextBox
    Friend WithEvents lblCategory As Label
    Friend WithEvents cboCategory As ComboBox
    Friend WithEvents lblPrice As Label
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents lblStock As Label
    Friend WithEvents txtStock As TextBox
    Friend WithEvents lblError As Label
    Friend WithEvents lblCover As Label
    Friend WithEvents picCover As PictureBox
    Friend WithEvents lblCoverInfo As Label
    Friend WithEvents btnChooseCover As Button
    Friend WithEvents btnRemoveCover As Button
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
        Me.lblCode = New Label()
        Me.txtCode = New TextBox()
        Me.lblBookTitle = New Label()
        Me.txtTitle = New TextBox()
        Me.lblAuthor = New Label()
        Me.txtAuthor = New TextBox()
        Me.lblIsbn = New Label()
        Me.txtIsbn = New TextBox()
        Me.lblCategory = New Label()
        Me.cboCategory = New ComboBox()
        Me.lblPrice = New Label()
        Me.txtPrice = New TextBox()
        Me.lblStock = New Label()
        Me.txtStock = New TextBox()
        Me.lblError = New Label()
        Me.lblCover = New Label()
        Me.picCover = New PictureBox()
        Me.lblCoverInfo = New Label()
        Me.btnChooseCover = New Button()
        Me.btnRemoveCover = New Button()
        Me.btnSave = New Button()
        Me.btnCancel = New Button()
        CType(Me.picCover, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = UiTheme.FontH2
        Me.lblTitle.ForeColor = UiTheme.PrimaryText
        Me.lblTitle.Location = New Point(24, 18)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New Size(150, 21)
        Me.lblTitle.Text = "Tambah Buku"
        '
        ' lblCode
        '
        Me.lblCode.AutoSize = True
        Me.lblCode.Font = UiTheme.FontLabel
        Me.lblCode.ForeColor = UiTheme.SecondaryText
        Me.lblCode.Location = New Point(24, 58)
        Me.lblCode.Name = "lblCode"
        Me.lblCode.Size = New Size(68, 17)
        Me.lblCode.Text = "Kode Buku"
        '
        ' txtCode
        '
        Me.txtCode.Font = UiTheme.FontBody
        Me.txtCode.Location = New Point(24, 80)
        Me.txtCode.MaxLength = 30
        Me.txtCode.Name = "txtCode"
        Me.txtCode.Size = New Size(420, 25)
        '
        ' lblBookTitle
        '
        Me.lblBookTitle.AutoSize = True
        Me.lblBookTitle.Font = UiTheme.FontLabel
        Me.lblBookTitle.ForeColor = UiTheme.SecondaryText
        Me.lblBookTitle.Location = New Point(24, 118)
        Me.lblBookTitle.Name = "lblBookTitle"
        Me.lblBookTitle.Size = New Size(40, 17)
        Me.lblBookTitle.Text = "Judul"
        '
        ' txtTitle
        '
        Me.txtTitle.Font = UiTheme.FontBody
        Me.txtTitle.Location = New Point(24, 140)
        Me.txtTitle.MaxLength = 200
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New Size(420, 25)
        '
        ' lblAuthor
        '
        Me.lblAuthor.AutoSize = True
        Me.lblAuthor.Font = UiTheme.FontLabel
        Me.lblAuthor.ForeColor = UiTheme.SecondaryText
        Me.lblAuthor.Location = New Point(24, 178)
        Me.lblAuthor.Name = "lblAuthor"
        Me.lblAuthor.Size = New Size(48, 17)
        Me.lblAuthor.Text = "Penulis"
        '
        ' txtAuthor
        '
        Me.txtAuthor.Font = UiTheme.FontBody
        Me.txtAuthor.Location = New Point(24, 200)
        Me.txtAuthor.MaxLength = 150
        Me.txtAuthor.Name = "txtAuthor"
        Me.txtAuthor.Size = New Size(420, 25)
        '
        ' lblIsbn
        '
        Me.lblIsbn.AutoSize = True
        Me.lblIsbn.Font = UiTheme.FontLabel
        Me.lblIsbn.ForeColor = UiTheme.SecondaryText
        Me.lblIsbn.Location = New Point(24, 238)
        Me.lblIsbn.Name = "lblIsbn"
        Me.lblIsbn.Size = New Size(36, 17)
        Me.lblIsbn.Text = "ISBN"
        '
        ' txtIsbn
        '
        Me.txtIsbn.Font = UiTheme.FontBody
        Me.txtIsbn.Location = New Point(24, 260)
        Me.txtIsbn.MaxLength = 30
        Me.txtIsbn.Name = "txtIsbn"
        Me.txtIsbn.Size = New Size(420, 25)
        '
        ' lblCategory
        '
        Me.lblCategory.AutoSize = True
        Me.lblCategory.Font = UiTheme.FontLabel
        Me.lblCategory.ForeColor = UiTheme.SecondaryText
        Me.lblCategory.Location = New Point(24, 298)
        Me.lblCategory.Name = "lblCategory"
        Me.lblCategory.Size = New Size(62, 17)
        Me.lblCategory.Text = "Kategori"
        '
        ' cboCategory
        '
        Me.cboCategory.DropDownStyle = ComboBoxStyle.DropDownList
        Me.cboCategory.Font = UiTheme.FontBody
        Me.cboCategory.FormattingEnabled = True
        Me.cboCategory.Location = New Point(24, 320)
        Me.cboCategory.Name = "cboCategory"
        Me.cboCategory.Size = New Size(420, 25)
        '
        ' lblPrice
        '
        Me.lblPrice.AutoSize = True
        Me.lblPrice.Font = UiTheme.FontLabel
        Me.lblPrice.ForeColor = UiTheme.SecondaryText
        Me.lblPrice.Location = New Point(24, 358)
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.Size = New Size(66, 17)
        Me.lblPrice.Text = "Harga (Rp)"
        '
        ' txtPrice
        '
        Me.txtPrice.Font = UiTheme.FontBody
        Me.txtPrice.Location = New Point(24, 380)
        Me.txtPrice.MaxLength = 24
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New Size(196, 25)
        '
        ' lblStock
        '
        Me.lblStock.AutoSize = True
        Me.lblStock.Font = UiTheme.FontLabel
        Me.lblStock.ForeColor = UiTheme.SecondaryText
        Me.lblStock.Location = New Point(248, 358)
        Me.lblStock.Name = "lblStock"
        Me.lblStock.Size = New Size(33, 17)
        Me.lblStock.Text = "Stok"
        '
        ' txtStock
        '
        Me.txtStock.Font = UiTheme.FontBody
        Me.txtStock.Location = New Point(248, 380)
        Me.txtStock.MaxLength = 9
        Me.txtStock.Name = "txtStock"
        Me.txtStock.Size = New Size(196, 25)
        '
        ' lblError
        '
        Me.lblError.Font = UiTheme.FontSmall
        Me.lblError.ForeColor = UiTheme.Danger
        Me.lblError.Location = New Point(24, 418)
        Me.lblError.Name = "lblError"
        Me.lblError.Size = New Size(420, 60)
        Me.lblError.Text = ""
        '
        ' lblCover
        '
        Me.lblCover.AutoSize = True
        Me.lblCover.Font = UiTheme.FontLabel
        Me.lblCover.ForeColor = UiTheme.SecondaryText
        Me.lblCover.Location = New Point(470, 58)
        Me.lblCover.Name = "lblCover"
        Me.lblCover.Size = New Size(42, 17)
        Me.lblCover.Text = "Cover"
        '
        ' picCover
        '
        Me.picCover.BackColor = UiTheme.AppBackground
        Me.picCover.BorderStyle = BorderStyle.FixedSingle
        Me.picCover.Location = New Point(470, 80)
        Me.picCover.Name = "picCover"
        Me.picCover.Size = New Size(300, 320)
        Me.picCover.SizeMode = PictureBoxSizeMode.Zoom
        Me.picCover.TabStop = False
        '
        ' lblCoverInfo
        '
        Me.lblCoverInfo.Font = UiTheme.FontSmall
        Me.lblCoverInfo.ForeColor = UiTheme.SecondaryText
        Me.lblCoverInfo.Location = New Point(470, 406)
        Me.lblCoverInfo.Name = "lblCoverInfo"
        Me.lblCoverInfo.Size = New Size(300, 34)
        Me.lblCoverInfo.Text = "Belum ada cover."
        '
        ' btnChooseCover
        '
        Me.btnChooseCover.Location = New Point(470, 446)
        Me.btnChooseCover.Name = "btnChooseCover"
        Me.btnChooseCover.Size = New Size(142, 34)
        Me.btnChooseCover.Text = "Pilih Cover"
        '
        ' btnRemoveCover
        '
        Me.btnRemoveCover.Location = New Point(628, 446)
        Me.btnRemoveCover.Name = "btnRemoveCover"
        Me.btnRemoveCover.Size = New Size(142, 34)
        Me.btnRemoveCover.Text = "Hapus Cover"
        '
        ' btnSave
        '
        Me.btnSave.Location = New Point(596, 536)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New Size(88, 34)
        Me.btnSave.Text = "Simpan"
        '
        ' btnCancel
        '
        Me.btnCancel.DialogResult = DialogResult.Cancel
        Me.btnCancel.Location = New Point(692, 536)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New Size(88, 34)
        Me.btnCancel.Text = "Batal"
        '
        ' FrmBookEdit
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiTheme.Surface
        Me.CancelButton = Me.btnCancel
        Me.ClientSize = New Size(800, 592)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblCode)
        Me.Controls.Add(Me.txtCode)
        Me.Controls.Add(Me.lblBookTitle)
        Me.Controls.Add(Me.txtTitle)
        Me.Controls.Add(Me.lblAuthor)
        Me.Controls.Add(Me.txtAuthor)
        Me.Controls.Add(Me.lblIsbn)
        Me.Controls.Add(Me.txtIsbn)
        Me.Controls.Add(Me.lblCategory)
        Me.Controls.Add(Me.cboCategory)
        Me.Controls.Add(Me.lblPrice)
        Me.Controls.Add(Me.txtPrice)
        Me.Controls.Add(Me.lblStock)
        Me.Controls.Add(Me.txtStock)
        Me.Controls.Add(Me.lblError)
        Me.Controls.Add(Me.lblCover)
        Me.Controls.Add(Me.picCover)
        Me.Controls.Add(Me.lblCoverInfo)
        Me.Controls.Add(Me.btnChooseCover)
        Me.Controls.Add(Me.btnRemoveCover)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnCancel)
        Me.Font = UiTheme.FontBody
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmBookEdit"
        Me.ShowInTaskbar = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Text = "SMARTBOOK HUB - Buku"
        CType(Me.picCover, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub
End Class