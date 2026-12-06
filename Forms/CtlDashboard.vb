Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Services

Partial Public Class CtlDashboard

    Private ReadOnly _dashboardService As DashboardService
    Private ReadOnly _valueLabels As Dictionary(Of String, Label)

    Public Sub New()
        InitializeComponent()
        _dashboardService = New DashboardService()
        _valueLabels = New Dictionary(Of String, Label)()
        UiTheme.StyleSecondaryButton(Me.btnRefresh)
        BuildCards()
        AddHandler Me.Load, AddressOf CtlDashboard_Load
    End Sub

    Private Sub CtlDashboard_Load(sender As Object, e As EventArgs)
        RefreshData()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        RefreshData()
    End Sub

    Private Sub BuildCards()
        Me.flpCards.Controls.Clear()
        _valueLabels.Clear()
        Me.flpCards.Controls.Add(CreateCard("Total Buku", "books"))
        Me.flpCards.Controls.Add(CreateCard("Total Ebook", "ebooks"))
        Me.flpCards.Controls.Add(CreateCard("Total Kategori", "categories"))
        Me.flpCards.Controls.Add(CreateCard("Total Pelanggan", "customers"))
        Me.flpCards.Controls.Add(CreateCard("Total Transaksi", "transactions"))
        Me.flpCards.Controls.Add(CreateCard("Pendapatan Bulan Ini", "revenue"))
    End Sub

    Private Function CreateCard(title As String, key As String) As Panel
        Dim card As New Panel()
        card.BackColor = UiTheme.Surface
        card.Name = "card_" & key
        card.Size = New Size(220, 112)
        card.Margin = New Padding(0, 0, 16, 16)

        Dim iconBackground As Color
        Dim iconForeground As Color
        Select Case key
            Case "ebooks", "revenue"
                iconBackground = Color.FromArgb(228, 247, 240)
                iconForeground = UiTheme.Success
            Case "categories"
                iconBackground = Color.FromArgb(252, 240, 224)
                iconForeground = UiTheme.Warning
            Case "customers"
                iconBackground = Color.FromArgb(238, 236, 255)
                iconForeground = Color.FromArgb(90, 74, 209)
            Case Else
                iconBackground = Color.FromArgb(232, 238, 255)
                iconForeground = UiTheme.PrimaryAccent
        End Select

        Dim iconBox As New PictureBox()
        iconBox.BackColor = Color.Transparent
        iconBox.Location = New Point(172, 16)
        iconBox.Size = New Size(32, 32)
        iconBox.SizeMode = PictureBoxSizeMode.Zoom
        iconBox.Image = Branding.CreateCardGlyph(If(key = "revenue", "laporan", key), iconBackground, iconForeground)

        Dim titleLabel As New Label()
        titleLabel.AutoSize = False
        titleLabel.Font = UiTheme.FontLabel
        titleLabel.ForeColor = UiTheme.SecondaryText
        titleLabel.Location = New Point(16, 16)
        titleLabel.Size = New Size(150, 22)
        titleLabel.Text = title

        Dim valueLabel As New Label()
        valueLabel.AutoSize = True
        valueLabel.Font = UiTheme.FontCardValue
        valueLabel.ForeColor = UiTheme.PrimaryText
        valueLabel.Location = New Point(16, 46)
        valueLabel.Text = "-"

        card.Controls.Add(iconBox)
        card.Controls.Add(titleLabel)
        card.Controls.Add(valueLabel)
        _valueLabels(key) = valueLabel
        Return card
    End Function

    Public Sub RefreshData()
        Me.lblInfo.ForeColor = UiTheme.SecondaryText
        Me.lblInfo.Text = "Memuat data..."

        Try
            Dim stats As DashboardStats = _dashboardService.GetStats()
            _valueLabels("books").Text = stats.TotalBooks.ToString()
            _valueLabels("ebooks").Text = stats.TotalEbooks.ToString()
            _valueLabels("categories").Text = stats.TotalCategories.ToString()
            _valueLabels("customers").Text = stats.TotalCustomers.ToString()
            _valueLabels("transactions").Text = stats.TotalTransactions.ToString()
            _valueLabels("revenue").Text = Formatter.Rupiah(stats.MonthlyRevenue)

            Dim hasAnyData As Boolean = stats.TotalBooks > 0 OrElse stats.TotalEbooks > 0 OrElse _
                                        stats.TotalCategories > 0 OrElse stats.TotalCustomers > 0 OrElse _
                                        stats.TotalTransactions > 0
            If Not hasAnyData Then
                Me.lblInfo.Text = "Belum ada data. Ringkasan akan terisi setelah data master dan transaksi tersedia."
            ElseIf stats.TotalTransactions = 0 Then
                Me.lblInfo.Text = "Belum ada transaksi tercatat. Angka akan terisi setelah ada data."
            Else
                Me.lblInfo.Text = "Angka ringkasan dihitung langsung dari database."
            End If
            Me.lblInfo.ForeColor = UiTheme.SecondaryText
        Catch ex As UnauthorizedAccessException
            Me.lblInfo.ForeColor = UiTheme.Danger
            Me.lblInfo.Text = "Anda tidak memiliki akses ke dashboard."
            SetUnavailableValues()
        Catch ex As Exception
            Me.lblInfo.ForeColor = UiTheme.Danger
            Me.lblInfo.Text = "Gagal memuat data dashboard. Periksa koneksi database."
            SetUnavailableValues()
        End Try
    End Sub

    Private Sub SetUnavailableValues()
        For Each key As String In _valueLabels.Keys
            _valueLabels(key).Text = "-"
        Next
    End Sub

End Class
