Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Windows.Forms
Imports SmartBookHub.Security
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
        Try
            PasswordPolicy.ValidateConfirmation(password, confirmation)
        Catch ex As ArgumentException
            Me.lblError.Text = ex.Message
            If ex.ParamName = "confirmation" Then
                Me.txtConfirm.Focus()
            Else
                Me.txtPassword.Focus()
            End If
            Return
        End Try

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
