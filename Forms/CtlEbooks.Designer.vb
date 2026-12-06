Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class CtlEbooks
    Inherits UserControl

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblHeading As Label
    Friend WithEvents lblDescription As Label
    Friend WithEvents btnAdd As Button
    Friend WithEvents pnlToolbar As Panel
    Friend WithEvents lblSearch As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents dgvEbooks As DataGridView
    Friend WithEvents colCode As DataGridViewTextBoxColumn
    Friend WithEvents colTitle As DataGridViewTextBoxColumn
    Friend WithEvents colAuthor As DataGridViewTextBoxColumn
    Friend WithEvents colCategory As DataGridViewTextBoxColumn
    Friend WithEvents colPrice As DataGridViewTextBoxColumn
    Friend WithEvents colPdf As DataGridViewTextBoxColumn
    Friend WithEvents colCover As DataGridViewTextBoxColumn
    Friend WithEvents colEbookId As DataGridViewTextBoxColumn
    Friend WithEvents lblState As Label

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlHeader = New Panel()
        Me.lblHeading = New Label()
        Me.lblDescription = New Label()
        Me.btnAdd = New Button()
        Me.pnlToolbar = New Panel()
        Me.lblSearch = New Label()
        Me.txtSearch = New TextBox()
        Me.btnSearch = New Button()
        Me.btnDelete = New Button()
        Me.btnEdit = New Button()
        Me.btnRefresh = New Button()
        Me.dgvEbooks = New DataGridView()
        Me.colCode = New DataGridViewTextBoxColumn()
        Me.colTitle = New DataGridViewTextBoxColumn()
        Me.colAuthor = New DataGridViewTextBoxColumn()
        Me.colCategory = New DataGridViewTextBoxColumn()
        Me.colPrice = New DataGridViewTextBoxColumn()
        Me.colPdf = New DataGridViewTextBoxColumn()
        Me.colCover = New DataGridViewTextBoxColumn()
        Me.colEbookId = New DataGridViewTextBoxColumn()
        Me.lblState = New Label()
        Me.pnlHeader.SuspendLayout()
        Me.pnlToolbar.SuspendLayout()
        CType(Me.dgvEbooks, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' pnlHeader
        '
        Me.pnlHeader.BackColor = UiTheme.AppBackground
        Me.pnlHeader.Controls.Add(Me.lblHeading)
        Me.pnlHeader.Controls.Add(Me.lblDescription)
        Me.pnlHeader.Controls.Add(Me.btnAdd)
        Me.pnlHeader.Dock = DockStyle.Top
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New Size(900, 72)
        '
        ' lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.Font = UiTheme.FontTitle
        Me.lblHeading.ForeColor = UiTheme.PrimaryText
        Me.lblHeading.Location = New Point(0, 0)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New Size(150, 37)
        Me.lblHeading.Text = "Ebook"
        '
        ' lblDescription
        '
        Me.lblDescription.AutoSize = True
        Me.lblDescription.Font = UiTheme.FontBody
        Me.lblDescription.ForeColor = UiTheme.SecondaryText
        Me.lblDescription.Location = New Point(2, 44)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New Size(560, 17)
        Me.lblDescription.Text = "Kelola ebook dan file PDF. Klik ganda baris untuk melihat detail dan mengunduh PDF."
        '
        ' btnAdd
        '
        Me.btnAdd.Anchor = CType(AnchorStyles.Top Or AnchorStyles.Right, AnchorStyles)
        Me.btnAdd.Location = New Point(760, 8)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New Size(140, 40)
        Me.btnAdd.Text = "Tambah Ebook"
        '
        ' pnlToolbar
        '
        Me.pnlToolbar.Controls.Add(Me.lblSearch)
        Me.pnlToolbar.Controls.Add(Me.txtSearch)
        Me.pnlToolbar.Controls.Add(Me.btnSearch)
        Me.pnlToolbar.Controls.Add(Me.btnRefresh)
        Me.pnlToolbar.Controls.Add(Me.btnEdit)
        Me.pnlToolbar.Controls.Add(Me.btnDelete)
        Me.pnlToolbar.Dock = DockStyle.Top
        Me.pnlToolbar.Name = "pnlToolbar"
        Me.pnlToolbar.Size = New Size(900, 56)
        '
        ' lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Font = UiTheme.FontBody
        Me.lblSearch.ForeColor = UiTheme.SecondaryText
        Me.lblSearch.Location = New Point(0, 19)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New Size(33, 17)
        Me.lblSearch.Text = "Cari"
        '
        ' txtSearch
        '
        Me.txtSearch.Font = UiTheme.FontBody
        Me.txtSearch.Location = New Point(38, 15)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New Size(300, 25)
        '
        ' btnSearch
        '
        Me.btnSearch.Location = New Point(346, 14)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New Size(80, 28)
        Me.btnSearch.Text = "Cari"
        '
        ' btnRefresh
        '
        Me.btnRefresh.Anchor = CType(AnchorStyles.Top Or AnchorStyles.Right, AnchorStyles)
        Me.btnRefresh.Location = New Point(812, 14)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New Size(88, 28)
        Me.btnRefresh.Text = "Muat Ulang"
        '
        ' btnEdit
        '
        Me.btnEdit.Anchor = CType(AnchorStyles.Top Or AnchorStyles.Right, AnchorStyles)
        Me.btnEdit.Location = New Point(718, 14)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New Size(84, 28)
        Me.btnEdit.Text = "Ubah"
        '
        ' btnDelete
        '
        Me.btnDelete.Anchor = CType(AnchorStyles.Top Or AnchorStyles.Right, AnchorStyles)
        Me.btnDelete.Location = New Point(624, 14)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New Size(84, 28)
        Me.btnDelete.Text = "Hapus"
        '
        ' dgvEbooks
        '
        Me.dgvEbooks.AllowUserToAddRows = False
        Me.dgvEbooks.AllowUserToDeleteRows = False
        Me.dgvEbooks.AllowUserToResizeRows = False
        Me.dgvEbooks.AutoGenerateColumns = False
        Me.dgvEbooks.BackgroundColor = UiTheme.Surface
        Me.dgvEbooks.BorderStyle = BorderStyle.None
        Me.dgvEbooks.ColumnHeadersHeight = 40
        Me.dgvEbooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvEbooks.Columns.AddRange(New DataGridViewColumn() {
            Me.colCode, Me.colTitle, Me.colAuthor, Me.colCategory, Me.colPrice, Me.colPdf, Me.colCover, Me.colEbookId})
        Me.dgvEbooks.Dock = DockStyle.Fill
        Me.dgvEbooks.MultiSelect = False
        Me.dgvEbooks.Name = "dgvEbooks"
        Me.dgvEbooks.ReadOnly = True
        Me.dgvEbooks.RowHeadersVisible = False
        Me.dgvEbooks.RowTemplate.Height = 36
        Me.dgvEbooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        '
        ' colCode
        '
        Me.colCode.HeaderText = "Kode"
        Me.colCode.Name = "colCode"
        Me.colCode.ReadOnly = True
        Me.colCode.Width = 128
        '
        ' colTitle
        '
        Me.colTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Me.colTitle.HeaderText = "Judul"
        Me.colTitle.Name = "colTitle"
        Me.colTitle.ReadOnly = True
        '
        ' colAuthor
        '
        Me.colAuthor.HeaderText = "Penulis"
        Me.colAuthor.Name = "colAuthor"
        Me.colAuthor.ReadOnly = True
        Me.colAuthor.Width = 130
        '
        ' colCategory
        '
        Me.colCategory.HeaderText = "Kategori"
        Me.colCategory.Name = "colCategory"
        Me.colCategory.ReadOnly = True
        Me.colCategory.Width = 120
        '
        ' colPrice
        '
        Me.colPrice.HeaderText = "Harga"
        Me.colPrice.Name = "colPrice"
        Me.colPrice.ReadOnly = True
        Me.colPrice.Width = 110
        '
        ' colPdf
        '
        Me.colPdf.HeaderText = "PDF"
        Me.colPdf.Name = "colPdf"
        Me.colPdf.ReadOnly = True
        Me.colPdf.Width = 88
        '
        ' colCover
        '
        Me.colCover.HeaderText = "Cover"
        Me.colCover.Name = "colCover"
        Me.colCover.ReadOnly = True
        Me.colCover.Width = 88
        '
        ' colEbookId
        '
        Me.colEbookId.HeaderText = "ID"
        Me.colEbookId.Name = "colEbookId"
        Me.colEbookId.ReadOnly = True
        Me.colEbookId.Visible = False
        '
        ' lblState
        '
        Me.lblState.BackColor = UiTheme.Surface
        Me.lblState.Dock = DockStyle.Fill
        Me.lblState.Font = UiTheme.FontBody
        Me.lblState.ForeColor = UiTheme.SecondaryText
        Me.lblState.Name = "lblState"
        Me.lblState.Padding = New Padding(0, 24, 0, 0)
        Me.lblState.Text = ""
        Me.lblState.TextAlign = ContentAlignment.TopCenter
        Me.lblState.Visible = False
        '
        ' CtlEbooks
        '
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiTheme.AppBackground
        Me.Controls.Add(Me.lblState)
        Me.Controls.Add(Me.dgvEbooks)
        Me.Controls.Add(Me.pnlToolbar)
        Me.Controls.Add(Me.pnlHeader)
        Me.Name = "CtlEbooks"
        Me.Size = New Size(900, 600)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlToolbar.ResumeLayout(False)
        CType(Me.dgvEbooks, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub
End Class
