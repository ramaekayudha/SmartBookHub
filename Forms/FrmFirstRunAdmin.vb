Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Windows.Forms
Imports SmartBookHub.Services

Partial Public Class FrmFirstRunAdmin

    Private ReadOnly _authService As AuthService

    ''' <summary>Username yang berhasil dibuat, dibaca oleh form login.</summary>
    Public Property CreatedUsername As String

    Public Sub New()
        InitializeComponent()
        _authService = New AuthService()
        Me.CreatedUsername = String.Empty
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Me.lblError.Text = String.Empty

        Dim username As String = Me.txtUsername.Text.Trim()
        Dim password As String = Me.txtPassword.Text
        Dim confirmation As String = Me.txtConfirm.Text

        If username.Length = 0 Then
            Me.lblError.Text = "Username wajib diisi."
            Me.txtUsername.Focus()
            Return
        End If
        If password.Length < 6 Then
            Me.lblError.Text = "Password minimal 6 karakter."
            Me.txtPassword.Focus()
            Return
        End If
        If Not String.Equals(password, confirmation, StringComparison.Ordinal) Then
            Me.lblError.Text = "Konfirmasi password tidak cocok."
            Me.txtConfirm.Focus()
            Return
        End If

        Try
            _authService.CreateInitialAdministrator(username, password)
            Me.CreatedUsername = username
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As ArgumentException
            Me.lblError.Text = ex.Message
        Catch ex As InvalidOperationException
            Me.lblError.Text = ex.Message
        Catch ex As Exception
            MessageBox.Show("Gagal membuat akun administrator karena gangguan database.", _
                            "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
