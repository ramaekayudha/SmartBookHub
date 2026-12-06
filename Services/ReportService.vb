Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports SmartBookHub.Enums
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Repositories

Namespace Services

    ''' <summary>
    ''' Aturan bisnis laporan penjualan (FR-10): penetapan periode harian,
    ''' bulanan, tahunan, agregasi angka, dan otorisasi Administrator.
    ''' </summary>
    Public Class ReportService

        Private ReadOnly _repository As ReportRepository

        Public Sub New()
            Me.New(New ReportRepository())
        End Sub

        Public Sub New(repository As ReportRepository)
            If repository Is Nothing Then
                Throw New ArgumentNullException("repository")
            End If
            Me._repository = repository
        End Sub

        ''' <summary>Laporan satu periode berisi baris transaksi dan agregat tampilan.</summary>
        Public Function GetReport(kind As ReportKind, anchorDate As DateTime) As ReportSummary
            EnsureReportAccess()

            Dim period As ReportPeriod = BuildPeriod(kind, anchorDate)
            Dim rows As List(Of ReportTransactionRow) = _repository.GetRows(period.StartDate, period.EndDateExclusive)

            Dim subtotal As Decimal = 0D
            Dim tax As Decimal = 0D
            Dim total As Decimal = 0D
            For Each row As ReportTransactionRow In rows
                subtotal += row.Subtotal
                tax += row.Tax
                total += row.TotalAmount
            Next

            Return New ReportSummary() With {
                .Period = period,
                .Rows = rows,
                .TransactionCount = rows.Count,
                .TotalSubtotal = subtotal,
                .TotalTax = tax,
                .GrandTotal = total
            }
        End Function

        ''' <summary>
        ''' Periode laporan dari tanggal acuan: harian = hari itu, bulanan = bulan
        ''' kalender, tahunan = tahun kalender. Batas akhir eksklusif.
        ''' </summary>
        Public Shared Function BuildPeriod(kind As ReportKind, anchorDate As DateTime) As ReportPeriod
            Dim anchor As DateTime = anchorDate.Date
            Dim start As DateTime
            Dim finishExclusive As DateTime
            Dim label As String

            Select Case kind
                Case ReportKind.Harian
                    start = anchor
                    finishExclusive = start.AddDays(1)
                    label = "Harian — " & Formatter.TanggalSaja(start)
                Case ReportKind.Bulanan
                    start = New DateTime(anchor.Year, anchor.Month, 1)
                    finishExclusive = start.AddMonths(1)
                    label = "Bulanan — " & start.ToString("MMMM yyyy", CultureInfo.GetCultureInfo("id-ID"))
                Case ReportKind.Tahunan
                    start = New DateTime(anchor.Year, 1, 1)
                    finishExclusive = start.AddYears(1)
                    label = "Tahunan — " & start.Year.ToString(CultureInfo.InvariantCulture)
                Case Else
                    Throw New ArgumentException("Jenis laporan tidak valid.", "kind")
            End Select

            Return New ReportPeriod() With {
                .Kind = kind,
                .StartDate = start,
                .EndDateExclusive = finishExclusive,
                .Label = label
            }
        End Function

        Private Shared Sub EnsureReportAccess()
            If Not SessionContext.HasRole(UserRole.Administrator) Then
                Throw New UnauthorizedAccessException("Modul laporan hanya dapat diakses Administrator.")
            End If
        End Sub

    End Class

End Namespace
