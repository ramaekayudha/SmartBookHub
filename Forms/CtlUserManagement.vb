Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Enums
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Services

Public Class CtlUserManagement
    Inherits UserControl

    Private ReadOnly _service As New UserManagementService()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _state As New Label()
    Private ReadOnly _summary As New Label()
    Private ReadOnly _addButton As New Button()
    Private ReadOnly _resetButton As New Button()
    Private ReadOnly _refreshButton As New Button()

    Public Sub New()
        BuildLayout()
        ApplyTheme()
        AddHandler Me.Load, AddressOf CtlUserManagement_Load
    End Sub

    Private Sub BuildLayout()
        Me.BackColor = UiTheme.AppBackground
        Me.Dock = DockStyle.Fill

        Dim layout As New TableLayoutPanel() With {
            .ColumnCount = 1,
            .RowCount = 4,
            .Dock = DockStyle.Fill,
            .BackColor = UiTheme.AppBackground,
            .Padding = New Padding(0)
        }
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 72.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 62.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 50.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        Dim header As New Panel() With {.Dock = DockStyle.Fill, .BackColor = UiTheme.AppBackground}
        Dim title As New Label() With {
            .AutoSize = True,
            .Font = UiTheme.FontTitle,
            .ForeColor = UiTheme.PrimaryText,
            .Location = New Point(0, 0),
            .Text = "Manajemen Pengguna"
        }
        Dim description As New Label() With {
            .AutoSize = True,
            .Font = UiTheme.FontBody,
            .ForeColor = UiTheme.SecondaryText,
            .Location = New Point(2, 44),
            .Text = "Kelola akun Operator. Password tidak pernah ditampilkan."
        }
        header.Controls.Add(title)
        header.Controls.Add(description)

        Dim summaryPanel As New Panel() With {
            .Dock = DockStyle.Fill,
            .BackColor = UiTheme.Surface,
            .Padding = New Padding(14, 8, 14, 8)
        }
        _summary.Dock = DockStyle.Fill
        _summary.Font = UiTheme.FontLabel
        _summary.ForeColor = UiTheme.PrimaryText
        _summary.TextAlign = ContentAlignment.MiddleLeft
        _summary.Text = "Memuat ringkasan akun..."
        summaryPanel.Controls.Add(_summary)

        Dim toolbar As New FlowLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.RightToLeft,
            .WrapContents = False,
            .Padding = New Padding(0, 8, 0, 4),
            .BackColor = UiTheme.AppBackground
        }
        _addButton.Text = "Tambah Operator"
        _addButton.Size = New Size(150, 34)
        _resetButton.Text = "Reset Password"
        _resetButton.Size = New Size(132, 34)
        _refreshButton.Text = "Muat Ulang"
        _refreshButton.Size = New Size(100, 34)
        AddHandler _addButton.Click, AddressOf AddButton_Click
        AddHandler _resetButton.Click, AddressOf ResetButton_Click
        AddHandler _refreshButton.Click, AddressOf RefreshButton_Click
        toolbar.Controls.Add(_addButton)
        toolbar.Controls.Add(_resetButton)
        toolbar.Controls.Add(_refreshButton)

        ConfigureGrid()
        Dim gridPanel As New Panel() With {
            .Dock = DockStyle.Fill,
            .BackColor = UiTheme.Surface,
            .Padding = New Padding(0)
        }
        _state.Dock = DockStyle.Fill
        _state.Font = UiTheme.FontBody
        _state.TextAlign = ContentAlignment.MiddleCenter
        _state.Visible = False
        gridPanel.Controls.Add(_grid)
        gridPanel.Controls.Add(_state)
        _state.BringToFront()

        layout.Controls.Add(header, 0, 0)
        layout.Controls.Add(summaryPanel, 0, 1)
        layout.Controls.Add(toolbar, 0, 2)
        layout.Controls.Add(gridPanel, 0, 3)
        Me.Controls.Add(layout)
    End Sub

    Private Sub ConfigureGrid()
        _grid.AllowUserToAddRows = False
        _grid.AllowUserToDeleteRows = False
        _grid.AllowUserToResizeRows = False
        _grid.AutoGenerateColumns = False
        _grid.BackgroundColor = UiTheme.Surface
        _grid.BorderStyle = BorderStyle.None
        _grid.ColumnHeadersHeight = 40
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        _grid.Dock = DockStyle.Fill
        _grid.MultiSelect = False
        _grid.ReadOnly = True
        _grid.RowHeadersVisible = False
        _grid.RowTemplate.Height = 36
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {
            .Name = "colUserId",
            .HeaderText = "ID",
            .Width = 72,
            .ReadOnly = True
        })
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {
            .Name = "colUsername",
            .HeaderText = "Username",
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            .ReadOnly = True
        })
        _grid.Columns.Add(New DataGridViewTextBoxColumn() With {
            .Name = "colRole",
            .HeaderText = "Role",
            .Width = 180,
            .ReadOnly = True
        })
        AddHandler _grid.SelectionChanged, AddressOf Grid_SelectionChanged
    End Sub

    Private Sub ApplyTheme()
        UiTheme.StylePrimaryButton(_addButton)
        UiTheme.StyleSecondaryButton(_resetButton)
        UiTheme.StyleSecondaryButton(_refreshButton)

        _grid.EnableHeadersVisualStyles = False
        _grid.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.AppBackground
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = UiTheme.SecondaryText
        _grid.ColumnHeadersDefaultCellStyle.Font = UiTheme.FontLabel
        _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = UiTheme.AppBackground
        _grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = UiTheme.SecondaryText
        _grid.DefaultCellStyle.BackColor = UiTheme.Surface
        _grid.DefaultCellStyle.ForeColor = UiTheme.PrimaryText
        _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 238, 255)
        _grid.DefaultCellStyle.SelectionForeColor = UiTheme.PrimaryText
        _grid.DefaultCellStyle.Font = UiTheme.FontBody
        _grid.DefaultCellStyle.Padding = New Padding(8, 0, 8, 0)
        _grid.GridColor = UiTheme.BorderColor
        _grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 254)
    End Sub

    Private Sub CtlUserManagement_Load(sender As Object, e As EventArgs)
        If DesignMode Then
            Return
        End If
        LoadUsers()
    End Sub

    Private Sub LoadUsers()
        Try
            SetState("Memuat daftar pengguna...", UiTheme.SecondaryText, True)
            _grid.Enabled = False
            _addButton.Enabled = False
            _refreshButton.Enabled = False

            Dim users As List(Of UserSummaryModel) = _service.GetUsers()
            _grid.Rows.Clear()
            Dim administratorCount As Integer = 0
            Dim operatorCount As Integer = 0

            For Each user As UserSummaryModel In users
                If user.Role = UserRole.Administrator Then
                    administratorCount += 1
                ElseIf user.Role = UserRole.[Operator] Then
                    operatorCount += 1
                End If

                Dim rowIndex As Integer =
                    _grid.Rows.Add(user.UserID, user.Username, EnumMap.RoleToDb(user.Role))
                _grid.Rows(rowIndex).Tag = user
            Next

            _summary.Text = "Administrator: " & administratorCount.ToString() &
                            "     |     Operator: " & operatorCount.ToString() &
                            "     |     Status akun dan tanggal pembuatan tidak tersedia pada schema."
            If users.Count = 0 Then
                SetState("Belum ada data pengguna.", UiTheme.SecondaryText, True)
            Else
                SetState(String.Empty, UiTheme.SecondaryText, False)
            End If
            _grid.ClearSelection()
        Catch ex As UnauthorizedAccessException
            _grid.Rows.Clear()
            _summary.Text = "Ringkasan pengguna tidak tersedia."
            SetState("Akses ditolak. Modul ini hanya untuk Administrator.", UiTheme.Danger, True)
        Catch ex As Exception
            _grid.Rows.Clear()
            _summary.Text = "Ringkasan pengguna tidak tersedia."
            SetState("Gagal memuat pengguna. Periksa koneksi database lalu coba lagi.", UiTheme.Danger, True)
        Finally
            _grid.Enabled = True
            _addButton.Enabled = True
            _refreshButton.Enabled = True
            UpdateResetButton()
        End Try
    End Sub

    Private Sub AddButton_Click(sender As Object, e As EventArgs)
        Using dialog As New FrmOperatorAccountEdit()
            If dialog.ShowDialog(Me) = DialogResult.OK Then
                LoadUsers()
            End If
        End Using
    End Sub

    Private Sub ResetButton_Click(sender As Object, e As EventArgs)
        Dim selected As UserSummaryModel = GetSelectedUser()
        If selected Is Nothing OrElse selected.Role <> UserRole.[Operator] Then
            Return
        End If

        Using dialog As New FrmOperatorAccountEdit(selected)
            If dialog.ShowDialog(Me) = DialogResult.OK Then
                LoadUsers()
            End If
        End Using
    End Sub

    Private Sub RefreshButton_Click(sender As Object, e As EventArgs)
        LoadUsers()
    End Sub

    Private Sub Grid_SelectionChanged(sender As Object, e As EventArgs)
        UpdateResetButton()
    End Sub

    Private Sub UpdateResetButton()
        Dim selected As UserSummaryModel = GetSelectedUser()
        _resetButton.Enabled =
            selected IsNot Nothing AndAlso selected.Role = UserRole.[Operator]
    End Sub

    Private Function GetSelectedUser() As UserSummaryModel
        If _grid.SelectedRows.Count = 0 Then
            Return Nothing
        End If
        Return TryCast(_grid.SelectedRows(0).Tag, UserSummaryModel)
    End Function

    Private Sub SetState(message As String, color As Color, visible As Boolean)
        _state.Text = message
        _state.ForeColor = color
        _state.Visible = visible
        If visible Then
            _state.BringToFront()
        End If
    End Sub

End Class
