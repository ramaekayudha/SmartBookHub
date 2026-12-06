Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class CtlBooks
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
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents dgvBooks As DataGridView
    Friend WithEvents colBookCode As DataGridViewTextBoxColumn
    Friend WithEvents colTitle As DataGridViewTextBoxColumn
    Friend WithEvents colCategory As DataGridViewTextBoxColumn
    Friend WithEvents colPrice As DataGridViewTextBoxColumn
    Friend WithEvents colStock As DataGridViewTextBoxColumn
    Friend WithEvents colBookId As DataGridViewTextBoxColumn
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
        Me.dgvBooks = New DataGridView()
        Me.colBookCode = New DataGridViewTextBoxColumn()
        Me.colTitle = New DataGridViewTextBoxColumn()
        Me.colCategory = New DataGridViewTextBoxColumn()
        Me.colPrice = New DataGridViewTextBoxColumn()
        Me.colStock = New DataGridViewTextBoxColumn()
        Me.colBookId = New DataGridViewTextBoxColumn()
        Me.lblState = New Label()
        Me.pnlHeader.SuspendLayout()
        Me.pnlToolbar.SuspendLayout()
        CType(Me.dgvBooks, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblHeading.Text = "Buku"
        '
        ' lblDescription
        '
        Me.lblDescription.AutoSize = True
        Me.lblDescription.Font = UiTheme.FontBody
        Me.lblDescription.ForeColor = UiTheme.SecondaryText
        Me.lblDescription.Location = New Point(2, 44)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New Size(520, 17)
        Me.lblDescription.Text = "Kelola data buku fisik: identitas, kategori, harga, stok, dan cover buku."
        '
        ' btnAdd
        '
        Me.btnAdd.Anchor = CType(AnchorStyles.Top Or AnchorStyles.Right, AnchorStyles)
        Me.btnAdd.Location = New Point(768, 8)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New Size(132, 40)
        Me.btnAdd.Text = "Tambah Buku"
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
        ' dgvBooks
        '
        Me.dgvBooks.AllowUserToAddRows = False
        Me.dgvBooks.AllowUserToDeleteRows = False
        Me.dgvBooks.AllowUserToResizeRows = False
        Me.dgvBooks.AutoGenerateColumns = False
        Me.dgvBooks.BackgroundColor = UiTheme.Surface
        Me.dgvBooks.BorderStyle = BorderStyle.None
        Me.dgvBooks.ColumnHeadersHeight = 40
        Me.dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvBooks.Columns.AddRange(New DataGridViewColumn() {
            Me.colBookCode, Me.colTitle, Me.colCategory, Me.colPrice, Me.colStock, Me.colBookId})
        Me.dgvBooks.Dock = DockStyle.Fill
        Me.dgvBooks.MultiSelect = False
        Me.dgvBooks.Name = "dgvBooks"
        Me.dgvBooks.ReadOnly = True
        Me.dgvBooks.RowHeadersVisible = False
        Me.dgvBooks.RowTemplate.Height = 36
        Me.dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        '
        ' colBookCode
        '
        Me.colBookCode.HeaderText = "Kode"
        Me.colBookCode.Name = "colBookCode"
        Me.colBookCode.ReadOnly = True
        Me.colBookCode.Width = 95
        '
        ' colTitle
        '
        Me.colTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Me.colTitle.HeaderText = "Judul"
        Me.colTitle.Name = "colTitle"
        Me.colTitle.ReadOnly = True
        '
        ' colCategory
        '
        Me.colCategory.HeaderText = "Kategori"
        Me.colCategory.Name = "colCategory"
        Me.colCategory.ReadOnly = True
        Me.colCategory.Width = 150
        '
        ' colPrice
        '
        Me.colPrice.HeaderText = "Harga"
        Me.colPrice.Name = "colPrice"
        Me.colPrice.ReadOnly = True
        Me.colPrice.Width = 120
        '
        ' colStock
        '
        Me.colStock.HeaderText = "Stok"
        Me.colStock.Name = "colStock"
        Me.colStock.ReadOnly = True
        Me.colStock.Width = 70
        '
        ' colBookId
        '
        Me.colBookId.HeaderText = "ID"
        Me.colBookId.Name = "colBookId"
        Me.colBookId.ReadOnly = True
        Me.colBookId.Visible = False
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
        ' CtlBooks
        '
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiTheme.AppBackground
        Me.Controls.Add(Me.lblState)
        Me.Controls.Add(Me.dgvBooks)
        Me.Controls.Add(Me.pnlToolbar)
        Me.Controls.Add(Me.pnlHeader)
        Me.Name = "CtlBooks"
        Me.Size = New Size(900, 600)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlToolbar.ResumeLayout(False)
        CType(Me.dgvBooks, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub
End Class