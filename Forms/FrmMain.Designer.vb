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
    Friend WithEvents pnlTop As Panel
    Friend WithEvents statusStrip As StatusStrip
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents lblUserInfo As Label
    Friend WithEvents lblBrand As Label
    Friend WithEvents lblBrandSub As Label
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
    Friend lblStatusRole As ToolStripStatusLabel
    Friend lblStatusDb As ToolStripStatusLabel

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private Function CreateNavButton(controlName As String, text As String) As Button
        Dim button As New Button()
        button.Name = controlName
        button.Text = text
        button.Size = New Size(210, 42)
        button.Margin = New Padding(0, 0, 0, 6)
        button.FlatStyle = FlatStyle.Flat
        button.FlatAppearance.BorderSize = 0
        button.FlatAppearance.MouseOverBackColor = UiTheme.SidebarHover
        button.BackColor = UiTheme.Sidebar
        button.ForeColor = UiTheme.SidebarText
        button.Font = UiTheme.FontBody
        button.TextAlign = ContentAlignment.MiddleLeft
        button.Padding = New Padding(10, 0, 0, 0)
        button.Cursor = Cursors.Hand
        Return button
    End Function

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlContent = New Panel()
        Me.pnlSidebar = New Panel()
        Me.pnlTop = New Panel()
        Me.statusStrip = New StatusStrip()
        Me.lblPageTitle = New Label()
        Me.lblUserInfo = New Label()
        Me.lblBrand = New Label()
        Me.lblBrandSub = New Label()
        Me.flpNav = New FlowLayoutPanel()
        Me.pnlSidebarFooter = New Panel()
        Me.lblSidebarUser = New Label()
        Me.btnLogout = New Button()
        Me.lblStatusRole = New ToolStripStatusLabel()
        Me.lblStatusDb = New ToolStripStatusLabel()
        Me.btnNavDashboard = CreateNavButton("btnNavDashboard", "Dashboard")
        Me.btnNavBuku = CreateNavButton("btnNavBuku", "Buku")
        Me.btnNavEbook = CreateNavButton("btnNavEbook", "Ebook")
        Me.btnNavKategori = CreateNavButton("btnNavKategori", "Kategori")
        Me.btnNavPelanggan = CreateNavButton("btnNavPelanggan", "Pelanggan")
        Me.btnNavTransaksi = CreateNavButton("btnNavTransaksi", "Transaksi")
        Me.btnNavRiwayat = CreateNavButton("btnNavRiwayat", "Riwayat Transaksi")
        Me.btnNavLaporan = CreateNavButton("btnNavLaporan", "Laporan")
        Me.btnNavPengaturan = CreateNavButton("btnNavPengaturan", "Pengaturan")
        Me.pnlSidebar.SuspendLayout()
        Me.pnlTop.SuspendLayout()
        Me.pnlSidebarFooter.SuspendLayout()
        Me.statusStrip.SuspendLayout()
        Me.SuspendLayout()
        '
        ' pnlContent
        '
        Me.pnlContent.BackColor = UiTheme.AppBackground
        Me.pnlContent.Dock = DockStyle.Fill
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Padding = New Padding(24)
        Me.pnlContent.Size = New Size(960, 674)
        '
        ' pnlSidebar
        '
        Me.pnlSidebar.BackColor = UiTheme.Sidebar
        Me.pnlSidebar.Dock = DockStyle.Left
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New Size(240, 736)
        '
        ' lblBrand
        '
        Me.lblBrand.Dock = DockStyle.Top
        Me.lblBrand.Font = UiTheme.FontH2
        Me.lblBrand.ForeColor = Color.White
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Padding = New Padding(18, 0, 0, 0)
        Me.lblBrand.Size = New Size(240, 60)
        Me.lblBrand.Text = "SMARTBOOK HUB"
        Me.lblBrand.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblBrandSub
        '
        Me.lblBrandSub.Dock = DockStyle.Top
        Me.lblBrandSub.Font = UiTheme.FontSmall
        Me.lblBrandSub.ForeColor = UiTheme.SidebarText
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.Padding = New Padding(18, 0, 0, 0)
        Me.lblBrandSub.Size = New Size(240, 24)
        Me.lblBrandSub.Text = "Portal Buku dan Ebook"
        Me.lblBrandSub.TextAlign = ContentAlignment.MiddleLeft
        '
        ' flpNav
        '
        Me.flpNav.AutoScroll = False
        Me.flpNav.BackColor = UiTheme.Sidebar
        Me.flpNav.Dock = DockStyle.Fill
        Me.flpNav.FlowDirection = FlowDirection.TopDown
        Me.flpNav.Name = "flpNav"
        Me.flpNav.Padding = New Padding(12)
        Me.flpNav.Size = New Size(240, 560)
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
        Me.pnlTop.Size = New Size(960, 64)
        '
        ' lblPageTitle
        '
        Me.lblPageTitle.Dock = DockStyle.Left
        Me.lblPageTitle.Font = UiTheme.FontH2
        Me.lblPageTitle.ForeColor = UiTheme.PrimaryText
        Me.lblPageTitle.Name = "lblPageTitle"
        Me.lblPageTitle.Padding = New Padding(24, 0, 0, 0)
        Me.lblPageTitle.Size = New Size(520, 64)
        Me.lblPageTitle.Text = "Dashboard"
        Me.lblPageTitle.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblUserInfo
        '
        Me.lblUserInfo.Dock = DockStyle.Right
        Me.lblUserInfo.Font = UiTheme.FontBody
        Me.lblUserInfo.ForeColor = UiTheme.SecondaryText
        Me.lblUserInfo.Name = "lblUserInfo"
        Me.lblUserInfo.Padding = New Padding(0, 0, 24, 0)
        Me.lblUserInfo.Size = New Size(360, 64)
        Me.lblUserInfo.Text = ""
        Me.lblUserInfo.TextAlign = ContentAlignment.MiddleRight
        '
        ' statusStrip
        '
        Me.statusStrip.BackColor = UiTheme.Surface
        Me.statusStrip.Dock = DockStyle.Bottom
        Me.statusStrip.Name = "statusStrip"
        Me.statusStrip.Size = New Size(1200, 24)
        Me.statusStrip.Items.Add(Me.lblStatusRole)
        Me.statusStrip.Items.Add(Me.lblStatusDb)
        '
        ' lblStatusRole
        '
        Me.lblStatusRole.Name = "lblStatusRole"
        Me.lblStatusRole.Spring = True
        Me.lblStatusRole.Text = "Peran: -"
        Me.lblStatusRole.TextAlign = ContentAlignment.MiddleLeft
        '
        ' lblStatusDb
        '
        Me.lblStatusDb.Name = "lblStatusDb"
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
        '
        ' pnlTop children
        '
        Me.pnlTop.Controls.Add(Me.lblPageTitle)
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
        Me.pnlSidebar.Controls.Add(Me.lblBrandSub)
        Me.pnlSidebar.Controls.Add(Me.lblBrand)
        Me.pnlSidebar.Controls.Add(Me.pnlSidebarFooter)
        '
        ' FrmMain
        '
        Me.AutoScaleMode = AutoScaleMode.Font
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
        Me.pnlTop.ResumeLayout(False)
        Me.pnlSidebarFooter.ResumeLayout(False)
        Me.statusStrip.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub
End Class
