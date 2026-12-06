Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Enums
Imports SmartBookHub.Helpers
Imports SmartBookHub.Helpers.Printing
Imports SmartBookHub.Models
Imports SmartBookHub.Services

''' <summary>
''' Halaman laporan penjualan (FR-10): harian, bulanan, tahunan, ringkasan
''' angka, dan cetak. Data layar dan data cetak berasal dari satu
''' ReportSummary yang sama.
''' </summary>
Public Class CtlReports

    Private ReadOnly _service As New ReportService()
    Private _summary As ReportSummary

    Public Sub New()
        InitializeComponent()
        ApplyTheme()

        Me.cboKind.Items.Add("Harian")
        Me.cboKind.Items.Add("Bulanan")
        Me.cboKind.Items.Add("Tahunan")
        Me.cboKind.SelectedIndex = 0
        Me.dtpAnchor.Value = DateTime.Today
        UpdateAnchorFormat()
    End Sub

    Private Sub ApplyTheme()
        UiTheme.StylePrimaryButton(Me.btnShow)
        UiTheme.StyleSecondaryButton(Me.btnReload)
        UiTheme.StyleSecondaryButton(Me.btnPrint)
        StyleGrid(Me.dgvReport)
    End Sub

    Private Shared Sub StyleGrid(grid As DataGridView)
        grid.EnableHeadersVisualStyles = False
        grid.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.AppBackground
        grid.ColumnHeadersDefaultCellStyle.ForeColor = UiTheme.SecondaryText
        grid.ColumnHeadersDefaultCellStyle.Font = UiTheme.FontLabel
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = UiTheme.AppBackground
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = UiTheme.SecondaryText

        grid.DefaultCellStyle.BackColor = UiTheme.Surface
        grid.DefaultCellStyle.ForeColor = UiTheme.PrimaryText
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 238, 255)
        grid.DefaultCellStyle.SelectionForeColor = UiTheme.PrimaryText
        grid.DefaultCellStyle.Font = UiTheme.FontBody
        grid.DefaultCellStyle.Padding = New Padding(8, 0, 8, 0)
        grid.GridColor = UiTheme.BorderColor
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 254)
    End Sub

    Private ReadOnly Property SelectedKind As ReportKind
        Get
            Select Case Me.cboKind.SelectedIndex
                Case 1
                    Return ReportKind.Bulanan
                Case 2
                    Return ReportKind.Tahunan
                Case Else
                    Return ReportKind.Harian
            End Select
        End Get
    End Property

    Private Sub CtlReports_Load(sender As Object, e As EventArgs) Handles Me.Load
        If DesignMode Then
            Return
        End If
        LoadReport()
    End Sub

    Private Sub UpdateAnchorFormat()
        Select Case SelectedKind
            Case ReportKind.Bulanan
                Me.lblAnchor.Text = "Bulan"
                Me.dtpAnchor.CustomFormat = "MMMM yyyy"
                Me.dtpAnchor.Format = DateTimePickerFormat.Custom
            Case ReportKind.Tahunan
                Me.lblAnchor.Text = "Tahun"
                Me.dtpAnchor.CustomFormat = "yyyy"
                Me.dtpAnchor.Format = DateTimePickerFormat.Custom
            Case Else
                Me.lblAnchor.Text = "Tanggal"
                Me.dtpAnchor.Format = DateTimePickerFormat.Short
        End Select
    End Sub

    Private Sub LoadReport()
        Try
            SetBusy(True)
            _summary = _service.GetReport(SelectedKind, Me.dtpAnchor.Value)
            FillReport()
        Catch ex As UnauthorizedAccessException
            ClearReport()
            ShowState("Anda tidak memiliki akses ke modul laporan.", UiTheme.Danger)
            DisableControls()
        Catch ex As ArgumentException
            ClearReport()
            ShowState("Periode laporan tidak valid. Pilih periode lain lalu tekan Tampilkan.", UiTheme.Warning)
            MessageBox.Show(Me, ex.Message, "Laporan Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            ClearReport()
            ShowState("Gagal memuat laporan. Periksa koneksi database lalu coba lagi.", UiTheme.Danger)
            MessageBox.Show(Me, "Laporan gagal dimuat. Periksa koneksi database.", "Kesalahan",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            SetBusy(False)
        End Try
    End Sub

    Private Sub FillReport()
        Me.dgvReport.Rows.Clear()
        If _summary IsNot Nothing Then
            Dim number As Integer = 0
            For Each row As ReportTransactionRow In _summary.Rows
                number += 1
                Me.dgvReport.Rows.Add(
                    number.ToString(),
                    Formatter.Tanggal(row.TransactionDate),
                    PrintModelFactory.FormatTransactionNumber(row.TransactionID),
                    Formatter.Pelanggan(row.CustomerName),
                    EnumMap.PaymentToDb(row.PaymentMethod),
                    row.ItemCount.ToString(),
                    Formatter.Rupiah(row.Subtotal),
                    Formatter.Rupiah(row.Tax),
                    Formatter.Rupiah(row.TotalAmount))
            Next
            Me.dgvReport.ClearSelection()

            Me.lblPeriod.Text = "Periode: " & _summary.Period.Label
            Me.lblCountValue.Text = _summary.TransactionCount.ToString()
            Me.lblSubtotalValue.Text = Formatter.Rupiah(_summary.TotalSubtotal)
            Me.lblTaxValue.Text = Formatter.Rupiah(_summary.TotalTax)
            Me.lblTotalValue.Text = Formatter.Rupiah(_summary.GrandTotal)

            If _summary.Rows.Count = 0 Then
                ShowState("Tidak ada transaksi pada periode ini.", UiTheme.SecondaryText)
            Else
                Me.lblReportState.Visible = False
            End If
        End If
    End Sub

    Private Sub ClearReport()
        _summary = Nothing
        Me.dgvReport.Rows.Clear()
        Me.lblPeriod.Text = "Periode: —"
        Me.lblCountValue.Text = "0"
        Me.lblSubtotalValue.Text = Formatter.Rupiah(0D)
        Me.lblTaxValue.Text = Formatter.Rupiah(0D)
        Me.lblTotalValue.Text = Formatter.Rupiah(0D)
    End Sub

    Private Sub ShowState(text As String, color As Color)
        Me.lblReportState.Text = text
        Me.lblReportState.ForeColor = color
        Me.lblReportState.Visible = True
        Me.lblReportState.BringToFront()
    End Sub

    Private Sub SetBusy(busy As Boolean)
        Me.UseWaitCursor = busy
        Me.cboKind.Enabled = Not busy
        Me.dtpAnchor.Enabled = Not busy
        Me.btnShow.Enabled = Not busy
        Me.btnReload.Enabled = Not busy
        Me.btnPrint.Enabled = Not busy
    End Sub

    Private Sub DisableControls()
        Me.cboKind.Enabled = False
        Me.dtpAnchor.Enabled = False
        Me.btnShow.Enabled = False
        Me.btnReload.Enabled = False
        Me.btnPrint.Enabled = False
    End Sub

    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        LoadReport()
    End Sub

    Private Sub btnReload_Click(sender As Object, e As EventArgs) Handles btnReload.Click
        LoadReport()
    End Sub

    Private Sub cboKind_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboKind.SelectedIndexChanged
        If Not Me.IsHandleCreated Then
            Return
        End If
        UpdateAnchorFormat()
        LoadReport()
    End Sub

    ''' <summary>
    ''' True bila ringkasan yang dipegang benar-benar milik jenis dan periode
    ''' yang sedang dipilih pada kontrol.
    ''' </summary>
    Private Function SummaryMatchesSelection() As Boolean
        If _summary Is Nothing OrElse _summary.Period Is Nothing Then
            Return False
        End If

        Dim selected As ReportPeriod = ReportService.BuildPeriod(SelectedKind, Me.dtpAnchor.Value)
        Return _summary.Period.Kind = selected.Kind AndAlso
               _summary.Period.StartDate = selected.StartDate AndAlso
               _summary.Period.EndDateExclusive = selected.EndDateExclusive
    End Function

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If Not SummaryMatchesSelection() Then
            LoadReport()
            If Not Me.btnPrint.Enabled Then
                Return
            End If
            If Not SummaryMatchesSelection() Then
                MessageBox.Show(Me, "Laporan untuk periode yang dipilih belum berhasil dimuat. " &
                                    "Tekan ""Tampilkan"" lalu coba cetak lagi.", "Cetak Laporan",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        End If

        Dim model As PrintDocumentModel = PrintModelFactory.CreateReport(_summary, DateTime.Now)
        Using document As New SmartBookHubPrintDocument(model)
            Dim result As PrintRunResult = PrintPreviewRunner.Run(document, Me)
            PrintResultPresenter.Show(Me, result)
        End Using
    End Sub

End Class
