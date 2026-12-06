Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Reflection
Imports System.Windows.Forms
Imports SmartBookHub.Data
Imports SmartBookHub.Helpers
Imports SmartBookHub.Storage

''' <summary>
''' Halaman Pengaturan (Administrator): informasi aplikasi, status sistem
''' (koneksi database, kesiapan storage, sesi dan role pengguna), serta
''' informasi tampilan. Semua informasi bersifat baca-saja — halaman ini
''' bukan pengelola konfigurasi, dan tidak pernah menampilkan password,
''' connection string, nama database internal, atau absolute storage path.
''' </summary>
Public Class CtlSettings

    Public Sub New()
        InitializeComponent()
        UiTheme.StyleSecondaryButton(Me.btnRefresh)
        LoadBrandMark()
        Me.lblAppVersionValue.Text = ReadAssemblyVersion()
        Me.lblTypographyValue.Text = FontService.StatusText
    End Sub

    Private Sub LoadBrandMark()
        Me.picBrand.Image = Branding.CreateBrandMark(64, False)
    End Sub

    Private Shared Function ReadAssemblyVersion() As String
        Dim version As Version = Assembly.GetExecutingAssembly().GetName().Version
        If version Is Nothing Then
            Return "-"
        End If
        Return version.ToString()
    End Function

    Private Sub CtlSettings_Load(sender As Object, e As EventArgs) Handles Me.Load
        If DesignMode Then
            Return
        End If
        RefreshStatus()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        RefreshStatus()
    End Sub

    Private Sub RefreshStatus()
        Try
            Me.UseWaitCursor = True
            Me.btnRefresh.Enabled = False

            ShowDatabaseStatus()
            ShowStorageStatus()
            ShowSessionStatus()
        Finally
            Me.UseWaitCursor = False
            Me.btnRefresh.Enabled = True
        End Try
    End Sub

    Private Sub ShowDatabaseStatus()
        SetStatusValue(Me.lblDbValue, "Terhubung", UiTheme.Success, Not CheckDatabaseConnection())
    End Sub

    ''' <summary>
    ''' Uji koneksi singkat dengan timeout kecil agar halaman tetap responsif
    ''' bila instance LocalDB sedang tidak berjalan. Tidak menampilkan atau
    ''' memakai connection string di mana pun di UI.
    ''' </summary>
    Private Shared Function CheckDatabaseConnection() As Boolean
        Try
            Dim builder As New SqlConnectionStringBuilder(AppConfig.ApplicationConnectionString) With {
                .ConnectTimeout = 3
            }
            Using connection As New SqlConnection(builder.ConnectionString)
                connection.Open()
                Using command As New SqlCommand("SELECT 1", connection)
                    command.ExecuteScalar()
                End Using
            End Using
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Sub ShowStorageStatus()
        Dim ready As Boolean = CheckStorageReady()
        SetStatusValue(Me.lblStorageValue, "Siap", UiTheme.Success, Not ready)
    End Sub

    Private Shared Function CheckStorageReady() As Boolean
        Try
            Dim covers As New CoverStorageService()
            covers.EnsureStorageReady()
            Dim ebooks As New EbookStorageService()
            ebooks.EnsureStorageReady()
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Sub ShowSessionStatus()
        If SessionContext.IsAuthenticated Then
            Dim user = SessionContext.CurrentUser
            Me.lblSessionValue.Text = user.Username & " (aktif)"
            Me.lblSessionValue.ForeColor = UiTheme.Success
            Me.lblRoleValue.Text = RoleLabel(user.Role)
            Me.lblRoleValue.ForeColor = UiTheme.PrimaryText
        Else
            Me.lblSessionValue.Text = "Tidak aktif"
            Me.lblSessionValue.ForeColor = UiTheme.Danger
            Me.lblRoleValue.Text = "-"
            Me.lblRoleValue.ForeColor = UiTheme.SecondaryText
        End If
    End Sub

    Private Shared Function RoleLabel(role As Enums.UserRole) As String
        If role = Enums.UserRole.Administrator Then
            Return "Administrator"
        End If
        Return "Operator"
    End Function

    ''' <summary>Menampilkan status sukses, atau fallback bahaya dengan teks galat.</summary>
    Private Shared Sub SetStatusValue(label As Label, successText As String, successColor As Color, failed As Boolean)
        If failed Then
            label.Text = "Tidak tersedia"
            label.ForeColor = UiTheme.Danger
        Else
            label.Text = successText
            label.ForeColor = successColor
        End If
    End Sub

End Class
