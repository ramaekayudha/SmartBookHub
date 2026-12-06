Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Enums
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models

Partial Public Class FrmMain

    ''' <summary>Status inisialisasi database yang dioper dari Program.</summary>
    Public Property DatabaseReady As Boolean = True

    ''' <summary>True bila pengguna memilih keluar (bukan menutup aplikasi).</summary>
    Public Property LogoutRequested As Boolean = False

    Public Sub New()
        InitializeComponent()
        Me.Icon = Branding.GetSharedAppIcon()
        Me.picLogo.Image = Branding.CreateBrandMark(40, True)
        UiTheme.StyleSecondaryButton(Me.btnAbout)
        AddHandler Me.Load, AddressOf FrmMain_Load
        AddHandler Me.FormClosed, AddressOf FrmMain_FormClosed
    End Sub

    Private Sub FrmMain_FormClosed(sender As Object, e As FormClosedEventArgs)
        SessionContext.Clear()
    End Sub

    Private Sub FrmMain_Load(sender As Object, e As EventArgs)
        ApplySessionInfo()
        ConfigureNavigationByRole()
        UpdateStatusBar()
        ShowInitialModule()
    End Sub

    Private Function RoleDisplayName() As String
        If SessionContext.HasRole(UserRole.Administrator) Then
            Return "Administrator"
        End If
        If SessionContext.HasRole(UserRole.[Operator]) Then
            Return "Kasir / Operator"
        End If
        Return "-"
    End Function

    Private Sub ApplySessionInfo()
        Dim user As UserModel = SessionContext.CurrentUser
        If user Is Nothing Then
            Return
        End If
        Dim display As String = user.Username & "  -  " & RoleDisplayName()
        Me.lblUserInfo.Text = display
        Me.lblSidebarUser.Text = display
    End Sub

    Private Sub ConfigureNavigationByRole()
        Dim isAdmin As Boolean = SessionContext.HasRole(UserRole.Administrator)
        Me.btnNavDashboard.Visible = isAdmin
        Me.btnNavBuku.Visible = isAdmin
        Me.btnNavEbook.Visible = isAdmin
        Me.btnNavKategori.Visible = isAdmin
        Me.btnNavPelanggan.Visible = isAdmin
        Me.btnNavTransaksi.Visible = True
        Me.btnNavRiwayat.Visible = True
        Me.btnNavLaporan.Visible = isAdmin
        Me.btnNavPengaturan.Visible = isAdmin
        Me.btnNavUsers.Visible = isAdmin
    End Sub

    Private Sub UpdateStatusBar()
        Me.lblStatusRole.Text = "Peran: " & RoleDisplayName()
        If Me.DatabaseReady Then
            Me.lblStatusDb.Text = "Database: terhubung"
            Me.lblStatusDb.ForeColor = UiTheme.Success
        Else
            Me.lblStatusDb.Text = "Database: tidak terhubung"
            Me.lblStatusDb.ForeColor = UiTheme.Danger
        End If
    End Sub

    Private Sub ShowInitialModule()
        If SessionContext.HasRole(UserRole.Administrator) Then
            ShowModule("dashboard", "Dashboard", Me.btnNavDashboard)
        Else
            ShowModule("transaksi", "Transaksi Penjualan", Me.btnNavTransaksi)
        End If
    End Sub

    Private Sub ShowModule(key As String, title As String, source As Button)
        If Not ModuleAccess.CanAccess(SessionContext.CurrentUser, key) Then
            ShowAccessDenied()
            Return
        End If

        Me.lblPageTitle.Text = title
        Me.lblPageDescription.Text = ModuleDescription(key)
        SetActiveButton(source)
        ClearContent()

        If key = "dashboard" Then
            Dim dashboard As New CtlDashboard()
            dashboard.Dock = DockStyle.Fill
            Me.pnlContent.Controls.Add(dashboard)
        ElseIf key = "kategori" Then
            Dim categories As New CtlCategories()
            categories.Dock = DockStyle.Fill
            Me.pnlContent.Controls.Add(categories)
        ElseIf key = "buku" Then
            Dim books As New CtlBooks()
            books.Dock = DockStyle.Fill
            Me.pnlContent.Controls.Add(books)
        ElseIf key = "ebook" Then
            Dim ebooks As New CtlEbooks()
            ebooks.Dock = DockStyle.Fill
            Me.pnlContent.Controls.Add(ebooks)
        ElseIf key = "pelanggan" Then
            Dim customers As New CtlCustomers()
            customers.Dock = DockStyle.Fill
            Me.pnlContent.Controls.Add(customers)
        ElseIf key = "transaksi" Then
            Dim transactions As New CtlTransactions()
            transactions.Dock = DockStyle.Fill
            Me.pnlContent.Controls.Add(transactions)
        ElseIf key = "riwayat" Then
            Dim history As New CtlHistory()
            history.Dock = DockStyle.Fill
            Me.pnlContent.Controls.Add(history)
        ElseIf key = "laporan" Then
            Dim reports As New CtlReports()
            reports.Dock = DockStyle.Fill
            Me.pnlContent.Controls.Add(reports)
        ElseIf key = "pengaturan" Then
            Dim settings As New CtlSettings()
            settings.Dock = DockStyle.Fill
            Me.pnlContent.Controls.Add(settings)
        ElseIf key = "manajemen-pengguna" Then
            Dim users As New CtlUserManagement()
            users.Dock = DockStyle.Fill
            Me.pnlContent.Controls.Add(users)
        Else
            Me.pnlContent.Controls.Add(CreatePlaceholder(title))
        End If
    End Sub

    Private Shared Function ModuleDescription(key As String) As String
        Select Case If(key, String.Empty)
            Case "dashboard"
                Return "Ringkasan data operasional yang dihitung langsung dari database."
            Case "buku"
                Return "Kelola data buku fisik: identitas, kategori, harga, stok, dan cover."
            Case "ebook"
                Return "Kelola ebook, file PDF, cover, serta unduhan dokumen digital."
            Case "kategori"
                Return "Kelola kategori yang dipakai buku dan ebook."
            Case "pelanggan"
                Return "Kelola data pelanggan: nama, nomor telepon, email, dan alamat."
            Case "transaksi"
                Return "Susun keranjang dari buku dan ebook, hitung total, lalu catat metode pembayaran."
            Case "riwayat"
                Return "Telusuri transaksi tersimpan beserta pelanggan, metode pembayaran, dan rincian item."
            Case "laporan"
                Return "Laporan penjualan harian, bulanan, dan tahunan dari transaksi tersimpan, siap dicetak."
            Case "pengaturan"
                Return "Informasi aplikasi, status sistem, dan identitas visual SMARTBOOK HUB."
            Case "manajemen-pengguna"
                Return "Buat akun Operator dan reset password Operator."
            Case Else
                Return "Modul ini akan tersedia pada milestone berikutnya."
        End Select
    End Function

    Private Sub ClearContent()
        For i As Integer = Me.pnlContent.Controls.Count - 1 To 0 Step -1
            Me.pnlContent.Controls(i).Dispose()
        Next
    End Sub

    ''' <summary>Penolakan aman bila modul tidak diizinkan untuk role aktif.</summary>
    Private Sub ShowAccessDenied()
        Me.lblPageTitle.Text = "Akses Ditolak"
        Me.lblPageDescription.Text = "Modul ini tidak diizinkan untuk peran Anda."
        SetActiveButton(Nothing)
        ClearContent()

        Dim panel As New Panel()
        panel.BackColor = UiTheme.Surface
        panel.Dock = DockStyle.Fill
        Dim message As New Label()
        message.Dock = DockStyle.Fill
        message.Font = UiTheme.FontBody
        message.ForeColor = UiTheme.Danger
        message.Text = "Anda tidak memiliki akses ke modul ini."
        message.TextAlign = ContentAlignment.MiddleCenter
        panel.Controls.Add(message)
        Me.pnlContent.Controls.Add(panel)
    End Sub

    ''' <summary>Halaman placeholder yang jujur untuk modul milestone berikutnya.</summary>
    Private Function CreatePlaceholder(title As String) As Control
        Dim panel As New Panel()
        panel.BackColor = UiTheme.Surface
        panel.Dock = DockStyle.Fill

        Dim message As New Label()
        message.Dock = DockStyle.Fill
        message.Font = UiTheme.FontBody
        message.ForeColor = UiTheme.SecondaryText
        message.Text = "Modul '" & title & "' akan tersedia pada milestone berikutnya."
        message.TextAlign = ContentAlignment.MiddleCenter

        panel.Controls.Add(message)
        Return panel
    End Function

    Private Sub SetActiveButton(active As Button)
        Dim buttons As Button() = New Button() {Me.btnNavDashboard, Me.btnNavBuku, Me.btnNavEbook, Me.btnNavKategori, Me.btnNavPelanggan, Me.btnNavTransaksi, Me.btnNavRiwayat, Me.btnNavLaporan, Me.btnNavPengaturan, Me.btnNavUsers}
        For Each button As Button In buttons
            If button IsNot Nothing Then
                If button Is active Then
                    button.BackColor = UiTheme.PrimaryAccent
                Else
                    button.BackColor = UiTheme.Sidebar
                End If
            End If
        Next
    End Sub

    Private Sub btnNavDashboard_Click(sender As Object, e As EventArgs) Handles btnNavDashboard.Click
        ShowModule("dashboard", "Dashboard", Me.btnNavDashboard)
    End Sub

    Private Sub btnNavBuku_Click(sender As Object, e As EventArgs) Handles btnNavBuku.Click
        ShowModule("buku", "Data Buku", Me.btnNavBuku)
    End Sub

    Private Sub btnNavEbook_Click(sender As Object, e As EventArgs) Handles btnNavEbook.Click
        ShowModule("ebook", "Data Ebook", Me.btnNavEbook)
    End Sub

    Private Sub btnNavKategori_Click(sender As Object, e As EventArgs) Handles btnNavKategori.Click
        ShowModule("kategori", "Data Kategori", Me.btnNavKategori)
    End Sub

    Private Sub btnNavPelanggan_Click(sender As Object, e As EventArgs) Handles btnNavPelanggan.Click
        ShowModule("pelanggan", "Data Pelanggan", Me.btnNavPelanggan)
    End Sub

    Private Sub btnNavTransaksi_Click(sender As Object, e As EventArgs) Handles btnNavTransaksi.Click
        ShowModule("transaksi", "Transaksi Penjualan", Me.btnNavTransaksi)
    End Sub

    Private Sub btnNavRiwayat_Click(sender As Object, e As EventArgs) Handles btnNavRiwayat.Click
        ShowModule("riwayat", "Riwayat Transaksi", Me.btnNavRiwayat)
    End Sub

    Private Sub btnNavLaporan_Click(sender As Object, e As EventArgs) Handles btnNavLaporan.Click
        ShowModule("laporan", "Laporan Penjualan", Me.btnNavLaporan)
    End Sub

    Private Sub btnNavPengaturan_Click(sender As Object, e As EventArgs) Handles btnNavPengaturan.Click
        ShowModule("pengaturan", "Pengaturan", Me.btnNavPengaturan)
    End Sub

    Private Sub btnNavUsers_Click(sender As Object, e As EventArgs) Handles btnNavUsers.Click
        ShowModule("manajemen-pengguna", "Manajemen Pengguna", Me.btnNavUsers)
    End Sub

    Private Sub btnAbout_Click(sender As Object, e As EventArgs) Handles btnAbout.Click
        Using dialog As New FrmAbout()
            dialog.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim answer As DialogResult = MessageBox.Show("Keluar dari akun ini?", "Konfirmasi", _
                                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If answer = DialogResult.Yes Then
            Me.LogoutRequested = True
            Me.Close()
        End If
    End Sub

End Class
