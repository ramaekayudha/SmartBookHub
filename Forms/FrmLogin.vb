Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Enums
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Services

Partial Public Class FrmLogin

    Private ReadOnly _authService As AuthService

    ''' <summary>Menandakan apakah database berhasil diinisialisasi saat startup.</summary>
    Public Property DatabaseReady As Boolean = True

    Public Sub New()
        InitializeComponent()
        _authService = New AuthService()
        Me.Icon = Branding.GetSharedAppIcon()
        Me.picLogo.Image = Branding.CreateBrandMark(48, False)

        UiTheme.StylePrimaryButton(Me.btnLogin)
        UiTheme.StyleSecondaryButton(Me.btnFirstRun)
        Me.btnFirstRun.ForeColor = UiTheme.PrimaryAccent

        AddHandler Me.pnlRoot.Resize, AddressOf RecenterCard
        AddHandler Me.Load, AddressOf FrmLogin_Load
    End Sub

    Private Sub FrmLogin_Load(sender As Object, e As EventArgs)
        SessionContext.Clear()
        RecenterCard(Me, EventArgs.Empty)
        InitializeLoginState()
    End Sub

    Private Sub RecenterCard(sender As Object, e As EventArgs)
        If Me.pnlCard Is Nothing OrElse Me.pnlRoot Is Nothing Then
            Return
        End If
        Dim x As Integer = (Me.pnlRoot.ClientSize.Width - Me.pnlCard.Width) \ 2
        Dim y As Integer = (Me.pnlRoot.ClientSize.Height - Me.pnlCard.Height) \ 2
        If x < 0 Then
            x = 0
        End If
        If y < 0 Then
            y = 0
        End If
        Me.pnlCard.Location = New Point(x, y)
    End Sub

    Private Sub InitializeLoginState()
        If Not Me.DatabaseReady Then
            Me.lblStatus.ForeColor = UiTheme.Danger
            Me.lblStatus.Text = "Database tidak terhubung. Periksa SQL Server LocalDB lalu jalankan ulang aplikasi."
            Me.btnLogin.Enabled = False
            Me.btnFirstRun.Visible = False
            Return
        End If

        Try
            Dim hasUser As Boolean = _authService.HasAnyUser()
            Me.btnLogin.Enabled = hasUser
            Me.btnFirstRun.Visible = (Not hasUser)
            If hasUser Then
                Me.lblStatus.Text = String.Empty
            Else
                Me.lblStatus.ForeColor = UiTheme.Warning
                Me.lblStatus.Text = "Belum ada akun. Klik tombol 'Buat Administrator Awal' untuk memulai."
            End If
        Catch ex As Exception
            Me.lblStatus.ForeColor = UiTheme.Danger
            Me.lblStatus.Text = "Gagal membaca data akun. Periksa koneksi database."
            Me.btnLogin.Enabled = False
        End Try
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If String.IsNullOrWhiteSpace(Me.txtUsername.Text) Then
            MessageBox.Show("Username wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.txtUsername.Focus()
            Return
        End If
        If String.IsNullOrWhiteSpace(Me.txtPassword.Text) Then
            MessageBox.Show("Password wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.txtPassword.Focus()
            Return
        End If

        Try
            Dim user As UserModel = _authService.Login(Me.txtUsername.Text, Me.txtPassword.Text)
            If user Is Nothing Then
                Me.lblStatus.ForeColor = UiTheme.Danger
                Me.lblStatus.Text = "Username atau password salah."
                MessageBox.Show("Username atau password salah.", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.txtPassword.Clear()
                Me.txtPassword.Focus()
                Return
            End If

            SessionContext.SetUser(user)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            Me.lblStatus.ForeColor = UiTheme.Danger
            Me.lblStatus.Text = "Tidak dapat terhubung ke database."
            MessageBox.Show("Tidak dapat memproses login karena gangguan database.", _
                            "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnFirstRun_Click(sender As Object, e As EventArgs) Handles btnFirstRun.Click
        Using dialog As New FrmFirstRunAdmin()
            If dialog.ShowDialog(Me) = DialogResult.OK Then
                Me.txtUsername.Text = dialog.CreatedUsername
                Me.txtPassword.Clear()
                MessageBox.Show("Akun administrator berhasil dibuat. Silakan masuk.", _
                                "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
                InitializeLoginState()
                Me.txtPassword.Focus()
            End If
        End Using
    End Sub

End Class
