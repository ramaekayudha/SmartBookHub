Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class FrmMain
    Inherits Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlContent As Panel
    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents pnlBrand As Panel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents pnlTop As Panel
    Friend WithEvents statusStrip As StatusStrip
    Friend WithEvents pnlTopTitle As Panel
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblPageDescription As Label
    Friend WithEvents pnlAboutHost As Panel
    Friend WithEvents btnAbout As Button
    Friend WithEvents lblUserInfo As Label
    Friend WithEvents lblBrand As Label
    Friend WithEvents lblBrandSub As Label
    Friend WithEvents lblCategory As Label
    Friend WithEvents flpNav As FlowLayoutPanel
    Friend WithEvents pnlSidebarFooter As Panel
    Friend WithEvents lblSidebarUser As Label
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnNavDashboard As Button
    Friend WithEvents btnNavBuku As Button
    Friend WithEvents btnNavEbook As Button
    Friend WithEvents btnNavKategori As Button
    Friend WithEvents btnNavPelanggan As Button
    Friend WithEvents btnNavTransaksi As Button
    Friend WithEvents btnNavRiwayat As Button
    Friend WithEvents btnNavLaporan As Button
    Friend WithEvents btnNavPengaturan As Button
    Friend WithEvents btnNavUsers As Button
    Friend lblStatusRole As ToolStripStatusLabel
    Friend lblStatusDb As ToolStripStatusLabel

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private Function CreateNavButton(controlName As String, text As String, iconKey As String) As Button
        Dim button As New Button()
        button.Name = controlName
        button.Text = text
        button.Size = New Size(210, 38)
        button.Margin = New Padding(0, 0, 0, 4)
        button.FlatStyle = FlatStyle.Flat
        button.FlatAppearance.BorderSize = 0
        button.FlatAppearance.MouseOverBackColor = UiTheme.SidebarHover
        button.BackColor = UiTheme.Sidebar
        button.ForeColor = UiTheme.SidebarText
        button.Font = UiTheme.FontBody
        button.TextAlign = ContentAlignment.MiddleLeft
        button.Image = Branding.CreateNavIcon(iconKey, UiTheme.SidebarText)
        button.ImageAlign = ContentAlignment.MiddleLeft
        button.TextImageRelation = TextImageRelation.ImageBeforeText
        button.Padding = New Padding(10, 0, 0, 0)
        button.Cursor = Cursors.Hand
        Return button
    End Function

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlContent = New Panel()
        Me.pnlSidebar = New Panel()
        Me.pnlBrand = New Panel()
        Me.picLogo = New PictureBox()
        Me.pnlTop = New Panel()
        Me.pnlTopTitle = New Panel()
        Me.statusStrip = New StatusStrip()
        Me.lblPageTitle = New Label()
        Me.lblPageDescription = New Label()
        Me.pnlAboutHost = New Panel()
        Me.btnAbout = New Button()
        Me.lblUserInfo = New Label()
        Me.lblBrand = New Label()
        Me.lblBrandSub = New Label()
        Me.lblCategory = New Label()
        Me.flpNav = New FlowLayoutPanel()
        Me.pnlSidebarFooter = New Panel()
        Me.lblSidebarUser = New Label()
        Me.btnLogout = New Button()
        Me.lblStatusRole = New ToolStripStatusLabel()
        Me.lblStatusDb = New ToolStripStatusLabel()
        Me.btnNavDashboard = CreateNavButton("btnNavDashboard", "Dashboard", "dashboard")
        Me.btnNavBuku = CreateNavButton("btnNavBuku", "Buku", "buku")
        Me.btnNavEbook = CreateNavButton("btnNavEbook", "Ebook", "ebook")
        Me.btnNavKategori = CreateNavButton("btnNavKategori", "Kategori", "kategori")
        Me.btnNavPelanggan = CreateNavButton("btnNavPelanggan", "Pelanggan", "pelanggan")
        Me.btnNavTransaksi = CreateNavButton("btnNavTransaksi", "Transaksi", "transaksi")
        Me.btnNavRiwayat = CreateNavButton("btnNavRiwayat", "Riwayat Transaksi", "riwayat")
        Me.btnNavLaporan = CreateNavButton("btnNavLaporan", "Laporan", "laporan")
        Me.btnNavPengaturan = CreateNavButton("btnNavPengaturan", "Pengaturan", "pengaturan")
        Me.btnNavUsers = CreateNavButton("btnNavUsers", "Manajemen Pengguna", "pengaturan")
        Me.pnlSidebar.SuspendLayout()
        Me.pnlBrand.SuspendLayout()
        Me.pnlTop.SuspendLayout()
        Me.pnlTopTitle.SuspendLayout()
        Me.pnlAboutHost.SuspendLayout()
        Me.pnlSidebarFooter.SuspendLayout()
        Me.statusStrip.SuspendLayout()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' pnlContent
        '
        Me.pnlContent.BackColor = UiTheme.AppBackground
        Me.pnlContent.Dock = DockStyle.Fill
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Padding = New Padding(24)
        Me.pnlContent.Size = New Size(960, 664)
        '
        ' pnlSidebar
        '
        Me.pnlSidebar.BackColor = UiTheme.Sidebar
        Me.pnlSidebar.Dock = DockStyle.Left
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New Size(240, 736)
        '
        ' pnlBrand
        '
        Me.pnlBrand.BackColor = UiTheme.Sidebar
        Me.pnlBrand.Controls.Add(Me.picLogo)
        Me.pnlBrand.Controls.Add(Me.lblBrand)
        Me.pnlBrand.Controls.Add(Me.lblBrandSub)
        Me.pnlBrand.Dock = DockStyle.Top
        Me.pnlBrand.Name = "pnlBrand"
        Me.pnlBrand.Size = New Size(240, 68)
        '
        ' picLogo
        '
        Me.picLogo.BackColor = Color.Transparent
        Me.picLogo.Location = New Point(16, 14)
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Size = New Size(40, 40)
        Me.picLogo.SizeMode = PictureBoxSizeMode.Zoom
        Me.picLogo.TabStop = False
        '
        ' lblBrand
        '
        Me.lblBrand.AutoSize = False
        Me.lblBrand.Font = UiTheme.FontBrand
        Me.lblBrand.ForeColor = Color.White
        Me.lblBrand.Location = New Point(66, 8)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New Size(166, 28)
        Me.lblBrand.Text = "SMARTBOOK HUB"
        Me.lblBrand.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblBrandSub
        '
        Me.lblBrandSub.Font = UiTheme.FontBrandSubtitle
        Me.lblBrandSub.ForeColor = UiTheme.SidebarText
        Me.lblBrandSub.Location = New Point(68, 38)
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.Size = New Size(160, 18)
        Me.lblBrandSub.Text = "Portal Buku & Ebook"
        Me.lblBrandSub.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblCategory
        '
        Me.lblCategory.Dock = DockStyle.Top
        Me.lblCategory.Font = UiTheme.FontCategory
        Me.lblCategory.ForeColor = Color.FromArgb(148, 163, 184)
        Me.lblCategory.Name = "lblCategory"
        Me.lblCategory.Padding = New Padding(18, 0, 0, 0)
        Me.lblCategory.Size = New Size(240, 24)
        Me.lblCategory.Text = "KATEGORI: E-BUSINESS"
        Me.lblCategory.TextAlign = ContentAlignment.MiddleLeft
        '
        ' flpNav
        '
        Me.flpNav.AutoScroll = True
        Me.flpNav.BackColor = UiTheme.Sidebar
        Me.flpNav.Dock = DockStyle.Fill
        Me.flpNav.FlowDirection = FlowDirection.TopDown
        Me.flpNav.Name = "flpNav"
        Me.flpNav.Padding = New Padding(12, 8, 12, 12)
        Me.flpNav.Size = New Size(240, 552)
        Me.flpNav.WrapContents = False
        '
        ' pnlSidebarFooter
        '
        Me.pnlSidebarFooter.BackColor = UiTheme.Sidebar
        Me.pnlSidebarFooter.Dock = DockStyle.Bottom
        Me.pnlSidebarFooter.Name = "pnlSidebarFooter"
        Me.pnlSidebarFooter.Size = New Size(240, 92)
        '
        ' lblSidebarUser
        '
        Me.lblSidebarUser.Dock = DockStyle.Top
        Me.lblSidebarUser.Font = UiTheme.FontSmall
        Me.lblSidebarUser.ForeColor = UiTheme.SidebarText
        Me.lblSidebarUser.Name = "lblSidebarUser"
        Me.lblSidebarUser.Padding = New Padding(18, 0, 0, 0)
        Me.lblSidebarUser.Size = New Size(240, 44)
        Me.lblSidebarUser.Text = "-"
        Me.lblSidebarUser.TextAlign = ContentAlignment.MiddleLeft
        '
        ' btnLogout
        '
        Me.btnLogout.Dock = DockStyle.Bottom
        Me.btnLogout.FlatStyle = FlatStyle.Flat
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatAppearance.MouseOverBackColor = UiTheme.SidebarHover
        Me.btnLogout.BackColor = UiTheme.Sidebar
        Me.btnLogout.Cursor = Cursors.Hand
        Me.btnLogout.ForeColor = Color.FromArgb(255, 179, 179)
        Me.btnLogout.Font = UiTheme.FontBody
        Me.btnLogout.Image = Branding.CreateNavIcon("keluar", Color.FromArgb(255, 179, 179))
        Me.btnLogout.ImageAlign = ContentAlignment.MiddleLeft
        Me.btnLogout.TextImageRelation = TextImageRelation.ImageBeforeText
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Padding = New Padding(18, 0, 0, 0)
        Me.btnLogout.Size = New Size(240, 38)
        Me.btnLogout.Text = "Keluar"
        Me.btnLogout.TextAlign = ContentAlignment.MiddleLeft
        '
        ' pnlTop
        '
        Me.pnlTop.BackColor = UiTheme.Surface
        Me.pnlTop.Dock = DockStyle.Top
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Size = New Size(960, 72)
        '
        ' pnlTopTitle
        '
        Me.pnlTopTitle.Controls.Add(Me.lblPageDescription)
        Me.pnlTopTitle.Controls.Add(Me.lblPageTitle)
        Me.pnlTopTitle.Dock = DockStyle.Fill
        Me.pnlTopTitle.Name = "pnlTopTitle"
        Me.pnlTopTitle.Size = New Size(544, 72)
        '
        ' lblPageTitle
        '
        Me.lblPageTitle.Dock = DockStyle.Top
        Me.lblPageTitle.Font = UiTheme.FontH2
        Me.lblPageTitle.ForeColor = UiTheme.PrimaryText
        Me.lblPageTitle.Name = "lblPageTitle"
        Me.lblPageTitle.Padding = New Padding(24, 8, 0, 0)
        Me.lblPageTitle.Size = New Size(544, 38)
        Me.lblPageTitle.Text = "Dashboard"
        Me.lblPageTitle.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblPageDescription
        '
        Me.lblPageDescription.Dock = DockStyle.Top
        Me.lblPageDescription.Font = UiTheme.FontSmall
        Me.lblPageDescription.ForeColor = UiTheme.SecondaryText
        Me.lblPageDescription.Name = "lblPageDescription"
        Me.lblPageDescription.Padding = New Padding(26, 0, 0, 4)
        Me.lblPageDescription.Size = New Size(544, 22)
        Me.lblPageDescription.Text = ""
        Me.lblPageDescription.TextAlign = ContentAlignment.TopLeft
        '
        ' pnlAboutHost
        '
        Me.pnlAboutHost.Controls.Add(Me.btnAbout)
        Me.pnlAboutHost.Dock = DockStyle.Right
        Me.pnlAboutHost.Name = "pnlAboutHost"
        Me.pnlAboutHost.Size = New Size(116, 72)
        '
        ' btnAbout
        '
        Me.btnAbout.Location = New Point(8, 19)
        Me.btnAbout.Name = "btnAbout"
        Me.btnAbout.Size = New Size(100, 32)
        Me.btnAbout.Text = "Tentang"
        '
        ' lblUserInfo
        '
        Me.lblUserInfo.Dock = DockStyle.Right
        Me.lblUserInfo.Font = UiTheme.FontBody
        Me.lblUserInfo.ForeColor = UiTheme.SecondaryText
        Me.lblUserInfo.Name = "lblUserInfo"
        Me.lblUserInfo.Padding = New Padding(0, 0, 16, 0)
        Me.lblUserInfo.Size = New Size(300, 72)
        Me.lblUserInfo.Text = ""
        Me.lblUserInfo.TextAlign = ContentAlignment.MiddleRight
        '
        ' statusStrip
        '
        Me.statusStrip.BackColor = UiTheme.Surface
        Me.statusStrip.Dock = DockStyle.Bottom
        Me.statusStrip.Font = UiTheme.FontBody
        Me.statusStrip.Name = "statusStrip"
        Me.statusStrip.Size = New Size(1200, 24)
        Me.statusStrip.Items.Add(Me.lblStatusRole)
        Me.statusStrip.Items.Add(Me.lblStatusDb)
        '
        ' lblStatusRole
        '
        Me.lblStatusRole.Name = "lblStatusRole"
        Me.lblStatusRole.Font = UiTheme.FontSmall
        Me.lblStatusRole.Spring = True
        Me.lblStatusRole.Text = "Peran: -"
        Me.lblStatusRole.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblStatusDb
        '
        Me.lblStatusDb.Name = "lblStatusDb"
        Me.lblStatusDb.Font = UiTheme.FontSmall
        Me.lblStatusDb.Text = "Database: -"
        Me.lblStatusDb.TextAlign = ContentAlignment.MiddleRight
        '
        ' add navigation buttons to flpNav (order matters)
        '
        Me.flpNav.Controls.Add(Me.btnNavDashboard)
        Me.flpNav.Controls.Add(Me.btnNavBuku)
        Me.flpNav.Controls.Add(Me.btnNavEbook)
        Me.flpNav.Controls.Add(Me.btnNavKategori)
        Me.flpNav.Controls.Add(Me.btnNavPelanggan)
        Me.flpNav.Controls.Add(Me.btnNavTransaksi)
        Me.flpNav.Controls.Add(Me.btnNavRiwayat)
        Me.flpNav.Controls.Add(Me.btnNavLaporan)
        Me.flpNav.Controls.Add(Me.btnNavPengaturan)
        Me.flpNav.Controls.Add(Me.btnNavUsers)
        '
        ' pnlTop children
        '
        Me.pnlTop.Controls.Add(Me.pnlTopTitle)
        Me.pnlTop.Controls.Add(Me.pnlAboutHost)
        Me.pnlTop.Controls.Add(Me.lblUserInfo)
        '
        ' pnlSidebarFooter children
        '
        Me.pnlSidebarFooter.Controls.Add(Me.lblSidebarUser)
        Me.pnlSidebarFooter.Controls.Add(Me.btnLogout)
        '
        ' pnlSidebar children
        '
        Me.pnlSidebar.Controls.Add(Me.flpNav)
        Me.pnlSidebar.Controls.Add(Me.lblCategory)
        Me.pnlSidebar.Controls.Add(Me.pnlBrand)
        Me.pnlSidebar.Controls.Add(Me.pnlSidebarFooter)
        '
        ' FrmMain
        '
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.BackColor = UiTheme.AppBackground
        Me.ClientSize = New Size(1200, 760)
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlSidebar)
        Me.Controls.Add(Me.pnlTop)
        Me.Controls.Add(Me.statusStrip)
        Me.Font = UiTheme.FontBody
        Me.MinimumSize = New Size(1024, 640)
        Me.Name = "FrmMain"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "SMARTBOOK HUB"
        Me.pnlSidebar.ResumeLayout(False)
        Me.pnlBrand.ResumeLayout(False)
        Me.pnlTop.ResumeLayout(False)
        Me.pnlTopTitle.ResumeLayout(False)
        Me.pnlAboutHost.ResumeLayout(False)
        Me.pnlSidebarFooter.ResumeLayout(False)
        Me.statusStrip.ResumeLayout(False)
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub
End Class
