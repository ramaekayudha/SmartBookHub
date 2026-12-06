Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class CtlCategories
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
    Friend WithEvents dgvCategories As DataGridView
    Friend WithEvents colCategoryName As DataGridViewTextBoxColumn
    Friend WithEvents colCategoryId As DataGridViewTextBoxColumn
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
        Me.dgvCategories = New DataGridView()
        Me.colCategoryName = New DataGridViewTextBoxColumn()
        Me.colCategoryId = New DataGridViewTextBoxColumn()
        Me.lblState = New Label()
        Me.pnlHeader.SuspendLayout()
        Me.pnlToolbar.SuspendLayout()
        CType(Me.dgvCategories, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblHeading.Size = New Size(260, 37)
        Me.lblHeading.Text = "Kategori"
        '
        ' lblDescription
        '
        Me.lblDescription.AutoSize = True
        Me.lblDescription.Font = UiTheme.FontBody
        Me.lblDescription.ForeColor = UiTheme.SecondaryText
        Me.lblDescription.Location = New Point(2, 44)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New Size(480, 17)
        Me.lblDescription.Text = "Kelola kategori buku: tambah, cari, ubah, dan hapus kategori yang belum digunakan."
        '
        ' btnAdd
        '
        Me.btnAdd.Anchor = CType(AnchorStyles.Top Or AnchorStyles.Right, AnchorStyles)
        Me.btnAdd.Location = New Point(744, 8)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New Size(156, 40)
        Me.btnAdd.Text = "Tambah Kategori"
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
        ' dgvCategories
        '
        Me.dgvCategories.AllowUserToAddRows = False
        Me.dgvCategories.AllowUserToDeleteRows = False
        Me.dgvCategories.AllowUserToResizeRows = False
        Me.dgvCategories.AutoGenerateColumns = False
        Me.dgvCategories.BackgroundColor = UiTheme.Surface
        Me.dgvCategories.BorderStyle = BorderStyle.None
        Me.dgvCategories.ColumnHeadersHeight = 40
        Me.dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvCategories.Columns.AddRange(New DataGridViewColumn() {Me.colCategoryName, Me.colCategoryId})
        Me.dgvCategories.Dock = DockStyle.Fill
        Me.dgvCategories.MultiSelect = False
        Me.dgvCategories.Name = "dgvCategories"
        Me.dgvCategories.ReadOnly = True
        Me.dgvCategories.RowHeadersVisible = False
        Me.dgvCategories.RowTemplate.Height = 36
        Me.dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        '
        ' colCategoryName
        '
        Me.colCategoryName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Me.colCategoryName.DataPropertyName = "CategoryName"
        Me.colCategoryName.HeaderText = "Nama Kategori"
        Me.colCategoryName.Name = "colCategoryName"
        Me.colCategoryName.ReadOnly = True
        '
        ' colCategoryId
        '
        Me.colCategoryId.HeaderText = "ID"
        Me.colCategoryId.Name = "colCategoryId"
        Me.colCategoryId.ReadOnly = True
        Me.colCategoryId.Visible = False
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
        ' CtlCategories
        '
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiTheme.AppBackground
        Me.Controls.Add(Me.lblState)
        Me.Controls.Add(Me.dgvCategories)
        Me.Controls.Add(Me.pnlToolbar)
        Me.Controls.Add(Me.pnlHeader)
        Me.Name = "CtlCategories"
        Me.Size = New Size(900, 600)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlToolbar.ResumeLayout(False)
        CType(Me.dgvCategories, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub
End Class