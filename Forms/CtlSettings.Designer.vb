Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class CtlSettings
    Inherits UserControl

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblHeading As Label
    Friend WithEvents lblDescription As Label
    Friend WithEvents btnRefresh As Button
    Friend WithEvents pnlRoot As Panel
    Friend WithEvents tlpBody As TableLayoutPanel
    Friend WithEvents cardApp As Panel
    Friend WithEvents lblCardAppTitle As Label
    Friend WithEvents pnlCardAppContent As Panel
    Friend WithEvents picBrand As PictureBox
    Friend WithEvents tlpAppInfo As TableLayoutPanel
    Friend WithEvents lblAppName As Label
    Friend WithEvents lblAppSubtitle As Label
    Friend WithEvents lblAppCategory As Label
    Friend WithEvents lblAppPlatform As Label
    Friend WithEvents lblAppVersionCaption As Label
    Friend WithEvents lblAppVersionValue As Label
    Friend WithEvents lblAppTeamCaption As Label
    Friend WithEvents lblAppTeamValue As Label
    Friend WithEvents cardStatus As Panel
    Friend WithEvents lblCardStatusTitle As Label
    Friend WithEvents pnlCardStatusContent As Panel
    Friend WithEvents tlpStatus As TableLayoutPanel
    Friend WithEvents lblDbCaption As Label
    Friend WithEvents lblDbValue As Label
    Friend WithEvents lblStorageCaption As Label
    Friend WithEvents lblStorageValue As Label
    Friend WithEvents lblSessionCaption As Label
    Friend WithEvents lblSessionValue As Label
    Friend WithEvents lblRoleCaption As Label
    Friend WithEvents lblRoleValue As Label
    Friend WithEvents cardDisplay As Panel
    Friend WithEvents lblCardDisplayTitle As Label
    Friend WithEvents pnlCardDisplayContent As Panel
    Friend WithEvents tlpDisplay As TableLayoutPanel
    Friend WithEvents lblThemeCaption As Label
    Friend WithEvents lblThemeValue As Label
    Friend WithEvents lblTypographyCaption As Label
    Friend WithEvents lblTypographyValue As Label
    Friend WithEvents lblIdentityCaption As Label
    Friend WithEvents lblIdentityValue As Label
    Friend WithEvents lblWindowCaption As Label
    Friend WithEvents lblWindowValue As Label
    Friend WithEvents lblDpiCaption As Label
    Friend WithEvents lblDpiValue As Label

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            If Me.picBrand IsNot Nothing AndAlso Me.picBrand.Image IsNot Nothing Then
                Me.picBrand.Image.Dispose()
            End If
            If components IsNot Nothing Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlHeader = New Panel()
        Me.lblHeading = New Label()
        Me.lblDescription = New Label()
        Me.btnRefresh = New Button()
        Me.pnlRoot = New Panel()
        Me.tlpBody = New TableLayoutPanel()
        Me.cardApp = New Panel()
        Me.lblCardAppTitle = New Label()
        Me.pnlCardAppContent = New Panel()
        Me.picBrand = New PictureBox()
        Me.tlpAppInfo = New TableLayoutPanel()
        Me.lblAppName = New Label()
        Me.lblAppSubtitle = New Label()
        Me.lblAppCategory = New Label()
        Me.lblAppPlatform = New Label()
        Me.lblAppVersionCaption = New Label()
        Me.lblAppVersionValue = New Label()
        Me.lblAppTeamCaption = New Label()
        Me.lblAppTeamValue = New Label()
        Me.cardStatus = New Panel()
        Me.lblCardStatusTitle = New Label()
        Me.pnlCardStatusContent = New Panel()
        Me.tlpStatus = New TableLayoutPanel()
        Me.lblDbCaption = New Label()
        Me.lblDbValue = New Label()
        Me.lblStorageCaption = New Label()
        Me.lblStorageValue = New Label()
        Me.lblSessionCaption = New Label()
        Me.lblSessionValue = New Label()
        Me.lblRoleCaption = New Label()
        Me.lblRoleValue = New Label()
        Me.cardDisplay = New Panel()
        Me.lblCardDisplayTitle = New Label()
        Me.pnlCardDisplayContent = New Panel()
        Me.tlpDisplay = New TableLayoutPanel()
        Me.lblThemeCaption = New Label()
        Me.lblThemeValue = New Label()
        Me.lblTypographyCaption = New Label()
        Me.lblTypographyValue = New Label()
        Me.lblIdentityCaption = New Label()
        Me.lblIdentityValue = New Label()
        Me.lblWindowCaption = New Label()
        Me.lblWindowValue = New Label()
        Me.lblDpiCaption = New Label()
        Me.lblDpiValue = New Label()
        Me.pnlHeader.SuspendLayout()
        Me.pnlRoot.SuspendLayout()
        Me.tlpBody.SuspendLayout()
        Me.cardApp.SuspendLayout()
        Me.pnlCardAppContent.SuspendLayout()
        CType(Me.picBrand, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tlpAppInfo.SuspendLayout()
        Me.cardStatus.SuspendLayout()
        Me.pnlCardStatusContent.SuspendLayout()
        Me.tlpStatus.SuspendLayout()
        Me.cardDisplay.SuspendLayout()
        Me.pnlCardDisplayContent.SuspendLayout()
        Me.tlpDisplay.SuspendLayout()
        Me.SuspendLayout()
        '
        ' pnlHeader
        '
        Me.pnlHeader.BackColor = UiTheme.AppBackground
        Me.pnlHeader.Controls.Add(Me.lblHeading)
        Me.pnlHeader.Controls.Add(Me.lblDescription)
        Me.pnlHeader.Controls.Add(Me.btnRefresh)
        Me.pnlHeader.Dock = DockStyle.Top
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New Size(900, 84)
        '
        ' lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.Font = UiTheme.FontTitle
        Me.lblHeading.ForeColor = UiTheme.PrimaryText
        Me.lblHeading.Location = New Point(0, 0)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New Size(200, 37)
        Me.lblHeading.Text = "Pengaturan"
        '
        ' lblDescription
        '
        Me.lblDescription.AutoSize = True
        Me.lblDescription.Font = UiTheme.FontBody
        Me.lblDescription.ForeColor = UiTheme.SecondaryText
        Me.lblDescription.Location = New Point(2, 44)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New Size(560, 17)
        Me.lblDescription.Text = "Informasi aplikasi, status sistem, dan identitas visual SMARTBOOK HUB."
        '
        ' btnRefresh
        '
        Me.btnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnRefresh.Location = New Point(746, 12)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New Size(140, 32)
        Me.btnRefresh.TabIndex = 0
        Me.btnRefresh.Text = "Muat Ulang Status"
        '
        ' pnlRoot
        '
        Me.pnlRoot.AutoScroll = True
        Me.pnlRoot.BackColor = UiTheme.AppBackground
        Me.pnlRoot.Controls.Add(Me.tlpBody)
        Me.pnlRoot.Controls.Add(Me.pnlHeader)
        Me.pnlRoot.Dock = DockStyle.Fill
        Me.pnlRoot.Name = "pnlRoot"
        Me.pnlRoot.Size = New Size(900, 600)
        '
        ' tlpBody
        '
        Me.tlpBody.AutoSize = True
        Me.tlpBody.ColumnCount = 1
        Me.tlpBody.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        Me.tlpBody.Controls.Add(Me.cardApp, 0, 0)
        Me.tlpBody.Controls.Add(Me.cardStatus, 0, 1)
        Me.tlpBody.Controls.Add(Me.cardDisplay, 0, 2)
        Me.tlpBody.Dock = DockStyle.Top
        Me.tlpBody.Name = "tlpBody"
        Me.tlpBody.RowCount = 3
        Me.tlpBody.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpBody.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpBody.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpBody.Size = New Size(900, 500)
        '
        ' cardApp
        '
        Me.cardApp.AutoSize = True
        Me.cardApp.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Me.cardApp.BackColor = UiTheme.Surface
        Me.cardApp.Controls.Add(Me.pnlCardAppContent)
        Me.cardApp.Controls.Add(Me.lblCardAppTitle)
        Me.cardApp.Dock = DockStyle.Fill
        Me.cardApp.Margin = New Padding(0, 0, 0, 12)
        Me.cardApp.Name = "cardApp"
        Me.cardApp.Padding = New Padding(0, 44, 0, 0)
        Me.cardApp.Size = New Size(900, 180)
        '
        ' lblCardAppTitle
        '
        Me.lblCardAppTitle.AutoSize = True
        Me.lblCardAppTitle.Font = UiTheme.FontH2
        Me.lblCardAppTitle.ForeColor = UiTheme.PrimaryText
        Me.lblCardAppTitle.Location = New Point(16, 14)
        Me.lblCardAppTitle.Name = "lblCardAppTitle"
        Me.lblCardAppTitle.Size = New Size(160, 21)
        Me.lblCardAppTitle.Text = "Informasi Aplikasi"
        '
        ' pnlCardAppContent
        '
        Me.pnlCardAppContent.AutoSize = True
        Me.pnlCardAppContent.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Me.pnlCardAppContent.BackColor = UiTheme.Surface
        Me.pnlCardAppContent.Controls.Add(Me.tlpAppInfo)
        Me.pnlCardAppContent.Controls.Add(Me.picBrand)
        Me.pnlCardAppContent.Dock = DockStyle.Top
        Me.pnlCardAppContent.Location = New Point(0, 44)
        Me.pnlCardAppContent.Name = "pnlCardAppContent"
        Me.pnlCardAppContent.Size = New Size(900, 136)
        '
        ' picBrand
        '
        Me.picBrand.BackColor = UiTheme.Surface
        Me.picBrand.Location = New Point(16, 8)
        Me.picBrand.Name = "picBrand"
        Me.picBrand.Size = New Size(64, 64)
        Me.picBrand.SizeMode = PictureBoxSizeMode.Zoom
        Me.picBrand.TabStop = False
        '
        ' tlpAppInfo
        '
        Me.tlpAppInfo.AutoSize = True
        Me.tlpAppInfo.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Me.tlpAppInfo.ColumnCount = 1
        Me.tlpAppInfo.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        Me.tlpAppInfo.Controls.Add(Me.lblAppName, 0, 0)
        Me.tlpAppInfo.Controls.Add(Me.lblAppSubtitle, 0, 1)
        Me.tlpAppInfo.Controls.Add(Me.lblAppCategory, 0, 2)
        Me.tlpAppInfo.Controls.Add(Me.lblAppPlatform, 0, 3)
        Me.tlpAppInfo.Controls.Add(Me.lblAppVersionCaption, 0, 4)
        Me.tlpAppInfo.Controls.Add(Me.lblAppVersionValue, 0, 5)
        Me.tlpAppInfo.Controls.Add(Me.lblAppTeamCaption, 0, 6)
        Me.tlpAppInfo.Controls.Add(Me.lblAppTeamValue, 0, 7)
        Me.tlpAppInfo.Location = New Point(96, 8)
        Me.tlpAppInfo.Margin = New Padding(0)
        Me.tlpAppInfo.Name = "tlpAppInfo"
        Me.tlpAppInfo.RowCount = 8
        Me.tlpAppInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpAppInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpAppInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpAppInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpAppInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpAppInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpAppInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpAppInfo.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpAppInfo.Size = New Size(400, 120)
        '
        ' lblAppName
        '
        Me.lblAppName.AutoSize = True
        Me.lblAppName.Font = UiTheme.FontH2
        Me.lblAppName.ForeColor = UiTheme.PrimaryText
        Me.lblAppName.Margin = New Padding(0, 0, 0, 2)
        Me.lblAppName.Name = "lblAppName"
        Me.lblAppName.Size = New Size(140, 21)
        Me.lblAppName.Text = "SMARTBOOK HUB"
        '
        ' lblAppSubtitle
        '
        Me.lblAppSubtitle.AutoSize = True
        Me.lblAppSubtitle.Font = UiTheme.FontBody
        Me.lblAppSubtitle.ForeColor = UiTheme.SecondaryText
        Me.lblAppSubtitle.Name = "lblAppSubtitle"
        Me.lblAppSubtitle.Size = New Size(430, 17)
        Me.lblAppSubtitle.Text = "Portal Manajemen dan Penjualan Buku & Ebook Berbasis Desktop (Windows Forms)"
        '
        ' lblAppCategory
        '
        Me.lblAppCategory.AutoSize = True
        Me.lblAppCategory.Font = UiTheme.FontBody
        Me.lblAppCategory.ForeColor = UiTheme.SecondaryText
        Me.lblAppCategory.Name = "lblAppCategory"
        Me.lblAppCategory.Size = New Size(120, 17)
        Me.lblAppCategory.Text = "Kategori: E-Business"
        '
        ' lblAppPlatform
        '
        Me.lblAppPlatform.AutoSize = True
        Me.lblAppPlatform.Font = UiTheme.FontBody
        Me.lblAppPlatform.ForeColor = UiTheme.SecondaryText
        Me.lblAppPlatform.Name = "lblAppPlatform"
        Me.lblAppPlatform.Size = New Size(220, 17)
        Me.lblAppPlatform.Text = "VB.NET · Windows Forms · .NET Framework 4.8"
        '
        ' lblAppVersionCaption
        '
        Me.lblAppVersionCaption.AutoSize = True
        Me.lblAppVersionCaption.Font = UiTheme.FontLabel
        Me.lblAppVersionCaption.ForeColor = UiTheme.PrimaryText
        Me.lblAppVersionCaption.Margin = New Padding(0, 8, 0, 0)
        Me.lblAppVersionCaption.Name = "lblAppVersionCaption"
        Me.lblAppVersionCaption.Size = New Size(100, 18)
        Me.lblAppVersionCaption.Text = "Versi Aplikasi"
        '
        ' lblAppVersionValue
        '
        Me.lblAppVersionValue.AutoSize = True
        Me.lblAppVersionValue.Font = UiTheme.FontBody
        Me.lblAppVersionValue.ForeColor = UiTheme.SecondaryText
        Me.lblAppVersionValue.Name = "lblAppVersionValue"
        Me.lblAppVersionValue.Size = New Size(60, 17)
        Me.lblAppVersionValue.Text = "-"
        '
        ' lblAppTeamCaption
        '
        Me.lblAppTeamCaption.AutoSize = True
        Me.lblAppTeamCaption.Font = UiTheme.FontLabel
        Me.lblAppTeamCaption.ForeColor = UiTheme.PrimaryText
        Me.lblAppTeamCaption.Margin = New Padding(0, 8, 0, 0)
        Me.lblAppTeamCaption.Name = "lblAppTeamCaption"
        Me.lblAppTeamCaption.Size = New Size(140, 18)
        Me.lblAppTeamCaption.Text = "Tim Pengembang"
        '
        ' lblAppTeamValue
        '
        Me.lblAppTeamValue.AutoSize = True
        Me.lblAppTeamValue.Font = UiTheme.FontBody
        Me.lblAppTeamValue.ForeColor = UiTheme.SecondaryText
        Me.lblAppTeamValue.Name = "lblAppTeamValue"
        Me.lblAppTeamValue.Size = New Size(320, 34)
        Me.lblAppTeamValue.Text = "Rama Eka Yudha · Aditya Nanda · Febryadi Artha Diansyah"
        '
        ' cardStatus
        '
        Me.cardStatus.AutoSize = True
        Me.cardStatus.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Me.cardStatus.BackColor = UiTheme.Surface
        Me.cardStatus.Controls.Add(Me.pnlCardStatusContent)
        Me.cardStatus.Controls.Add(Me.lblCardStatusTitle)
        Me.cardStatus.Dock = DockStyle.Fill
        Me.cardStatus.Margin = New Padding(0, 0, 0, 12)
        Me.cardStatus.Name = "cardStatus"
        Me.cardStatus.Padding = New Padding(0, 44, 0, 0)
        Me.cardStatus.Size = New Size(900, 170)
        '
        ' lblCardStatusTitle
        '
        Me.lblCardStatusTitle.AutoSize = True
        Me.lblCardStatusTitle.Font = UiTheme.FontH2
        Me.lblCardStatusTitle.ForeColor = UiTheme.PrimaryText
        Me.lblCardStatusTitle.Location = New Point(16, 14)
        Me.lblCardStatusTitle.Name = "lblCardStatusTitle"
        Me.lblCardStatusTitle.Size = New Size(130, 21)
        Me.lblCardStatusTitle.Text = "Status Sistem"
        '
        ' pnlCardStatusContent
        '
        Me.pnlCardStatusContent.AutoSize = True
        Me.pnlCardStatusContent.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Me.pnlCardStatusContent.BackColor = UiTheme.Surface
        Me.pnlCardStatusContent.Controls.Add(Me.tlpStatus)
        Me.pnlCardStatusContent.Dock = DockStyle.Top
        Me.pnlCardStatusContent.Location = New Point(0, 44)
        Me.pnlCardStatusContent.Name = "pnlCardStatusContent"
        Me.pnlCardStatusContent.Size = New Size(900, 126)
        '
        ' tlpStatus
        '
        Me.tlpStatus.AutoSize = True
        Me.tlpStatus.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Me.tlpStatus.ColumnCount = 2
        Me.tlpStatus.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 190.0F))
        Me.tlpStatus.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        Me.tlpStatus.Controls.Add(Me.lblDbCaption, 0, 0)
        Me.tlpStatus.Controls.Add(Me.lblDbValue, 1, 0)
        Me.tlpStatus.Controls.Add(Me.lblStorageCaption, 0, 1)
        Me.tlpStatus.Controls.Add(Me.lblStorageValue, 1, 1)
        Me.tlpStatus.Controls.Add(Me.lblSessionCaption, 0, 2)
        Me.tlpStatus.Controls.Add(Me.lblSessionValue, 1, 2)
        Me.tlpStatus.Controls.Add(Me.lblRoleCaption, 0, 3)
        Me.tlpStatus.Controls.Add(Me.lblRoleValue, 1, 3)
        Me.tlpStatus.Location = New Point(16, 8)
        Me.tlpStatus.Margin = New Padding(0)
        Me.tlpStatus.Name = "tlpStatus"
        Me.tlpStatus.RowCount = 4
        Me.tlpStatus.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpStatus.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpStatus.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpStatus.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpStatus.Size = New Size(868, 110)
        '
        ' lblDbCaption
        '
        Me.lblDbCaption.AutoSize = True
        Me.lblDbCaption.Font = UiTheme.FontLabel
        Me.lblDbCaption.ForeColor = UiTheme.PrimaryText
        Me.lblDbCaption.Margin = New Padding(0, 4, 0, 4)
        Me.lblDbCaption.Name = "lblDbCaption"
        Me.lblDbCaption.Size = New Size(130, 18)
        Me.lblDbCaption.Text = "Koneksi Database"
        '
        ' lblDbValue
        '
        Me.lblDbValue.AutoSize = True
        Me.lblDbValue.Font = UiTheme.FontBody
        Me.lblDbValue.ForeColor = UiTheme.SecondaryText
        Me.lblDbValue.Margin = New Padding(0, 4, 0, 4)
        Me.lblDbValue.Name = "lblDbValue"
        Me.lblDbValue.Size = New Size(90, 17)
        Me.lblDbValue.Text = "Memeriksa…"
        '
        ' lblStorageCaption
        '
        Me.lblStorageCaption.AutoSize = True
        Me.lblStorageCaption.Font = UiTheme.FontLabel
        Me.lblStorageCaption.ForeColor = UiTheme.PrimaryText
        Me.lblStorageCaption.Margin = New Padding(0, 4, 0, 4)
        Me.lblStorageCaption.Name = "lblStorageCaption"
        Me.lblStorageCaption.Size = New Size(140, 18)
        Me.lblStorageCaption.Text = "Penyimpanan Aplikasi"
        '
        ' lblStorageValue
        '
        Me.lblStorageValue.AutoSize = True
        Me.lblStorageValue.Font = UiTheme.FontBody
        Me.lblStorageValue.ForeColor = UiTheme.SecondaryText
        Me.lblStorageValue.Margin = New Padding(0, 4, 0, 4)
        Me.lblStorageValue.Name = "lblStorageValue"
        Me.lblStorageValue.Size = New Size(90, 17)
        Me.lblStorageValue.Text = "Memeriksa…"
        '
        ' lblSessionCaption
        '
        Me.lblSessionCaption.AutoSize = True
        Me.lblSessionCaption.Font = UiTheme.FontLabel
        Me.lblSessionCaption.ForeColor = UiTheme.PrimaryText
        Me.lblSessionCaption.Margin = New Padding(0, 4, 0, 4)
        Me.lblSessionCaption.Name = "lblSessionCaption"
        Me.lblSessionCaption.Size = New Size(120, 18)
        Me.lblSessionCaption.Text = "Sesi Pengguna"
        '
        ' lblSessionValue
        '
        Me.lblSessionValue.AutoSize = True
        Me.lblSessionValue.Font = UiTheme.FontBody
        Me.lblSessionValue.ForeColor = UiTheme.SecondaryText
        Me.lblSessionValue.Margin = New Padding(0, 4, 0, 4)
        Me.lblSessionValue.Name = "lblSessionValue"
        Me.lblSessionValue.Size = New Size(90, 17)
        Me.lblSessionValue.Text = "Memeriksa…"
        '
        ' lblRoleCaption
        '
        Me.lblRoleCaption.AutoSize = True
        Me.lblRoleCaption.Font = UiTheme.FontLabel
        Me.lblRoleCaption.ForeColor = UiTheme.PrimaryText
        Me.lblRoleCaption.Margin = New Padding(0, 4, 0, 4)
        Me.lblRoleCaption.Name = "lblRoleCaption"
        Me.lblRoleCaption.Size = New Size(110, 18)
        Me.lblRoleCaption.Text = "Role Pengguna"
        '
        ' lblRoleValue
        '
        Me.lblRoleValue.AutoSize = True
        Me.lblRoleValue.Font = UiTheme.FontBody
        Me.lblRoleValue.ForeColor = UiTheme.SecondaryText
        Me.lblRoleValue.Margin = New Padding(0, 4, 0, 4)
        Me.lblRoleValue.Name = "lblRoleValue"
        Me.lblRoleValue.Size = New Size(90, 17)
        Me.lblRoleValue.Text = "Memeriksa…"
        '
        ' cardDisplay
        '
        Me.cardDisplay.AutoSize = True
        Me.cardDisplay.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Me.cardDisplay.BackColor = UiTheme.Surface
        Me.cardDisplay.Controls.Add(Me.pnlCardDisplayContent)
        Me.cardDisplay.Controls.Add(Me.lblCardDisplayTitle)
        Me.cardDisplay.Dock = DockStyle.Fill
        Me.cardDisplay.Margin = New Padding(0)
        Me.cardDisplay.Name = "cardDisplay"
        Me.cardDisplay.Padding = New Padding(0, 44, 0, 0)
        Me.cardDisplay.Size = New Size(900, 170)
        '
        ' lblCardDisplayTitle
        '
        Me.lblCardDisplayTitle.AutoSize = True
        Me.lblCardDisplayTitle.Font = UiTheme.FontH2
        Me.lblCardDisplayTitle.ForeColor = UiTheme.PrimaryText
        Me.lblCardDisplayTitle.Location = New Point(16, 14)
        Me.lblCardDisplayTitle.Name = "lblCardDisplayTitle"
        Me.lblCardDisplayTitle.Size = New Size(170, 21)
        Me.lblCardDisplayTitle.Text = "Informasi Tampilan"
        '
        ' pnlCardDisplayContent
        '
        Me.pnlCardDisplayContent.AutoSize = True
        Me.pnlCardDisplayContent.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Me.pnlCardDisplayContent.BackColor = UiTheme.Surface
        Me.pnlCardDisplayContent.Controls.Add(Me.tlpDisplay)
        Me.pnlCardDisplayContent.Dock = DockStyle.Top
        Me.pnlCardDisplayContent.Location = New Point(0, 44)
        Me.pnlCardDisplayContent.Name = "pnlCardDisplayContent"
        Me.pnlCardDisplayContent.Size = New Size(900, 126)
        '
        ' tlpDisplay
        '
        Me.tlpDisplay.AutoSize = True
        Me.tlpDisplay.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Me.tlpDisplay.ColumnCount = 2
        Me.tlpDisplay.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 190.0F))
        Me.tlpDisplay.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        Me.tlpDisplay.Controls.Add(Me.lblThemeCaption, 0, 0)
        Me.tlpDisplay.Controls.Add(Me.lblThemeValue, 1, 0)
        Me.tlpDisplay.Controls.Add(Me.lblTypographyCaption, 0, 1)
        Me.tlpDisplay.Controls.Add(Me.lblTypographyValue, 1, 1)
        Me.tlpDisplay.Controls.Add(Me.lblIdentityCaption, 0, 2)
        Me.tlpDisplay.Controls.Add(Me.lblIdentityValue, 1, 2)
        Me.tlpDisplay.Controls.Add(Me.lblWindowCaption, 0, 3)
        Me.tlpDisplay.Controls.Add(Me.lblWindowValue, 1, 3)
        Me.tlpDisplay.Controls.Add(Me.lblDpiCaption, 0, 4)
        Me.tlpDisplay.Controls.Add(Me.lblDpiValue, 1, 4)
        Me.tlpDisplay.Location = New Point(16, 8)
        Me.tlpDisplay.Margin = New Padding(0)
        Me.tlpDisplay.Name = "tlpDisplay"
        Me.tlpDisplay.RowCount = 5
        Me.tlpDisplay.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpDisplay.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpDisplay.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpDisplay.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpDisplay.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Me.tlpDisplay.Size = New Size(868, 118)
        '
        ' lblThemeCaption
        '
        Me.lblThemeCaption.AutoSize = True
        Me.lblThemeCaption.Font = UiTheme.FontLabel
        Me.lblThemeCaption.ForeColor = UiTheme.PrimaryText
        Me.lblThemeCaption.Margin = New Padding(0, 4, 0, 4)
        Me.lblThemeCaption.Name = "lblThemeCaption"
        Me.lblThemeCaption.Size = New Size(50, 18)
        Me.lblThemeCaption.Text = "Tema"
        '
        ' lblThemeValue
        '
        Me.lblThemeValue.AutoSize = True
        Me.lblThemeValue.Font = UiTheme.FontBody
        Me.lblThemeValue.ForeColor = UiTheme.SecondaryText
        Me.lblThemeValue.Margin = New Padding(0, 4, 0, 4)
        Me.lblThemeValue.Name = "lblThemeValue"
        Me.lblThemeValue.Size = New Size(330, 17)
        Me.lblThemeValue.Text = "Terang — token warna UiTheme dengan aksen biru (#4263EB)"
        '
        ' lblTypographyCaption
        '
        Me.lblTypographyCaption.AutoSize = True
        Me.lblTypographyCaption.Font = UiTheme.FontLabel
        Me.lblTypographyCaption.ForeColor = UiTheme.PrimaryText
        Me.lblTypographyCaption.Margin = New Padding(0, 4, 0, 4)
        Me.lblTypographyCaption.Name = "lblTypographyCaption"
        Me.lblTypographyCaption.Size = New Size(80, 18)
        Me.lblTypographyCaption.Text = "Tipografi"
        '
        ' lblTypographyValue
        '
        Me.lblTypographyValue.AutoSize = True
        Me.lblTypographyValue.Font = UiTheme.FontBody
        Me.lblTypographyValue.ForeColor = UiTheme.SecondaryText
        Me.lblTypographyValue.Margin = New Padding(0, 4, 0, 4)
        Me.lblTypographyValue.Name = "lblTypographyValue"
        Me.lblTypographyValue.Size = New Size(120, 17)
        Me.lblTypographyValue.Text = "Lora"
        '
        ' lblIdentityCaption
        '
        Me.lblIdentityCaption.AutoSize = True
        Me.lblIdentityCaption.Font = UiTheme.FontLabel
        Me.lblIdentityCaption.ForeColor = UiTheme.PrimaryText
        Me.lblIdentityCaption.Margin = New Padding(0, 4, 0, 4)
        Me.lblIdentityCaption.Name = "lblIdentityCaption"
        Me.lblIdentityCaption.Size = New Size(110, 18)
        Me.lblIdentityCaption.Text = "Identitas Visual"
        '
        ' lblIdentityValue
        '
        Me.lblIdentityValue.AutoSize = True
        Me.lblIdentityValue.Font = UiTheme.FontBody
        Me.lblIdentityValue.ForeColor = UiTheme.SecondaryText
        Me.lblIdentityValue.Margin = New Padding(0, 4, 0, 4)
        Me.lblIdentityValue.Name = "lblIdentityValue"
        Me.lblIdentityValue.Size = New Size(360, 17)
        Me.lblIdentityValue.Text = "Marka buku & hub yang digambar dengan GDI+ (Helpers/Branding)"
        '
        ' lblWindowCaption
        '
        Me.lblWindowCaption.AutoSize = True
        Me.lblWindowCaption.Font = UiTheme.FontLabel
        Me.lblWindowCaption.ForeColor = UiTheme.PrimaryText
        Me.lblWindowCaption.Margin = New Padding(0, 4, 0, 4)
        Me.lblWindowCaption.Name = "lblWindowCaption"
        Me.lblWindowCaption.Size = New Size(150, 18)
        Me.lblWindowCaption.Text = "Ukuran Jendela Minimum"
        '
        ' lblWindowValue
        '
        Me.lblWindowValue.AutoSize = True
        Me.lblWindowValue.Font = UiTheme.FontBody
        Me.lblWindowValue.ForeColor = UiTheme.SecondaryText
        Me.lblWindowValue.Margin = New Padding(0, 4, 0, 4)
        Me.lblWindowValue.Name = "lblWindowValue"
        Me.lblWindowValue.Size = New Size(130, 17)
        Me.lblWindowValue.Text = "1024 × 640"
        '
        ' lblDpiCaption
        '
        Me.lblDpiCaption.AutoSize = True
        Me.lblDpiCaption.Font = UiTheme.FontLabel
        Me.lblDpiCaption.ForeColor = UiTheme.PrimaryText
        Me.lblDpiCaption.Margin = New Padding(0, 4, 0, 4)
        Me.lblDpiCaption.Name = "lblDpiCaption"
        Me.lblDpiCaption.Size = New Size(90, 18)
        Me.lblDpiCaption.Text = "Skala DPI"
        '
        ' lblDpiValue
        '
        Me.lblDpiValue.AutoSize = True
        Me.lblDpiValue.Font = UiTheme.FontBody
        Me.lblDpiValue.ForeColor = UiTheme.SecondaryText
        Me.lblDpiValue.Margin = New Padding(0, 4, 0, 4)
        Me.lblDpiValue.Name = "lblDpiValue"
        Me.lblDpiValue.Size = New Size(280, 17)
        Me.lblDpiValue.Text = "AutoScaleMode.Dpi pada .NET Framework 4.8"
        '
        ' CtlSettings
        '
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.BackColor = UiTheme.AppBackground
        Me.Controls.Add(Me.pnlRoot)
        Me.Name = "CtlSettings"
        Me.Size = New Size(900, 600)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlRoot.ResumeLayout(False)
        Me.pnlRoot.PerformLayout()
        Me.tlpBody.ResumeLayout(False)
        Me.tlpBody.PerformLayout()
        Me.cardApp.ResumeLayout(False)
        Me.cardApp.PerformLayout()
        Me.pnlCardAppContent.ResumeLayout(False)
        Me.pnlCardAppContent.PerformLayout()
        CType(Me.picBrand, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tlpAppInfo.ResumeLayout(False)
        Me.tlpAppInfo.PerformLayout()
        Me.cardStatus.ResumeLayout(False)
        Me.cardStatus.PerformLayout()
        Me.pnlCardStatusContent.ResumeLayout(False)
        Me.pnlCardStatusContent.PerformLayout()
        Me.tlpStatus.ResumeLayout(False)
        Me.tlpStatus.PerformLayout()
        Me.cardDisplay.ResumeLayout(False)
        Me.cardDisplay.PerformLayout()
        Me.pnlCardDisplayContent.ResumeLayout(False)
        Me.pnlCardDisplayContent.PerformLayout()
        Me.tlpDisplay.ResumeLayout(False)
        Me.tlpDisplay.PerformLayout()
        Me.ResumeLayout(False)
    End Sub
End Class
