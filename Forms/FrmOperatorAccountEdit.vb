Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Security
Imports SmartBookHub.Services

Public Class FrmOperatorAccountEdit
    Inherits Form

    Private ReadOnly _service As New UserManagementService()
    Private ReadOnly _existingOperator As UserSummaryModel
    Private ReadOnly _username As New TextBox()
    Private ReadOnly _password As New TextBox()
    Private ReadOnly _confirmation As New TextBox()
    Private ReadOnly _error As New Label()
    Private ReadOnly _save As New Button()
    Private ReadOnly _cancel As New Button()
    Private ReadOnly _title As New Label()
    Private ReadOnly _usernameLabel As New Label()
    Private ReadOnly _passwordLabel As New Label()
    Private ReadOnly _confirmationLabel As New Label()

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(operatorUser As UserSummaryModel)
        _existingOperator = operatorUser
        BuildLayout()
        ApplyTheme()

        If _existingOperator Is Nothing Then
            _title.Text = "Tambah Operator"
            _usernameLabel.Text = "Username"
            _passwordLabel.Text = "Password awal"
            Me.Text = "SMARTBOOK HUB - Tambah Operator"
        Else
            _title.Text = "Reset Password Operator"
            _usernameLabel.Text = "Akun Operator"
            _passwordLabel.Text = "Password baru"
            _username.Text = _existingOperator.Username
            _username.ReadOnly = True
            Me.Text = "SMARTBOOK HUB - Reset Password"
        End If
    End Sub

    Private Sub BuildLayout()
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiTheme.Surface
        Me.ClientSize = New Size(500, 372)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ShowInTaskbar = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Icon = Branding.GetSharedAppIcon()
        Me.AcceptButton = _save
        Me.CancelButton = _cancel

        _title.AutoSize = True
        _title.Font = UiTheme.FontH2
        _title.ForeColor = UiTheme.PrimaryText
        _title.Location = New Point(24, 18)

        ConfigureLabel(_usernameLabel, 24, 58)
        ConfigureTextBox(_username, 24, 80, 452)
        ConfigureLabel(_passwordLabel, 24, 124)
        ConfigureTextBox(_password, 24, 146, 452)
        _password.UseSystemPasswordChar = True
        _confirmationLabel.Text = "Konfirmasi password"
        ConfigureLabel(_confirmationLabel, 24, 190)
        ConfigureTextBox(_confirmation, 24, 212, 452)
        _confirmation.UseSystemPasswordChar = True

        _error.Font = UiTheme.FontSmall
        _error.ForeColor = UiTheme.Danger
        _error.Location = New Point(24, 252)
        _error.Size = New Size(452, 44)
        _error.TextAlign = ContentAlignment.MiddleLeft

        _save.Location = New Point(286, 310)
        _save.Size = New Size(96, 34)
        _save.Text = "Simpan"
        AddHandler _save.Click, AddressOf SaveButton_Click

        _cancel.Location = New Point(390, 310)
        _cancel.Size = New Size(86, 34)
        _cancel.Text = "Batal"
        _cancel.DialogResult = DialogResult.Cancel

        Me.Controls.AddRange(New Control() {
            _title, _usernameLabel, _username, _passwordLabel, _password,
            _confirmationLabel, _confirmation, _error, _save, _cancel
        })
    End Sub

    Private Shared Sub ConfigureLabel(label As Label, x As Integer, y As Integer)
        label.AutoSize = True
        label.Font = UiTheme.FontLabel
        label.ForeColor = UiTheme.SecondaryText
        label.Location = New Point(x, y)
    End Sub

    Private Shared Sub ConfigureTextBox(textBox As TextBox, x As Integer, y As Integer,
                                        width As Integer)
        textBox.Font = UiTheme.FontBody
        textBox.Location = New Point(x, y)
        textBox.Size = New Size(width, 25)
    End Sub

    Private Sub ApplyTheme()
        UiTheme.StylePrimaryButton(_save)
        UiTheme.StyleSecondaryButton(_cancel)
    End Sub

    Private Sub SaveButton_Click(sender As Object, e As EventArgs)
        _error.Text = String.Empty
        Dim username As String = If(_existingOperator Is Nothing, _username.Text, _existingOperator.Username)
        Dim password As String = _password.Text
        Dim confirmation As String = _confirmation.Text

        If _existingOperator Is Nothing AndAlso String.IsNullOrWhiteSpace(username) Then
            ShowValidation("Username wajib diisi.", _username)
            Return
        End If
        Try
            PasswordPolicy.ValidateConfirmation(password, confirmation)
        Catch ex As ArgumentException
            ShowValidation(ex.Message,
                           If(ex.ParamName = "confirmation", _confirmation, _password))
            Return
        End Try

        Dim prompt As String
        If _existingOperator Is Nothing Then
            prompt = "Buat akun dengan role Operator untuk username """ &
                     username.Trim() & """?"
        Else
            prompt = "Reset password akun Operator """ &
                     _existingOperator.Username & """?"
        End If

        If MessageBox.Show(Me, prompt, "Konfirmasi",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                           MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
            Return
        End If

        Try
            If _existingOperator Is Nothing Then
                _service.CreateOperator(username, password, confirmation)
            Else
                _service.ResetOperatorPassword(_existingOperator.UserID, password, confirmation)
            End If

            MessageBox.Show(
                Me,
                If(_existingOperator Is Nothing,
                   "Akun Operator berhasil dibuat.",
                   "Password Operator berhasil direset."),
                "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As ArgumentException
            ShowValidation(ex.Message, _password)
        Catch ex As InvalidOperationException
            ShowValidation(ex.Message, _username)
        Catch ex As UnauthorizedAccessException
            ShowValidation("Anda tidak memiliki akses untuk mengelola pengguna.", _username)
        Catch ex As Exception
            MessageBox.Show(Me,
                            "Perubahan akun gagal disimpan. Periksa koneksi database lalu coba lagi.",
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ShowValidation(message As String, control As Control)
        _error.Text = message
        control.Focus()
    End Sub

End Class
